# RBAC Backend Entity Spec

## Purpose

Defines the database entities, configuration and seeding rules for role-based access control. The backend is the single source of truth for roles and permissions. The frontend only receives a resolved permission list (see "API contract").

## Model

```
Users ──< UserRoles >── Roles ──< RolePermissions >── Permissions >── Features
```

- Identity comes from Entra ID. The access token's `oid` claim maps to `Users.ExternalId`.
- Roles and permissions are never stored in the token.
- Permissions are code-defined and seeded. Roles and their mappings are data and can be managed at runtime.
- Features group permissions for UI/admin display and feature-flag-style enablement. Adding a Feature does **not** create a new enforceable permission — enforcement still requires a corresponding `[Authorize(Policy=...)]` check in code, and the Permission row itself is still synced from the Domain `Permission` constants via the seeder. `SuperAdmin` manages Features and grants permissions to other roles; see "Roles" and "Seeding" below.

## Layer placement (Clean Architecture)

| Layer          | Contents                                                               |
| -------------- | ---------------------------------------------------------------------- |
| Domain         | Entities below, `Permission` constants                                |
| Application    | `IPermissionService`, role-assignment commands/queries                 |
| Infrastructure | EF Core configurations, migrations, seeding, permission cache          |
| API            | Authorization policies/handler, `/api/me/permissions`, admin endpoints |

## Entities

### User

| Property              | Type           | Constraints                          |
| --------------------- | -------------- | ------------------------------------ |
| Id                    | Guid           | PK                                   |
| ExternalId            | string(64)     | Required, unique index (Entra `oid`) |
| Email                 | string(256)    | Required, unique index               |
| DisplayName           | string(200)    | Required                             |
| IsActive              | bool           | Default true                         |
| CreatedAt / UpdatedAt | DateTimeOffset | Required                             |

### Role

| Property    | Type           | Constraints                                                      |
| ----------- | -------------- | ---------------------------------------------------------------- |
| Id          | int            | PK                                                                 |
| Name        | string(100)    | Required, unique index                                             |
| Description | string(500)    | Optional                                                           |
| IsSystem    | bool           | System roles cannot be deleted or renamed                          |
| Rank        | int            | Required, non-unique index. Lowest number = highest privilege; drives "Role hierarchy and assignment scope" |
| CreatedAt   | DateTimeOffset | Required                                                           |

- `Rank` keeps the hierarchy data-driven rather than hardcoded in C#, so the assignment-scope rule below can be evaluated in SQL. Every custom role created at runtime must be given a rank. Seeded ranks are spaced by 10 so custom roles fit between them.

### Permission

| Property    | Type        | Constraints                                      |
| ----------- | ----------- | ------------------------------------------------ |
| Id          | int         | PK                                               |
| Key         | string(100) | Required, unique index, format `resource:action` |
| Description | string(500) | Optional                                         |
| FeatureId   | int         | FK -> Feature, required                          |

### Feature

| Property              | Type           | Constraints                          |
| ---------------------- | -------------- | ------------------------------------- |
| Id                    | int            | PK                                    |
| Name                  | string(100)    | Required, unique index                |
| Description           | string(500)    | Optional                              |
| IsEnabled             | bool           | Default true                          |
| CreatedAt / UpdatedAt | DateTimeOffset | Required                              |

- Managed exclusively by `SuperAdmin` (permission `feature:manage`) via the admin UI — see "API contract".
- A Feature only groups existing code-defined Permissions and optionally toggles their visibility; it does not itself grant access, and creating one does not create a new enforceable permission.

### UserRole (join)

| Property   | Type           | Constraints              |
| ---------- | -------------- | ------------------------ |
| UserId     | Guid           | FK -> User, composite PK |
| RoleId     | int            | FK -> Role, composite PK |
| AssignedBy | Guid?          | FK -> User, audit        |
| AssignedAt | DateTimeOffset | Audit                    |

### RolePermission (join)

