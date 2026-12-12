#!/usr/bin/env bash
# new-project.sh — scaffold a .NET 10 Clean Architecture + CQRS backend
# (the Appo architecture) with AGENTS.md / CLAUDE.md rules, the tdd-flow
# setup, docs and a green build.
#
# Run ./new-project.sh --help for usage.

set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
TEMPLATES="$SCRIPT_DIR/templates"
# shellcheck source=lib/render.sh
source "$SCRIPT_DIR/lib/render.sh"

# ---------------------------------------------------------------------------
# Pinned versions. Keep them on the .NET 10 line: SDK 11 is also installed on
# this machine, and "latest" NuGet packages would be net11-only.
# ---------------------------------------------------------------------------
EF_VERSION="10.0.16"              # EF Core, providers, Design, Sqlite, dotnet-ef
ASPNET_VERSION="10.0.16"          # Identity.EntityFrameworkCore, JwtBearer
NPGSQL_VERSION="10.0.4"           # Npgsql.EntityFrameworkCore.PostgreSQL
SWASHBUCKLE_VERSION="10.3.1"
FLUENTVALIDATION_VERSION="12.1.1"
SCRUTOR_VERSION="7.0.0"
MSTEST_VERSION="4.0.1"
NSUBSTITUTE_VERSION="5.3.0"
CSHARPIER_VERSION="1.2.4"

DEFAULT_OUTPUT="/home/hikdul/Workspace"
TDD_FLOW_LOCAL="/home/hikdul/Workspace/claude-tdd-flow"
TDD_FLOW_GITHUB="hikdul/Claude-TDD-flow"

# ---------------------------------------------------------------------------
# Output helpers
# ---------------------------------------------------------------------------
if [[ -t 1 ]]; then
    C_B=$'\e[1m'; C_G=$'\e[32m'; C_Y=$'\e[33m'; C_R=$'\e[31m'; C_0=$'\e[0m'
else
    C_B=""; C_G=""; C_Y=""; C_R=""; C_0=""
fi
step() { printf '\n%s==> %s%s\n' "$C_B" "$*" "$C_0"; }
ok()   { printf '%s  ✔ %s%s\n' "$C_G" "$*" "$C_0"; }
warn() { printf '%s  ! %s%s\n' "$C_Y" "$*" "$C_0" >&2; }
die()  { printf '%s✘ %s%s\n' "$C_R" "$*" "$C_0" >&2; exit 1; }

has_tty() { { : < /dev/tty; } 2>/dev/null; }

usage() {
    cat <<EOF
Usage: $(basename "$0") -n <Name> [options]

Creates <output>/<Name> with the layered solution:
  src/<Name>.{Core,Application,Persistence,Infrastructure,API}  (+ <Name>.Identity)
  tests/<Name>.Test, tests/<Name>.Architecture.Tests
  AGENTS.md, CLAUDE.md, .claude/tdd-flow.md, docs/ (with an example spec)

Options:
  -n, --name <Name>          Project name, PascalCase (required). Prefix of every project/namespace.
  -o, --output <dir>         Parent folder (default: $DEFAULT_OUTPUT).
      --db <sqlserver|postgres>
                             Database provider for EF Core (default: sqlserver).
      --postgres             Same as --db postgres.
      --identity             Add <Name>.Identity: ASP.NET Identity (2nd DbContext), JWT,
                             register/login endpoints, [CanDo(Permissions.X)] dynamic permissions.
      --multitenant          Add ITenantEntity + global tenant query filter + TenantId stamping.
                             Implies --identity (the tenant comes from the JWT).
      --no-git               Do not run git init / first commit.
      --no-verify            Do not run build + tests at the end.
      --no-plugin            Do not check/install the tdd-flow Claude Code plugin.
  -y, --yes                  Do not ask for confirmation before creating the project.
                             (The final "delete the scaffold?" question is always asked.)
  -h, --help                 Show this help.

Examples:
  $(basename "$0") -n Billing
  $(basename "$0") -n Clinic --postgres --identity --multitenant
EOF
}

# ---------------------------------------------------------------------------
# Arguments
# ---------------------------------------------------------------------------
NAME=""
OUTPUT="$DEFAULT_OUTPUT"
DB="sqlserver"
IDENTITY=0
MULTITENANT=0
DO_GIT=1
DO_VERIFY=1
DO_PLUGIN=1
ASSUME_YES=0

