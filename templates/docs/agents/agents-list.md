# Project agents

The specialized agents of the __P__ TDP workflow. Reference for
responsibilities and write scope.

## Roles

| Agent          | Responsibility | Can modify production | Can modify tests |
| -------------- | --------------- | -------------------------: | --------------------: |
| Orchestrator   | Coordinate     |                          ❌ |                     ❌ |
| Specification  | Specification  |                          ❌ |                     ❌ |
| Test           | TDD / RED      |                          ❌ |                     ✅ |
| Implementation | GREEN          |                          ✅ |                     ❌ |
| Refactor       | Design         |                          ✅ |                     ❌ |
| Architecture   | Architecture   |                          ❌ |                     ❌ |
| Validation     | Validation     |                          ❌ |                     ❌ |
| Release        | GitFlow/release |                         ❌* |                     ❌ |

## Write scope

| Agent | READ | WRITE |
| --- | --- | --- |
| Test | everything | `tests/**`, `docs/agent-runs/**` |
| Implementation | everything | `src/**`, `docs/agent-runs/**` |
| Refactor | everything | `src/**` (feature only), `docs/agent-runs/**` |
| Architecture | everything | `docs/agent-runs/**` |
| Validation | everything | `docs/agent-runs/**` |
| Specification | everything | `docs/specifications/**`, `docs/agent-runs/**` |
| Orchestrator | everything | `docs/agent-runs/**` |
| Release | everything | authorized release commits/tags |

## Typical execution order

```text
orchestrator → specification-agent → test-agent → implementation-agent
→ refactor-agent → architecture-agent → validation-agent → release-agent
```

Each agent has its own document in this directory:

`specification-agent.md`, `test-agent.md`, `implementation-agent.md`,
`refactor-agent.md`, `architecture-agent.md`, `validation-agent.md`, and
finally `release-agent.md`.

## Claude Code mapping (tdd-flow plugin)

The opencode role docs above stay as reference. In Claude Code the workflow is
executed by the `tdd-flow` plugin; the model for each agent is set in
`.claude/tdd-flow.md` (`models:`).

| tdd-flow agent | Covers roles above | Default model | Writes |
| --- | --- | --- | --- |
| Mediator (`/tdd-flow:run` skill, main session) | Orchestrator | your session | `docs/agent-runs/**` |
| `tdd-test-author` | Test (RED) | opus | `tests/**`, empty stubs in `src/**` |
| `tdd-test-runner` | Validation + Architecture checks | haiku | nothing |
| `tdd-implementer` | Implementation (GREEN) | sonnet → opus on retries | `src/**` |
| Human (`close`) | Final approval | — | — |

Specification, Refactor and Release are not automated by tdd-flow: specs are
written with `/tdd-flow:new-spec` together with you, and release follows
GitFlow by hand.
