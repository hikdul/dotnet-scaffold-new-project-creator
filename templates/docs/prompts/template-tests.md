# TDP Template — Creating tests from a spec

## Objective

Transform a feature specification into executable acceptance tests.

## Source of truth

The source of truth is the spec at:

```text
docs/specifications/<feature>.md
```

The project rules are in:

```text
AGENTS.md
```

## Task

1. Read the spec and the existing code of the affected layer.
2. Create the tests that represent the required behavior.
3. Tests must describe behavior, not implementation details.

## Restrictions

- Do NOT implement the production behavior.
- Do NOT modify existing production code.
- Do NOT modify existing tests.
- Create only the tests required by the spec.

## Expected state

After creating the tests:

```text
RED
```

The new tests must fail because the required behavior does not exist.

Test quality:

- describe business behavior
- meaningful names
- independent
- deterministic
- avoid implementation details
- follow the existing conventions of `tests/__P__.Test/`

## Validation

1. Execute the tests of the affected layer.
2. Confirm that the new tests fail.
3. Execute the complete suite (`dotnet test tests/__P__.Test/__P__.Test.csproj`).
4. Confirm that the existing tests still pass.

## Completion criteria

- The spec was translated into executable tests.
- The new tests fail because the behavior is not implemented.
- The existing tests continue to pass.
- Production and existing tests were not modified.
- No unrelated files were modified.

Report: created tests, executed tests, RED result, existing-test result,
changed files.