parse_args() {
    while (($#)); do
        case $1 in
            -n|--name)     [[ $# -ge 2 ]] || die "$1 needs a value"; NAME=$2; shift 2 ;;
            -o|--output)   [[ $# -ge 2 ]] || die "$1 needs a value"; OUTPUT=$2; shift 2 ;;
            --db)          [[ $# -ge 2 ]] || die "$1 needs a value"; DB=${2,,}; shift 2 ;;
            --postgres)    DB="postgres"; shift ;;
            --identity)    IDENTITY=1; shift ;;
            --multitenant) MULTITENANT=1; IDENTITY=1; shift ;;
            --no-git)      DO_GIT=0; shift ;;
            --no-verify)   DO_VERIFY=0; shift ;;
            --no-plugin)   DO_PLUGIN=0; shift ;;
            -y|--yes)      ASSUME_YES=1; shift ;;
            -h|--help)     usage; exit 0 ;;
            *)             usage >&2; die "Unknown option: $1" ;;
        esac
    done

    [[ -n $NAME ]] || { usage >&2; die "--name is required"; }
    [[ $NAME =~ ^[A-Z][A-Za-z0-9]*$ ]] || die "Name must be PascalCase letters/digits (e.g. Billing, MyShop2). Got: $NAME"
    case $DB in
        sqlserver|postgres) ;;
        postgresql|pg) DB="postgres" ;;
        *) die "--db must be sqlserver or postgres. Got: $DB" ;;
    esac
    OUTPUT=${OUTPUT/#\~/$HOME}
    mkdir -p "$OUTPUT"
    OUTPUT=$(cd "$OUTPUT" && pwd)
    TARGET="$OUTPUT/$NAME"
    [[ ! -e $TARGET ]] || die "Target already exists: $TARGET"
}

# ---------------------------------------------------------------------------
# Prerequisites
# ---------------------------------------------------------------------------
SDK_VERSION=""

check_prerequisites() {
    step "Checking prerequisites"
    command -v dotnet >/dev/null || die "dotnet is not installed"
    SDK_VERSION=$(dotnet --list-sdks | awk '$1 ~ /^10\./ {v = $1} END {print v}')
    [[ -n $SDK_VERSION ]] || die ".NET SDK 10.x not found (dotnet --list-sdks)"
    ok ".NET SDK $SDK_VERSION (pinned in global.json)"
    if dotnet --list-runtimes | grep -q '^Microsoft.AspNetCore.App 10\.'; then
        ok "ASP.NET Core 10 runtime"
    else
        warn "ASP.NET Core 10 runtime NOT installed: the project builds, but tests that load the API cannot run."
        warn "  Arch: sudo pacman -S aspnet-runtime-10.0   (others: https://dotnet.microsoft.com/download/dotnet/10.0)"
    fi
    if (( DO_GIT )); then
        command -v git >/dev/null || die "git is not installed (or use --no-git)"
        ok "git"
    fi
    if (( DO_PLUGIN )) && ! command -v claude >/dev/null; then
        warn "claude CLI not found: the tdd-flow plugin step will be skipped"
        DO_PLUGIN=0
    fi
}