| Property     | Type | Constraints                    |
| ------------ | ---- | ------------------------------ |
| RoleId       | int  | FK -> Role, composite PK       |
| PermissionId | int  | FK -> Permission, composite PK |

## Relationships and delete behavior

- User 1..\* UserRole: cascade delete (or soft-delete users via `IsActive`; prefer soft delete).
- Role 1..\* UserRole: restrict delete while users are assigned.
- Role 1..\* RolePermission: cascade.
- Permission 1..\* RolePermission: restrict. Permissions are removed only through a migration.
- Feature 1..\* Permission: restrict delete while permissions reference it.

## EF Core configuration

```csharp
b.Entity<UserRole>().HasKey(x => new { x.UserId, x.RoleId });
b.Entity<RolePermission>().HasKey(x => new { x.RoleId, x.PermissionId });
b.Entity<User>().HasIndex(x => x.ExternalId).IsUnique();
b.Entity<User>().HasIndex(x => x.Email).IsUnique();
b.Entity<Role>().HasIndex(x => x.Name).IsUnique();
b.Entity<Permission>().HasIndex(x => x.Key).IsUnique();
b.Entity<Feature>().HasIndex(x => x.Name).IsUnique();
b.Entity<Permission>()
    .HasOne<Feature>()
    .WithMany(f => f.Permissions)
    .HasForeignKey(x => x.FeatureId)
    .OnDelete(DeleteBehavior.Restrict);
```

## Permission key convention

- Format: `<resource>:<action>`, lowercase, e.g. `incident:create`, `report:export`.
- `<resource>` is the primary entity name in singular kebab-case (`User` -> `user`, `AuditLog` -> `audit-log`); if there is no entity, use a singular noun. The grouping Feature is named after the entity (`User`).
- Feature/action specific, never page specific.
- Standard verbs: `view`, `create`, `update`, `delete`; domain verbs allowed (`assign`, `close`, `export`, `manage-roles`).
- Keys are declared once in a static `Permission` class in Domain; the seeder syncs the table from it.
- Each key's `FeatureId` is assigned by the seeder based on a feature declared alongside the constant; Features are seeded first so the FK resolves.

## Seeding

- Seed all `Feature` rows referenced by `Permission` constants (idempotent upsert by `Name`), then seed all `Permission` constants (idempotent upsert by `Key`).
- Seed system roles (`SuperAdmin`, `Admin`, `Manager`, `Agent`, `Viewer`) with default permission mappings:

| Role       | Rank | Permissions                                                                                                      |
| ---------- | ---- | ---------------------------------------------------------------------------------------------------------------- |
| SuperAdmin | 10   | all, including `feature:manage` and `role:manage-permissions`                                                    |
| Admin      | 20   | all, except `feature:manage` and `role:manage-permissions`                                                       |
| Manager    | 30   | incident:view/create/update/assign/close, report:view/export, user:view/create/update/delete/manage-roles       |
| Agent      | 40   | incident:view/create/update                                                                                       |
| Viewer     | 50   | incident:view, report:view                                                                                       |

