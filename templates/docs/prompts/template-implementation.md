# TDP Template — Implementing behavior (RED → GREEN)

## Objective

Implement the minimum production code required to satisfy the existing tests
of a feature.

## Context

The tests already define the required behavior (RED state). The
implementation must satisfy them without changing their expected behavior.

## Restrictions

Follow the rules of `AGENTS.md`. In particular:

- Keep the implementation in the correct layer (`src/__P__.Core`,
  `src/__P__.Application`, etc.).
- Do not introduce undue upper/lower layer dependencies.
- Do not add persistence concerns where the spec does not require them.
- Do not add Entity Framework dependencies where they do not belong.
- Do not add unnecessary abstractions or speculative functionality.
- Do not modify tests to make them pass.
- Do not modify unrelated files.
- Keep the implementation small and explicit (Clean Code).
- Preserve the existing architecture.

## TDD state

```text
RED → GREEN
```

Implement only what is necessary for the existing tests to pass.

## Validation

1. Execute the tests of the affected layer.
2. Execute the complete suite.
3. Execute the build.
4. Verify that the architecture tests pass (if they exist).
5. Inspect the git diff.
6. Verify that no unrelated files were modified.

Commands:

```bash
dotnet test tests/__P__.Test/__P__.Test.csproj
dotnet build
git diff
git status
```

## Completion criteria

- The required behavior is implemented.
- The feature tests pass.
- All project tests pass.
- The build passes.
- The architecture tests pass.
- No tests were weakened or removed.
- No unrelated functionality was introduced.
- No unrelated files were modified.

If validation fails, diagnose and fix the production code. Do not
modify the tests only to obtain a green result.

## Agent output

1. Changed files.
2. Implemented behavior.
3. Executed tests.
4. Validation results.
5. Remaining problems.