# ---------------------------------------------------------------------------
# Render templates
# ---------------------------------------------------------------------------
render_templates() {
    step "Rendering templates into $TARGET"

    local flags="" db_name use_db
    if [[ $DB == postgres ]]; then
        flags+=" POSTGRES"; db_name="PostgreSQL"; use_db="UseNpgsql"
    else
        flags+=" SQLSERVER"; db_name="SQL Server"; use_db="UseSqlServer"
    fi
    (( IDENTITY )) && flags+=" IDENTITY"
    (( MULTITENANT )) && flags+=" MULTITENANT"
    export SCAFFOLD_FLAGS="${flags# }"

    export SCAFFOLD_VARS="P=$NAME
p=${NAME,,}
DB_NAME=$db_name
USE_DB=$use_db
SDK_VERSION=$SDK_VERSION
EF_VERSION=$EF_VERSION
ASPNET_VERSION=$ASPNET_VERSION
NPGSQL_VERSION=$NPGSQL_VERSION
SWASHBUCKLE_VERSION=$SWASHBUCKLE_VERSION
FLUENTVALIDATION_VERSION=$FLUENTVALIDATION_VERSION
SCRUTOR_VERSION=$SCRUTOR_VERSION
MSTEST_VERSION=$MSTEST_VERSION
NSUBSTITUTE_VERSION=$NSUBSTITUTE_VERSION
CSHARPIER_VERSION=$CSHARPIER_VERSION
DATE=$(date +%Y-%m-%d)"

    local src rel out count=0
    while IFS= read -r -d '' src; do
        rel=${src#"$TEMPLATES/"}
        out=$(render_path "$rel")
        [[ -n $out ]] || continue
        render_file "$src" "$TARGET/$out"
        count=$((count + 1))
    done < <(find "$TEMPLATES" -type f -print0 | sort -z)
    ok "$count files rendered (flags: $SCAFFOLD_FLAGS)"

    # Nothing generated may still contain a placeholder or a template marker.
    local leftovers
    leftovers=$(grep -rlE '__[A-Za-z_]+__|^[[:space:]]*(//[[:space:]]*|#[[:space:]]+|<!--[[:space:]]*)#(if|else|endif)\b|<!-- #(if|endif)' "$TARGET" || true)
    [[ -z $leftovers ]] || die "Unrendered placeholders/markers in:"$'\n'"$leftovers"
}

# ---------------------------------------------------------------------------
# Solution, tools, secrets
# ---------------------------------------------------------------------------
create_solution() {
    step "Creating solution"
    cd "$TARGET"
    dotnet new sln -n "$NAME" --format sln >/dev/null
    local proj
    while IFS= read -r proj; do
        dotnet sln "$NAME.sln" add "$proj" >/dev/null
    done < <(find src tests -name '*.csproj' | sort)
    ok "$NAME.sln with $(find src tests -name '*.csproj' | wc -l) projects"

    dotnet new gitignore >/dev/null
    printf '\n# Local scaffold/build logs\n.scaffold-logs/\n' >> .gitignore
    ok ".gitignore"
}

install_tools() {
    step "Installing local dotnet tools (dotnet-ef, csharpier)"
    cd "$TARGET"
    dotnet new tool-manifest >/dev/null
    dotnet tool install dotnet-ef --version "$EF_VERSION" >/dev/null
    dotnet tool install csharpier --version "$CSHARPIER_VERSION" >/dev/null
    ok "dotnet-ef $EF_VERSION, csharpier $CSHARPIER_VERSION (.config/dotnet-tools.json)"

    dotnet user-secrets init --project "src/$NAME.API/$NAME.API.csproj" >/dev/null
    ok "user-secrets initialized for $NAME.API"
}

# ---------------------------------------------------------------------------
# Verification
# ---------------------------------------------------------------------------
VERIFY_STATUS="skipped"

run_logged() { # <label> <logfile> <command...>
    local label=$1 log=$2; shift 2
    if "$@" > "$log" 2>&1; then
        ok "$label"
        return 0
    fi
    warn "$label FAILED — last lines of $log:"
    tail -n 25 "$log" >&2
    return 1
}

verify() {
    step "Restoring, building and testing"
    cd "$TARGET"
    local logs="$TARGET/.scaffold-logs"
    mkdir -p "$logs"
    run_logged "dotnet restore" "$logs/restore.log" dotnet restore || die "restore failed (network? versions?) — see $logs/restore.log"
    (( DO_VERIFY )) || return 0

    VERIFY_STATUS="passed"
    run_logged "dotnet build (0 errors)" "$logs/build.log" dotnet build --no-restore -nologo || VERIFY_STATUS="FAILED"
    if [[ $VERIFY_STATUS == passed ]]; then
        run_logged "unit + integration tests" "$logs/test.log" \
            dotnet test "tests/$NAME.Test/$NAME.Test.csproj" --no-build || VERIFY_STATUS="FAILED"
        run_logged "architecture tests" "$logs/architecture.log" \
            dotnet test "tests/$NAME.Architecture.Tests/$NAME.Architecture.Tests.csproj" --no-build || VERIFY_STATUS="FAILED"
    fi
}

# ---------------------------------------------------------------------------
# Git (GitFlow: main + develop)
# ---------------------------------------------------------------------------
init_git() {
    (( DO_GIT )) || return 0
    step "Initializing git (main + develop)"
    cd "$TARGET"
    git init -q -b main
    git add -A
    if git commit -q -m "chore: scaffold $NAME"; then
        git checkout -q -b develop
        ok "first commit on main; now on develop"
    else
        warn "git commit failed (is user.name/user.email configured?). Repo initialized without a commit."
    fi
}

# ---------------------------------------------------------------------------
# tdd-flow Claude Code plugin
# ---------------------------------------------------------------------------
install_plugin() {
    (( DO_PLUGIN )) || return 0
    step "Checking the tdd-flow Claude Code plugin"
    if claude plugin list 2>/dev/null | grep -q 'tdd-flow'; then
        ok "tdd-flow already installed"
        return 0
    fi
    local source=$TDD_FLOW_GITHUB
    [[ -d $TDD_FLOW_LOCAL/.claude-plugin ]] && source=$TDD_FLOW_LOCAL
    if ! claude plugin marketplace list 2>/dev/null | grep -q 'tdd-flow-marketplace'; then
        claude plugin marketplace add "$source" || { warn "could not add marketplace $source"; return 0; }
    fi
    if claude plugin install tdd-flow@tdd-flow-marketplace --scope user \
        || claude plugin install tdd-flow@tdd-flow-marketplace; then
        ok "tdd-flow installed (restart Claude Code to load it)"
    else
        warn "plugin install failed. Inside Claude Code run: /plugin install tdd-flow@tdd-flow-marketplace"
    fi
}

# ---------------------------------------------------------------------------
# Summary + self-delete prompt
# ---------------------------------------------------------------------------
print_summary() {
    local conn_hint
    if [[ $DB == postgres ]]; then
        conn_hint='Host=localhost;Port=5432;Database='"$NAME"';Username=postgres;Password=<password>'
    else
        conn_hint='Server=localhost;Database='"$NAME"';User Id=sa;Password=<password>;TrustServerCertificate=True'
    fi

    step "Done: $TARGET"
    printf '  database: %s   identity: %s   multitenant: %s   verification: %s\n' \
        "$DB" "$( ((IDENTITY)) && echo yes || echo no)" "$( ((MULTITENANT)) && echo yes || echo no)" "$VERIFY_STATUS"
    if [[ $VERIFY_STATUS == FAILED ]]; then
        warn "build/tests failed — logs in $TARGET/.scaffold-logs/"
    fi

    cat <<EOF

Next steps:
  cd $TARGET
  dotnet user-secrets set "ConnectionStrings:${NAME}DB" "$conn_hint" --project src/$NAME.API
EOF
    if ((IDENTITY)); then
        cat <<EOF
  dotnet user-secrets set "ConnectionStrings:${NAME}IdentityDB" "${conn_hint/Database=$NAME/Database=${NAME}Identity}" --project src/$NAME.API
  dotnet user-secrets set "Jwt:Key" "\$(openssl rand -base64 48)" --project src/$NAME.API
  dotnet tool run dotnet-ef migrations add InitialIdentity --project src/$NAME.Identity --startup-project src/$NAME.API --context ${NAME}IdentityDb
EOF
    fi
    cat <<EOF
  # after the first entity exists (spec 001):
  dotnet tool run dotnet-ef migrations add InitialMigration --project src/$NAME.Persistence --startup-project src/$NAME.API --context ${NAME}DbContext
  claude      # then: /tdd-flow:run 001   (example spec in docs/specifications/)
EOF
}

ask_delete_scaffold() {
    printf '\n'
    if ! has_tty; then
        warn "No terminal available: not deleting the scaffold ($SCRIPT_DIR)."
        return 0
    fi
    local answer=""
    read -r -p "Delete the scaffold folder (script + templates) at $SCRIPT_DIR? [y/N] " answer < /dev/tty || true
    if [[ ! $answer =~ ^[Yy]([Ee][Ss])?$ ]]; then
        ok "Scaffold kept at $SCRIPT_DIR"
        return 0
    fi
    # Safety: only delete a folder that really is this scaffold, and never one
    # that contains the project just created.
    if [[ -f $SCRIPT_DIR/new-project.sh && -d $SCRIPT_DIR/templates && $SCRIPT_DIR != "$HOME" && $SCRIPT_DIR != / \
          && $TARGET != "$SCRIPT_DIR"/* ]]; then
        rm -rf -- "$SCRIPT_DIR"
        ok "Scaffold deleted"
    else
        warn "Refusing to delete $SCRIPT_DIR (unexpected layout or it contains the new project)."
    fi
}

confirm_start() {
    (( ASSUME_YES )) && return 0
    has_tty || return 0
    printf 'Create %s%s%s  (db: %s, identity: %s, multitenant: %s, git: %s, verify: %s, plugin: %s)\n' \
        "$C_B" "$TARGET" "$C_0" "$DB" "$IDENTITY" "$MULTITENANT" "$DO_GIT" "$DO_VERIFY" "$DO_PLUGIN"
    local answer=""
    read -r -p "Continue? [Y/n] " answer < /dev/tty || true
    [[ -z $answer || $answer =~ ^[Yy] ]] || die "Aborted"
}

SCAFFOLDED=0
cleanup_on_failure() {
    local status=$?
    if (( ! SCAFFOLDED && status != 0 )) && [[ -n ${TARGET:-} && -d $TARGET ]]; then
        warn "Scaffolding failed; removing the half-built $TARGET"
        rm -rf -- "$TARGET"
    fi
}

main() {
    parse_args "$@"
    check_prerequisites
    confirm_start
    # If anything fails before the project is complete, remove the half-built
    # target so the command can simply be run again (no delete prompt then).
    trap cleanup_on_failure EXIT
    render_templates
    create_solution
    install_tools
    verify
    SCAFFOLDED=1
    init_git
    install_plugin
    print_summary
    ask_delete_scaffold
}

main "$@"
exit
