# Features map

One row per command/query. Keep it updated with every spec.

| Module | Request | Handler | Route | Spec |
|---|---|---|---|---|
<!-- #if IDENTITY -->
| Accounts | `RegisterUserCommand` | `RegisterUserCommandHandler` | `POST /account/register` | base |
| Accounts | `LoginQuery` | `LoginQueryHandler` | `POST /account/login` | base |
<!-- #endif -->
| — | — | — | `GET /health` (health checks) | base |
