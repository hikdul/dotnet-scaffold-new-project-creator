# Known issues and TODOs

Keep this list current: add an entry when something out of scope is found
(AGENTS.md §19), remove it when fixed.

| # | Area | Issue | Status |
|---|---|---|---|
<!-- #if IDENTITY -->
| 1 | Identity | No endpoint/flow grants permissions (`UserPermission` rows). Define it in a spec. | open |
<!-- #endif -->
<!-- #if MULTITENANT -->
| 2 | Tenancy | Registration creates a new tenant per user (placeholder onboarding). | open |
<!-- #endif -->
| 3 | Persistence | No migrations yet: create `InitialMigration` after the first entity. | open |
