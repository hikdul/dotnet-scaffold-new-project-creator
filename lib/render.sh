#!/usr/bin/env bash
# Template renderer for new-project.sh.
#
# 1. Conditional blocks (whole lines). The marker can sit behind a comment
#    prefix so the template stays valid in its own language:
#        // #if IDENTITY          # #if POSTGRES          <!-- #if MULTITENANT -->
#        ...                      ...                     ...
#        // #else                 # #endif                <!-- #endif -->
#        // #endif
#    "#if !FLAG" negates. Blocks may nest.
# 2. Inline conditionals (markdown/xml only):
#        text<!-- #if IDENTITY --> shown only with identity<!-- #endif --> text
# 3. Placeholders: every __KEY__ listed in SCAFFOLD_VARS ("KEY=value" lines)
#    is replaced in the content.
#
# Flags come from SCAFFOLD_FLAGS (space separated, upper case).

# shellcheck disable=SC2016
_RENDER_AWK='
BEGIN {
    n = split(ENVIRON["SCAFFOLD_FLAGS"], f, " ")
    for (i = 1; i <= n; i++) on[f[i]] = 1
    depth = 0; active[0] = 1
}
function cond(expr,   neg) {
    neg = 0
    if (substr(expr, 1, 1) == "!") { neg = 1; expr = substr(expr, 2) }
    return neg ? !(expr in on) : (expr in on)
}
function inline(line,   pre, mid, post, m, flag, body) {
    while (match(line, /<!-- #if !?[A-Z_]+ -->[^<]*<!-- #endif -->/)) {
        pre = substr(line, 1, RSTART - 1)
        mid = substr(line, RSTART, RLENGTH)
        post = substr(line, RSTART + RLENGTH)
        flag = mid; sub(/^<!-- #if /, "", flag); sub(/ -->.*$/, "", flag)
        body = mid; sub(/^<!-- #if !?[A-Z_]+ -->/, "", body); sub(/<!-- #endif -->$/, "", body)
        line = pre (cond(flag) ? body : "") post
    }
    return line
}
{
    t = $0
    gsub(/^[ \t]+|[ \t\r]+$/, "", t)
    if (t ~ /^(\/\/[ \t]*|#[ \t]+|<!--[ \t]*)?#(if !?[A-Z_]+|else|endif)([ \t]*-->)?$/) {
        d = t
        sub(/^(\/\/[ \t]*|#[ \t]+|<!--[ \t]*)?#/, "", d)
        sub(/[ \t]*-->$/, "", d)
        if (d ~ /^if /) {
            depth++
            branch[depth] = cond(substr(d, 4))
            active[depth] = active[depth - 1] && branch[depth]
        } else if (d == "else") {
            if (depth == 0) { err = "#else without #if at line " NR; exit 1 }
            active[depth] = active[depth - 1] && !branch[depth]
        } else {
            if (depth == 0) { err = "#endif without #if at line " NR; exit 1 }
            depth--
        }
        next
    }
    if (active[depth]) print inline($0)
}
END {
    if (err != "") { print err > "/dev/stderr"; exit 1 }
    if (depth != 0) { print "unclosed #if block" > "/dev/stderr"; exit 1 }
}
'

# render_file <template> <destination>
render_file() {
    local src=$1 dst=$2 key value
    mkdir -p "$(dirname "$dst")"
    if ! awk "$_RENDER_AWK" "$src" > "$dst"; then
        echo "render error in template: $src" >&2
        return 1
    fi
    while IFS='=' read -r key value; do
        [[ -z $key ]] && continue
        # values are restricted to [A-Za-z0-9._ -] by the caller, so they are sed-safe
        sed -i "s|__${key}__|${value}|g" "$dst"
    done <<< "$SCAFFOLD_VARS"
}

# render_path <relative template path>  → prints the output path, or nothing
# when a path segment carries a "@flag" / "@noflag" suffix whose flag is off.
render_path() {
    local rel=$1 out="" part flag want key value
    local -a parts
    IFS='/' read -ra parts <<< "$rel"
    for part in "${parts[@]}"; do
        if [[ $part == *@* ]]; then
            flag=${part##*@}
            part=${part%@*}
            want=1
            if [[ $flag == no* ]]; then want=0; flag=${flag#no}; fi
            flag=${flag^^}
            if [[ " $SCAFFOLD_FLAGS " == *" $flag "* ]]; then
                (( want == 1 )) || return 0
            else
                (( want == 0 )) || return 0
            fi
        fi
        out+="${out:+/}$part"
    done
    while IFS='=' read -r key value; do
        [[ -z $key ]] && continue
        out=${out//__${key}__/$value}
    done <<< "$SCAFFOLD_VARS"
    printf '%s\n' "$out"
}
