# Users Management Spec

Derived from [`rbac.md`](./rbac.md) (which is the source of truth for the `User` entity) plus the
access-control decisions confirmed with the user for the frontend `/users` page.

## Entity Setup

- Table Name: `User` (schema `rbac`)
- Entity: `User`
- Type: **Existing** — created by `20261102061728_AddRbacEntities`, moved to the `rbac` schema by
  `20261217150758_MoveRbacEntitiesToRbacSchema`. No new table is created by this spec.
- System Versioning: **Yes (already enabled)** — `UserConfiguration` and `UserRoleConfiguration`
  already declare `IsTemporal` with `ValidFrom`/`ValidTo`.

```Pseudocode
User : BaseEntity<Guid>, IHasCreatedAt, IHasUpdatedAt   -- existing, unchanged
    ExternalId   String Size=64   Required, UK_User_ExternalId   -- Entra ID `oid`
    Email        String Size=256  Required, UK_User_Email
    DisplayName  String Size=200  Required
    IsActive     Bool             Default true                   -- soft-delete flag
    CreatedAt / CreatedBy -> User, UpdatedAt / UpdatedBy -> User  -- audit
    UserRoles    ICollection<UserRole>

Role : BaseEntity<int>, IHasCreatedAt                   -- MODIFIED by this spec
    Rank         Int              Required, IDX_Role_Rank        -- NEW. lowest = highest privilege
```

`Role.Rank` is the only schema change: it makes the role hierarchy data-driven rather than
hardcoded, so the privilege-escalation guard below can be evaluated in SQL.

| Role       | Id | Rank |
| ---------- | -- | ---- |
| SuperAdmin | 1  | 10   |
| Admin      | 2  | 20   |
| Manager    | 3  | 30   |
| Agent      | 4  | 40   |
| Viewer     | 5  | 50   |

## Access Control

Permission keys (new, `resource:action` per `rbac.md`), all grouped under a new
`User` Feature:

| Key                   | Granted to                   |
| --------------------- | ---------------------------- |
| `user:view`          | SuperAdmin, Admin, Manager   |
| `user:create`        | SuperAdmin, Admin, Manager   |
| `user:update`        | SuperAdmin, Admin, Manager   |
| `user:delete`        | SuperAdmin, Admin, Manager   |
| `user:manage-roles`  | SuperAdmin, Admin, Manager   |

- **Agent and Viewer hold none of these keys** — every `/api/users*` endpoint returns `403` for them.
  This is the enforcement of "the `/users` page must not be accessible by Agent, Viewer".
- Holding a key is necessary but not sufficient: the rank boundary below limits *which* users each
  actor may touch. `rbac.md` carries both (seed table and "Role hierarchy and assignment scope").

### Privilege-escalation guard (confirmed with the user)

An actor's **effective rank** is `MIN(Role.Rank)` across their active roles.

| Actor      | May add / update / delete users holding | May grant or remove roles     |
| ---------- | --------------------------------------- | ----------------------------- |
| SuperAdmin | any role                                | any role                      |
| Admin      | Admin, Manager, Agent, Viewer           | Admin, Manager, Agent, Viewer |
| Manager    | **Agent, Viewer only**                  | **Agent, Viewer only**        |

1. **Assignment guard** — an actor may only assign or remove roles whose `Rank > actorRank`, plus
   their own tier when their role is `IsSystem` (SuperAdmin, Admin). Admin therefore cannot grant
   `SuperAdmin`; Manager can grant only `Agent` and `Viewer`, not `Manager`.
2. **Target guard** — the same boundary applies to the target user's current effective rank. A
   Manager cannot update, soft-delete or re-role an Admin, a SuperAdmin, or another Manager.
3. **Lockout guard** (`rbac.md`) — reject any change that would leave zero **active** users
   holding `SuperAdmin`.
4. **Self guard** — an actor may not soft-delete themselves, nor drop their own effective rank.

Violations of 1-4 return `403`.

The `IsSystem` carve-out in 1-2 is what separates "equal or below" (Admin may manage a peer Admin,
per `rbac.md`'s "Admin: all except …") from "strictly below" (Manager may manage Agents and Viewers
only). `IsSystem = true` is already seeded on exactly `SuperAdmin` and `Admin`, so no extra column is
needed to express it.

## CRUD Coverage Standard

- Get (by id): Yes
- GetAll: Yes
- Create: Yes
- Update: Yes
- Delete: Yes — **soft delete** (`IsActive = false`), per `rbac.md` ("prefer soft delete").
  The row, its roles and its temporal history are preserved; `PermissionQueries` already filters on
  `u.IsActive = 1`, so access is revoked as soon as the permission cache is invalidated.

Role assignment is **in scope**: `Create` and `Update` accept a `RoleIds` list written in the same
transaction, and `Get`/`GetAll` return each user's roles. Create with no `RoleIds` defaults to
`Viewer` (least privilege, per `rbac.md`).

## CRUD Coverage Extended

- `AssignRoles` — `PUT /api/users/{id}/roles`, replaces a user's role set. Requires
  `user:manage-roles`. Subject to guards 1-4.
- `GetAll` paging/filtering — `page`, `pageSize`, `search` (Email / DisplayName), `includeInactive`.
- `ExistsByEmail` / `ExistsByExternalId` — uniqueness pre-checks for `Create`/`Update`, so a
  duplicate returns `409` rather than a raw SQL unique-index violation.

## Open Questions

- None blocking. Assumptions (target guard, self guard) are called out in the plan for confirmation
  at execution time.