- `SuperAdmin` and `Admin` are both seeded with `IsSystem = true` (cannot be deleted or renamed). `feature:manage` (create/edit Features) and `role:manage-permissions` (edit a role's permission set) are exclusive to `SuperAdmin` — `Admin` cannot grant itself or others those permissions through the UI.
- `Manager` holds the `user:*` keys so it can administer its own team, but those keys are **scoped** — a Manager may only act on Agent and Viewer users. See "Role hierarchy and assignment scope".
- New users default to `Viewer` (least privilege). The default role (`SystemRole.DefaultRoleId`) must not be deletable, even though it is not `IsSystem`.
- `Role` and `Feature` ids below 1000 are reserved for seed data; rows created at runtime start at 1000, so later seed migrations cannot collide with them.

## Role hierarchy and assignment scope

Holding `user:create`/`user:update`/`user:delete`/`user:manage-roles` says *that* an actor may
administer users; `Role.Rank` says *which* users and *which* roles. An actor's **effective rank** is
`MIN(Role.Rank)` across their active roles.

| Actor      | May add / update / delete users holding | May grant or remove roles        |
| ---------- | --------------------------------------- | -------------------------------- |
| SuperAdmin | any role                                | any role                         |
| Admin      | Admin, Manager, Agent, Viewer           | Admin, Manager, Agent, Viewer    |
| Manager    | **Agent, Viewer only**                  | **Agent, Viewer only**           |
| Agent      | — (holds no `user:*` keys)             | —                                |
| Viewer     | — (holds no `user:*` keys)             | —                                |

Equivalently, an actor may act on a target role whose `Rank` is greater than their own; acting on a
**peer** (equal rank) is allowed only for `IsSystem` roles — which is exactly `SuperAdmin` and
`Admin`. So an Admin may manage another Admin, but a Manager may not manage another Manager.

- A request that targets a user above the actor's scope, or that would grant a role above it, is
  rejected with `403` — the permission key alone is never sufficient.
- The same boundary applies to a user's *current* roles and the roles being *assigned*: a Manager
  cannot promote an Agent to Manager, nor edit a user who already holds Manager or above.
- A request must not leave zero active users holding `SuperAdmin` (see "Enforcement").
- An actor may not soft-delete themselves, nor lower their own effective rank.

## Effective permissions

```csharp
var keys = await db.UserRoles
    .Where(ur => ur.User.ExternalId == oid && ur.User.IsActive)
    .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Key))
    .Distinct()
    .ToListAsync();
```

- Cache per user for about 5 minutes. Invalidate on role assignment or role-permission changes.
- Inactive or unknown users resolve to an empty set.

## Enforcement

- Every endpoint uses `[Authorize(Policy = Permission.X)]`, backed by a `PermissionRequirement` and `PermissionHandler` that call `IPermissionService`.
- Return 401 when unauthenticated and 403 when authenticated but lacking permission.
- Resource-level rules (e.g. only the assignee may close) use resource-based authorization on top of permissions.
- User-administration commands must additionally enforce the rank boundary in "Role hierarchy and assignment scope" — the policy check grants the *capability*, the rank check limits its *scope*. Both return 403 on failure.
- Role-assignment commands must reject a change that would leave zero users holding the `SuperAdmin` role, to prevent locking the system out of role/feature management entirely.

## API contract

`GET /api/me/permissions`

```json
{
  "userId": "guid",
  "roles": ["Manager"],
  "permissions": ["incident:create", "report:view"]
}
```

Admin endpoints (require `user:manage-roles` unless noted):

- `GET /api/roles`
- `PUT /api/users/{id}/roles`
- `PUT /api/roles/{id}/permissions` — requires `role:manage-permissions` (`SuperAdmin` only)

User administration endpoints — all subject to the rank boundary above, so a Manager reaching an
Admin or another Manager gets 403 despite holding the key:

- `GET /api/users`, `GET /api/users/{id}` — require `user:view`
- `POST /api/users` — requires `user:create`
- `PUT /api/users/{id}` — requires `user:update`
- `DELETE /api/users/{id}` — requires `user:delete`; soft delete (`IsActive = false`)

Feature admin endpoints (require `feature:manage`, `SuperAdmin` only):

- `GET /api/features`
- `POST /api/features`
- `PUT /api/features/{id}`

## Auditing

Role assignments record `AssignedBy` and `AssignedAt`. Log all role and permission changes with actor, target and timestamp. Feature create/edit is logged the same way.

## Out of scope (for now)

Per-user permission overrides, tenant-scoped roles, deny rules, and dynamic/no-code permission creation (new `Permission` rows still require a code change and seeder sync — `Feature` management only groups and toggles visibility of existing ones). Add `TenantId` to `UserRole` (and its PK) if tenancy is needed later.
