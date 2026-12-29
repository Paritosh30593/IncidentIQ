# CRUD Setup Plan — User (Users page)

Source spec: `Backend/.claude/_specs/users.md` (written as part of this command — no Users spec
existed; it is derived from `Backend/.claude/_specs/rbac.md`, which already defines the `User`
entity, plus the access-control answers confirmed with the user).

> **Status: plan only.** No source code, migrations, or seed data have been written. Nothing in this
> file is applied until the user reviews it and explicitly asks for execution.

## Summary

- **Table Name**: `User`, schema `rbac`
- **Entity Name**: `User`
- **Type**: **Existing** — table, configuration, indexes and FKs already exist
  (`20261102061728_AddRbacEntities` → `20261217150758_MoveRbacEntitiesToRbacSchema`). This slice adds
  the vertical CRUD stack on top; it does **not** recreate the table.
- **System Versioning**: **Yes — already enabled.** `UserConfiguration` and `UserRoleConfiguration`
  already call `IsTemporal` with `ValidFrom`/`ValidTo`. No versioning change is planned for `User`;
  see §7 for how this is verified. `Role` is **not** temporal and stays non-temporal.
- **CRUD Coverage**: `GetById`, `GetAll` (paged), `Create`, `Update`, `Delete` (soft), plus
  `AssignRoles`.
- **Access control**: `users:view/create/update/delete/manage-roles`, granted to SuperAdmin, Admin
  and Manager only. **Agent and Viewer hold none of them and get `403` on every endpoint** — this is
  the mechanism that makes the `/users` page inaccessible to them.
- **Schema change**: one new column, `rbac.Role.Rank`, which makes the role hierarchy data-driven.

### Decisions confirmed with the user

| Question | Decision |
| -------- | -------- |
| Who holds `users:*` | SuperAdmin, Admin **and Manager**, each scoped by rank: SuperAdmin any user; Admin any user except SuperAdmin; **Manager only Agent and Viewer users** — not another Manager, and it cannot grant `Manager` or above. Recorded in `rbac.md` → "Role hierarchy and assignment scope". |
| Delete semantics | **Soft delete** (`IsActive = false`). |
| Role assignment | **In scope** — `Create`/`Update` take `RoleIds`, `Get`/`GetAll` return roles, plus `PUT /api/users/{id}/roles`. |

### Assumptions to confirm before execution

1. **Self guard is derived** (guard **G5**): an actor cannot soft-delete themselves or lower their
   own effective rank, to prevent accidental self-lockout. Now also written into `rbac.md`.
2. **`Role.Rank` as a column** rather than a hardcoded C# map, to stay consistent with "roles and
   permissions are DB-backed, not hardcoded". Seeded roles get ranks 1-5; any future custom role
   must be given a rank.
3. **Peer management keys off `IsSystem`.** "Admin: all except …" means an Admin may manage a peer
   Admin, while "Manager may add/update/delete agents and viewers" means a Manager may *not* manage a
   peer Manager. Rather than a second column, the plan expresses this as: `Rank > actorRank`, or
   `Rank == actorRank` when the actor's role is `IsSystem` — which is already seeded `true` on
   exactly `SuperAdmin` and `Admin`. Replace with an explicit column if custom system roles are ever
   added.

**Resolved** (was an open item in the first draft): `rbac.md` has been updated — Manager's seed row
now carries the five `users:*` keys, the `Role` entity gained `Rank`, and a new "Role hierarchy and
assignment scope" section is the normative source for the boundary. `users.md` matches it.

### Blocking gap this plan must close first

"Not accessible by Agent, Viewer" is **not enforceable today**. The RBAC *data* model is in place
(entities, configurations, migrations, role seed) and `IPermissionService`/`IPermissionQueries`
resolve effective permission keys, but there is **no**:

- `Permissions` constants class in Domain,
- `Feature` / `Permission` / `RolePermission` seed data (only `Role` rows are seeded),
- `PermissionRequirement` / authorization handler / registered policies.

`AddAuthorizationBuilder()` is called in `ConfigureServicesExtension` with no policies, and the only
existing endpoint uses a bare `[Authorize]`. So §1 below is a prerequisite phase, not optional
polish — without it `[Authorize(Policy = ...)]` would throw at request time.

### Out of scope / follow-ups

- `GET /api/me/permissions` does not exist. Backend enforcement returns `403`, but the frontend
  cannot *hide* the `/users` nav link from Agent/Viewer until that endpoint ships. Worth a separate
  slice, and it is what the frontend `/users` route guard will need.
- `GET /api/roles` (to populate the role picker on the page) — not planned here; the page can be
  built against the role list returned per user, but a dedicated endpoint is the clean answer.
- Permission keys for other resources (`incidents:*`, `reports:*`, `features:manage`,
  `roles:manage-permissions`) are **not** seeded by this slice — each ships with its own feature, so
  no key exists in the table without an endpoint enforcing it.
- Tests: excluded per `CLAUDE.md` ("**DO NOT** add test cases for now"), so the Unit/Integration test
  sections the `/crud-setup` command would normally require are intentionally omitted; §6 covers
  manual verification instead.

### Documentation check

`CLAUDE.md` requires checking library/framework docs via the Context7 MCP server before writing
code. **Context7 is not available in this session** — no `mcp__context7__*` tools are exposed. At
execution time, the following must be checked against docs before the corresponding code is written:

- ASP.NET Core authorization — `IAuthorizationRequirement` / `AuthorizationHandler<T>` /
  `AddAuthorizationBuilder().AddPolicy(...)` (`Microsoft.AspNetCore.Authorization`, .NET 10).
- `Ardalis.ApiEndpoints` 4.1.0 — `EndpointBaseAsync` request/result generic combinations.
- EF Core 10 — `UpdateData`/`InsertData` in migrations, `HasData` with composite-key join entities.

---

## 1. Prerequisite — permission enforcement pipeline

### 1.1 Permission keys (Domain)

**New file**: `App/IC.Domain/Constants/Permissions.cs`

- `public static class Permissions` holding `const string` keys, named per `rbac.md`'s
  `<resource>:<action>` convention:
  - `UsersView = "users:view"`, `UsersCreate = "users:create"`, `UsersUpdate = "users:update"`,
    `UsersDelete = "users:delete"`, `UsersManageRoles = "users:manage-roles"`.
- A nested `public static class Features` with `UserManagement = "UserManagement"`.
- A `public static readonly IReadOnlyList<string> All` (or a `Key → FeatureName` map) that policy
  registration (§1.3) and the seeder (§1.2) both iterate, so a new key cannot be added without
  getting both a policy and a seed row.
- Naming note: `Permissions` (plural, `IC.Domain.Constants`) is deliberately distinct from the
  `Permission` entity (`IC.Domain.Entities`) — both namespaces may be imported in the same file, so
  the names must not collide.

### 1.2 Seed data (Infrastructure)

Mirrors the existing `Persistence/Seed/RoleData.cs` pattern — static arrays with fixed ids and a
static `SeededAt`, consumed by `HasData` in the entity configurations (EF `HasData` snapshots values
at migration-build time, so `DateTime.UtcNow` must not be used).

| New file | Contents |
| -------- | -------- |
| `Persistence/Seed/FeatureData.cs` | `Feature { Id = 1, Name = "UserManagement", Description = ..., IsEnabled = true, CreatedAt = SeededAt, UpdatedAt = SeededAt }` |
| `Persistence/Seed/PermissionData.cs` | `Permission` rows `Id = 1..5` for the five `users:*` keys, all `FeatureId = 1`, keys taken from the `Permissions` constants (not re-typed as literals) |
| `Persistence/Seed/RolePermissionData.cs` | `RolePermission` rows: the cross product of `RoleId ∈ {1 SuperAdmin, 2 Admin, 3 Manager}` × `PermissionId ∈ {1..5}` — 15 rows. **No rows for RoleId 4 (Agent) or 5 (Viewer).** |

**Modified**: `FeatureConfiguration.cs`, `PermissionConfiguration.cs`, `RolePermissionConfiguration.cs`
each gain `builder.HasData(...)`, matching how `RoleConfiguration` already seeds `RoleData.Roles`.

### 1.3 Authorization handler and policies (WebAPI)

| New file | Contents |
| -------- | -------- |
| `App/IC.WebAPI/Authorization/PermissionRequirement.cs` | `IAuthorizationRequirement` carrying a single `PermissionKey` string |
| `App/IC.WebAPI/Authorization/PermissionAuthorizationHandler.cs` | `AuthorizationHandler<PermissionRequirement>`; reads the actor's `oid` from `ICurrentUserService.ExternalId`, calls `IPermissionService.HasPermissionAsync`, then `context.Succeed(requirement)` or leaves it unhandled (→ `403`) |

**Modified**: `App/IC.WebAPI/StartupExtensions/ConfigureServicesExtension.cs`

- Register the handler: `builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();`
- Replace the bare `builder.Services.AddAuthorizationBuilder();` with a loop that adds one policy per
  key in `Permissions.All`, each with a `PermissionRequirement` and `RequireAuthenticatedUser()`.
  A loop is preferred over a custom `IAuthorizationPolicyProvider` — the key set is static and known
  at startup, so the simpler mechanism is enough.

Unauthenticated → `401` (JWT bearer), authenticated but missing the key → `403`, as `rbac.md`
requires.

### 1.4 Current-user identity (`oid`) — existing gap

**Modified**: `App/IC.Application/ServiceContracts/Common/ICurrentUserService.cs` and
`App/IC.WebAPI/Services/CurrentUserService.cs`

- Add `string ExternalId { get; }`, reading the Entra `oid` claim
  (`http://schemas.microsoft.com/identity/claims/objectidentifier`, or `"oid"` when inbound claim
  mapping is disabled). The authorization handler and every rank guard key off `ExternalId`, because
  that is what `IPermissionService` and `PermissionQueries` already take.
- **Flag for verification at execution time:** `CurrentUserService.UserId` currently parses
  `ClaimTypes.NameIdentifier`, which for an Entra v2 token is the `sub` claim — a per-application
  pairwise identifier, **not** the internal `rbac.User.Id`. `AuditSaveChangesInterceptor` writes that
  value into `User.CreatedBy`/`UpdatedBy`, which are FK-constrained to `rbac.User.Id`
  (`FK_User_CreatedBy_User_Id`, `OnDelete(Restrict)`). If `sub` does not match a real user row, every
  insert from the new Create endpoint will fail the FK. Resolution (confirm during execution): have
  `ICurrentUserService` expose the internal id resolved from `ExternalId` — a `Guid?` looked up once
  per request via `IUserQueries.GetIdByExternalIdAsync` — and leave `null` when unresolved. This is
  pre-existing and only surfaces now because this is the first slice that writes rows.

---

## 2. Domain Layer (`IC.Domain`)

**Modified**: `App/IC.Domain/Entities/Role.cs`

```csharp
public int Rank { get; set; }   // 1 = highest privilege; see users.md
```

- XML doc comment explaining that lower means more privileged and that it drives the
  privilege-escalation guard.
- **No change to `User.cs`, `UserRole.cs`** — both already carry every field this slice needs
  (`UserRole.AssignedBy`/`AssignedAt` already satisfy `rbac.md`'s auditing requirement).

**New**: `App/IC.Domain/Constants/Permissions.cs` (see §1.1).

---

## 3. Infrastructure Layer (`IC.Infrastructure`)

### 3.1 Entity configuration

**Modified**: `Persistence/EntityConfigurations/RoleConfiguration.cs`

- `builder.Property(x => x.Rank).IsRequired();`
- `builder.HasIndex(x => x.Rank).HasDatabaseName("IDX_Role_Rank");` — non-unique (future custom roles
  may share a tier), named per the `IDX_TableName_ColumnName` convention in `database-standards.md`.
- `RoleData.Roles` gains `Rank = 1..5` (SuperAdmin → Viewer), which EF turns into `UpdateData` calls
  in the new migration.

No change to `UserConfiguration` / `UserRoleConfiguration`.

### 3.2 Query repository — Dapper (`Repositories/Query/`)

Per `database-standards.md`: **reads are always Dapper**, plain parameterized SQL, no LINQ-to-entities.

**Interface** — `App/IC.Application/RepositoryContracts/Query/IUserQueries.cs` (XML docs live on the
interface per `coding-standards.md`):

```csharp
Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
Task<IReadOnlyList<UserListItemDto>> GetPagedAsync(UserQueryFilter filter, CancellationToken cancellationToken = default);
Task<int> CountAsync(UserQueryFilter filter, CancellationToken cancellationToken = default);
Task<Guid?> GetIdByExternalIdAsync(string externalId, CancellationToken cancellationToken = default);
Task<bool> EmailExistsAsync(string email, Guid? excludeUserId, CancellationToken cancellationToken = default);
Task<bool> ExternalIdExistsAsync(string externalId, Guid? excludeUserId, CancellationToken cancellationToken = default);
Task<int?> GetEffectiveRankAsync(Guid userId, CancellationToken cancellationToken = default);
Task<ActorScope> GetActorScopeByExternalIdAsync(string externalId, CancellationToken cancellationToken = default);
Task<IReadOnlyList<RoleRank>> GetRanksForRoleIdsAsync(IReadOnlyCollection<int> roleIds, CancellationToken cancellationToken = default);
Task<int> CountActiveUsersInRoleAsync(int roleId, Guid? excludeUserId, CancellationToken cancellationToken = default);
```

**Implementation** — `App/IC.Infrastructure/Repositories/Query/UserQueries.cs`

- Constructor-injects `DapperContext`, mirrors `PermissionQueries`/`TestQueries` exactly:
  `using IDbConnection connection = _context.CreateConnection();` plus a `CommandDefinition`
  carrying the `CancellationToken`.
- `GetByIdAsync` — one query for the user, a second for their roles (or a single multi-mapped query
  on `Id`); returns `null` when missing.
- `GetPagedAsync` — `WHERE (@IncludeInactive = 1 OR u.IsActive = 1) AND (@Search IS NULL OR
  u.Email LIKE @Search OR u.DisplayName LIKE @Search)`, `ORDER BY u.DisplayName`,
  `OFFSET/FETCH NEXT`. Role names per user come back as a joined/`STRING_AGG` column to avoid N+1.
  `CountAsync` applies the identical `WHERE` for the paging total.
- `GetEffectiveRankAsync` — `SELECT MIN(r.Rank) FROM [rbac].[UserRole] ur INNER JOIN [rbac].[Role] r
  ... WHERE ur.UserId = @UserId`; gives the **target's** tier. `null` means "no roles" and is treated
  as the weakest tier.
- `GetActorScopeByExternalIdAsync` — the same aggregate for the **actor**, joined through
  `[rbac].[User]` on `ExternalId` with `IsActive = 1`, returning both halves of the boundary:
  `TOP (1) r.Rank, r.IsSystem ... ORDER BY r.Rank` → `ActorScope { int? Rank, bool IsSystemRole }`.
  `IsSystemRole` is what allows Admin-manages-Admin while forbidding Manager-manages-Manager, so it
  must come from the *same* row as the minimum rank.
- `GetRanksForRoleIdsAsync` — returns `RoleRank { int RoleId, int Rank }` for the requested ids, so
  the service can both check existence (G8) and compare ranks (G2) from one round trip.
- `ActorScope` and `RoleRank` are small read models; they live next to the other query contracts in
  `IC.Application/RepositoryContracts/Query/` rather than in `DTOs/`, since they never cross the API
  boundary.
- `CountActiveUsersInRoleAsync` — backs the SuperAdmin lockout guard; `excludeUserId` lets the
  service ask "how many *other* active SuperAdmins would remain".
- All identifiers bracketed and schema-qualified (`[rbac].[User]`, `[rbac].[UserRole]`,
  `[rbac].[Role]`), matching `PermissionQueries`; reserved words such as `[Key]` stay bracketed.

### 3.3 Command repository — EF Core (`Repositories/Command/`)

This creates the `Repositories/Command/` folder, which `database-standards.md` prescribes but which
does not exist yet. **Writes are always EF Core** via `AppDbContext`, so change tracking applies the
configured constraints and `AuditSaveChangesInterceptor` fills the audit columns.

**Interface** — `App/IC.Application/RepositoryContracts/Command/IUserCommands.cs`:

```csharp
Task<User> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);   // tracked, Include(UserRoles)
Task AddAsync(User user, CancellationToken cancellationToken = default);
void ReplaceRoles(User user, IReadOnlyCollection<int> roleIds, Guid? assignedBy);
Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
```

**Implementation** — `App/IC.Infrastructure/Repositories/Command/UserCommands.cs`

- Constructor-injects `AppDbContext`.
- `GetForUpdateAsync` — tracked (**no** `AsNoTracking`), `Include(u => u.UserRoles)`.
- `ReplaceRoles` — diffs the existing `UserRoles` against `roleIds`; removes dropped rows, adds new
  ones with `AssignedBy = assignedBy` and `AssignedAt = DateTime.UtcNow`. Untouched roles keep their
  original `AssignedAt` so the audit trail is not rewritten.
- Update and soft-delete need no dedicated methods: the service mutates the tracked entity
  (`IsActive = false` for delete) and calls `SaveChangesAsync`.
- Multi-statement operations (user + roles) are wrapped by the service in `IUnitOfWork`
  `BeginAsync`/`CommitAsync`/`RollbackAsync`.

### 3.4 DI registration

**Modified**: `App/IC.Infrastructure/ServiceExtensions.cs`

```csharp
services.AddScoped<IUserQueries, UserQueries>();
services.AddScoped<IUserCommands, UserCommands>();
```

---

## 4. Application Layer (`IC.Application`)

### 4.1 DTOs — `App/IC.Application/DTOs/User/`

| File | Contents |
| ---- | -------- |
| `UserDto.cs` | `Id`, `ExternalId`, `Email`, `DisplayName`, `IsActive`, `CreatedAt`, `UpdatedAt`, `IReadOnlyList<UserRoleDto> Roles` |
| `UserListItemDto.cs` | `Id`, `Email`, `DisplayName`, `IsActive`, `Roles` (names) — the grid row |
| `UserRoleDto.cs` | `RoleId`, `Name`, `Rank`, `AssignedAt` |
| `CreateUserRequest.cs` | `ExternalId`, `Email`, `DisplayName`, `IReadOnlyList<int> RoleIds` (optional → defaults to Viewer) |
| `UpdateUserRequest.cs` | `[FromRoute] Id`, `Email`, `DisplayName`, `IsActive`, `RoleIds` |
| `AssignRolesRequest.cs` | `[FromRoute] Id`, `IReadOnlyList<int> RoleIds` |
| `UserQueryFilter.cs` | `Page` (default 1), `PageSize` (default 25, capped 100), `Search`, `IncludeInactive` (default false) |
| `PagedResult.cs` | `IReadOnlyList<T> Items`, `Page`, `PageSize`, `TotalCount` — generic, placed in `DTOs/Common/` for reuse |

Mapping is manual (`new UserDto { ... }`), matching `TestService` — no AutoMapper is referenced
anywhere in the solution.

### 4.2 Exceptions — `App/IC.Application/Exceptions/`

`ExceptionHandlingMiddleware._statusMap` is an exact-type dictionary with no `403`/`409` entries, so
two small exception types are added and registered:

- `ForbiddenException` → `403` (every guard violation in §4.3)
- `ConflictException` → `409` (duplicate `Email` / `ExternalId`)

**Modified**: `App/IC.WebAPI/Middleware/ExceptionHandlingMiddleware.cs` — two new `_statusMap`
entries. The existing `KeyNotFoundException` → `404` mapping is reused for "user not found".

### 4.3 Service

**Interface** — `App/IC.Application/ServiceContracts/User/IUserService.cs`:

```csharp
Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
Task<PagedResult<UserListItemDto>> GetAllAsync(UserQueryFilter filter, CancellationToken cancellationToken = default);
Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
Task<UserDto> UpdateAsync(UpdateUserRequest request, CancellationToken cancellationToken = default);
Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);          // soft delete
Task<UserDto> AssignRolesAsync(AssignRolesRequest request, CancellationToken cancellationToken = default);
```

**Implementation** — `App/IC.Application/Services/User/UserService.cs`. Injects `IUserQueries`,
`IUserCommands`, `IUnitOfWork`, `ICurrentUserService`, `IPermissionService`,
`ILogger<UserService>`; every dependency null-checked in the constructor (house style).

#### Guards

Endpoint-level permission checks (**G1**) are handled by the policies in §1.3. The service enforces
the rest, because they depend on *which* rows are being touched:

| Guard | Rule | Applies to | Failure |
| ----- | ---- | ---------- | ------- |
| **G2** Assignment rank | Every requested `RoleId` must satisfy `Rank > actorRank`, or `Rank == actorRank` when `actorIsSystemRole` | Create, Update, AssignRoles | `403` |
| **G3** Target rank | Target's current effective rank must satisfy the same test as G2 | Update, Delete, AssignRoles | `403` |
| **G4** SuperAdmin lockout | The change must not leave zero active SuperAdmin users | Update (`IsActive`/roles), Delete, AssignRoles | `403` |
| **G5** Self guard *(assumption)* | Actor may not soft-delete themselves nor lower their own effective rank | Delete, Update, AssignRoles | `403` |
| **G6** Uniqueness | `Email` and `ExternalId` unique across users (excluding self on update) | Create, Update | `409` |
| **G7** Default role | Empty/absent `RoleIds` on Create → `Viewer` | Create | — |
| **G8** Unknown role | Every `RoleId` must exist | Create, Update, AssignRoles | `400` |

`actorRank` and `actorIsSystemRole` come from
`GetActorScopeByExternalIdAsync(ICurrentUserService.ExternalId)`; a null rank (actor has no roles) is
treated as the weakest tier, so such an actor can assign nothing. Both G2 and G3 share **one**
private predicate — `CanActOn(int targetRank)` — so the boundary cannot drift between "which roles
may I grant" and "whose account may I touch".

Worked examples: Manager (rank 3, `IsSystem = false`) → may act on ranks 4 and 5 only, so Agent and
Viewer. Admin (rank 2, `IsSystem = true`) → ranks 2-5, so everyone but SuperAdmin. SuperAdmin
(rank 1, `IsSystem = true`) → ranks 1-5.

#### Per-operation flow

- **GetByIdAsync** — `IUserQueries.GetByIdAsync`; `null` → `KeyNotFoundException` (→ `404`). No rank
  guard: `users:view` is sufficient to read any user.
- **GetAllAsync** — clamps `PageSize`, runs `GetPagedAsync` + `CountAsync`, returns `PagedResult`.
- **CreateAsync** — G6 → G8 → G7 → G2; builds the `User` (`IsActive = true`, audit columns left to
  `AuditSaveChangesInterceptor`), `AddAsync`, `ReplaceRoles`, `SaveChangesAsync`, all inside one
  `IUnitOfWork` transaction; re-reads through `GetByIdAsync` for the response.
- **UpdateAsync** — `GetForUpdateAsync` (`null` → `404`) → G3, G5, G6, G8, G2, then G4 if `IsActive`
  is going false or SuperAdmin is being dropped; mutates scalars, `ReplaceRoles`, commits.
- **DeleteAsync** — `GetForUpdateAsync` (`null` → `404`) → G3, G5, G4 → `IsActive = false`, commit.
  Roles are deliberately left in place so reactivation restores them; the temporal history keeps the
  pre-delete version.
- **AssignRolesAsync** — `GetForUpdateAsync` (`null` → `404`) → G3, G8, G2, G5, G4 → `ReplaceRoles`
  with `assignedBy = ICurrentUserService.UserId`, commit.
- **Cache invalidation (all mutations)** — after a successful commit, call
  `IPermissionService.InvalidateUser(user.ExternalId)` so a deactivation or role change takes effect
  immediately instead of after the 5-minute TTL. If the actor changed their *own* roles, invalidate
  the actor too.
- **Logging** — `rbac.md` requires role/permission changes to be logged with actor, target and
  timestamp: `_logger.LogInformation("User {ActorId} set roles {RoleIds} on user {TargetUserId}", ...)`
  (structured, per `coding-standards.md`), plus equivalents for create / update / soft delete.

### 4.4 DI registration

**Modified**: `App/IC.Application/ServiceExtensions.cs` — `services.AddScoped<IUserService, UserService>();`

---

## 5. API Layer (`IC.WebAPI`)

Ardalis.ApiEndpoints, one class per operation under `App/IC.WebAPI/Endpoints/Users/`, matching the
`Endpoints/Tests/Get.cs` shape (`[Route("api/users")]`, constructor-injected service, XML-documented
responses).

| File | Verb / route | Policy | Request → Result |
| ---- | ------------ | ------ | ---------------- |
| `GetById.cs` | `GET /api/users/{id:guid}` | `Permissions.UsersView` | `WithRequest<Guid>.WithActionResult<UserDto>` → `200` / `404` |
| `GetAll.cs` | `GET /api/users` | `Permissions.UsersView` | `WithRequest<UserQueryFilter>.WithActionResult<PagedResult<UserListItemDto>>` (`[FromQuery]`) → `200` |
| `Create.cs` | `POST /api/users` | `Permissions.UsersCreate` | `WithRequest<CreateUserRequest>.WithActionResult<UserDto>` → `201 CreatedAtRoute` / `400` / `409` |
| `Update.cs` | `PUT /api/users/{id:guid}` | `Permissions.UsersUpdate` | `WithRequest<UpdateUserRequest>.WithActionResult<UserDto>` → `200` / `403` / `404` / `409` |
| `Delete.cs` | `DELETE /api/users/{id:guid}` | `Permissions.UsersDelete` | `WithRequest<Guid>.WithActionResult` → `204` / `403` / `404` |
| `AssignRoles.cs` | `PUT /api/users/{id:guid}/roles` | `Permissions.UsersManageRoles` | `WithRequest<AssignRolesRequest>.WithActionResult<UserDto>` → `200` / `403` / `404` |

- Every class is decorated `[Authorize(Policy = Permissions.X)]` — **never a bare `[Authorize]`**, which
  would let Agent and Viewer through.
- `UpdateUserRequest` / `AssignRolesRequest` bind `Id` from the route (`[FromRoute]`) and the rest
  from the body, since Ardalis takes a single request object.
- Endpoints stay thin: bind, call the service, translate to an `ActionResult`. All validation and
  guards live in the service; the middleware maps thrown exceptions to status codes.

---

## 6. Migrations

Two new migrations under `App/IC.Infrastructure/Persistence/Migrations/`, generated with
`dotnet ef migrations add <Name> --project App/IC.Infrastructure --startup-project App/IC.WebAPI`.
Existing migrations are **never** edited (`database-standards.md`).

1. **`AddRoleRank`**
   - `AddColumn<int>("Rank", "Role", schema: "rbac", nullable: false, defaultValue: 0)`
   - `CreateIndex("IDX_Role_Rank", "Role", "Rank", schema: "rbac")`
   - Five `UpdateData` calls setting `Rank` 1-5 on `Role` ids 1-5 (EF emits these from the changed
     `RoleData.Roles`)
   - `Down`: drop index, drop column
2. **`SeedUserManagementPermissions`**
   - `InsertData` → `rbac.Feature` (1 row), `rbac.Permission` (5 rows), `rbac.RolePermission`
     (15 rows: roles 1-3 × permissions 1-5)
   - `Down`: `DeleteData` in reverse FK order — `RolePermission`, then `Permission`, then `Feature`

Review points on the generated files before applying:

- No `AlterTable`/`DropTable` touching `rbac.User` or `rbac.UserRole` — this slice must not alter the
  existing temporal tables. EF can emit `SYSTEM_VERSIONING = OFF/ON` wrappers for temporal tables; as
  `Role` is not temporal, none should appear.
- `rbac.RolePermission` carries **no** rows for `RoleId` 4 or 5.
- Then `dotnet ef database update` against a local DB, and verify in the DB that
  `rbac.RolePermission` has exactly 15 rows and none for Agent/Viewer.

No new SQL scripts under `Persistence/Scripts/**` are needed — this slice adds no views, functions,
procedures or triggers.

### Manual verification (in place of automated tests)

With tests excluded by `CLAUDE.md`, execution is verified by hand against a local DB plus a token per
role:

1. Agent and Viewer tokens → `403` on all six endpoints (the headline requirement).
2. Manager token → `200` creating/updating/deleting an **Agent or Viewer** user; `403` when assigning
   `Manager`, `Admin` or `SuperAdmin` (G2), and `403` when updating or deleting a user who already
   holds `Manager`, `Admin` or `SuperAdmin` (G3). The peer case — Manager acting on another
   Manager — is the one that distinguishes this boundary from "equal or below", so test it
   explicitly.
3. Admin token → `403` when assigning `SuperAdmin` (G2); `200` when assigning `Admin` and below,
   including acting on a peer Admin.
4. SuperAdmin token → full access; `403` when the change would remove the last active SuperAdmin (G4)
   or when self-deleting (G5).
5. No token → `401`, not `403`.
6. Duplicate `Email` → `409`; unknown `RoleId` → `400`; unknown user id → `404`.
7. After a soft delete, permission resolution through `PermissionQueries` returns an empty set for
   that user, confirming `IsActive = 0` plus cache invalidation actually revokes access.

---

## 7. System Versioning Verification

`User` and `UserRole` are already temporal and this slice does not change that; verification
confirms the CRUD operations exercise history correctly:

- `SELECT temporal_type_desc, name FROM sys.tables WHERE schema_name(schema_id) = 'rbac'` —
  `User` and `UserRole` must remain `SYSTEM_VERSIONED_TEMPORAL_TABLE`; `Role` must remain
  `NON_TEMPORAL_TABLE` after `AddRoleRank`.
- `ValidFrom`/`ValidTo` must stay EF **shadow** properties — confirm no CLR properties for them are
  added to `User`/`UserRole` (EF rejects that mapping outright).
- After an Update and a soft Delete, `SELECT * FROM rbac.[User] FOR SYSTEM_TIME ALL WHERE Id = @id`
  must show the prior row versions, and the same query on `rbac.UserRole` must show rows removed by
  `ReplaceRoles` — i.e. the history of *who had which role when* survives, which is what makes a soft
  delete auditable.
- `AssignedBy`/`AssignedAt` on surviving `UserRole` rows must be unchanged by an unrelated role edit
  (temporal tables record *when*, not *who* — the actor columns carry that).

---

## 8. Final Review Checklist (for the execution phase)

- [ ] Naming follows `coding-standards.md`: PascalCase types/methods, `I`-prefixed interfaces,
      `_camelCase` private fields, `Async` suffix, XML docs on interfaces not implementations.
- [ ] CQRS split respected: `Repositories/Query/UserQueries.cs` is Dapper-only,
      `Repositories/Command/UserCommands.cs` is EF-only, neither mixes the two.
- [ ] `IDX_Role_Rank` matches the `IDX_TableName_ColumnName` convention; no other constraints added
      or renamed.
- [ ] `Permissions` constants are the single source for both policy registration and seed rows — no
      permission key literal is typed twice.
- [ ] Every `Endpoints/Users/*.cs` carries `[Authorize(Policy = ...)]`; **no bare `[Authorize]`**.
- [ ] `rbac.RolePermission` seed contains no Agent (4) or Viewer (5) rows; confirmed in the DB after
      `database update`.
- [ ] Guards G2-G8 implemented in the service, each with the status code in §4.3, and each covered by
      the manual verification in §6.
- [ ] `IPermissionService.InvalidateUser` called after every successful mutation.
- [ ] Role and permission changes logged with actor, target and timestamp (`rbac.md` auditing).
- [ ] DI registrations added in `IC.Application/ServiceExtensions.cs` and
      `IC.Infrastructure/ServiceExtensions.cs`; app starts without a DI or policy resolution error.
- [ ] `ICurrentUserService` identity gap (§1.4) resolved — `CreatedBy`/`UpdatedBy` hold a real
      `rbac.User.Id` or `null`, and `Create` does not fail `FK_User_CreatedBy_User_Id`.
- [ ] Both migrations generated, reviewed per §6, and applied to a local DB; temporal checks in §7 pass.
- [x] `rbac.md` amended — Manager seed row, `Role.Rank`, and the "Role hierarchy and assignment
      scope" section; `users.md` matches.
- [ ] G2 and G3 evaluate the **same** `CanActOn` predicate, and a Manager acting on another Manager
      is rejected (the peer case).
- [ ] No test projects touched (`CLAUDE.md`).

---

## 9. Execution Record (2026-12-28)

Executed in full. Solution builds clean (0 warnings, 0 errors); both migrations generated and applied to
`(localdb)\mssqllocaldb`; the app boots and all six routes answer `401` unauthenticated.

Verified against the local DB: ranks 1-5 seeded with `IsSystem` true on SuperAdmin/Admin only; exactly 15
`rbac.RolePermission` rows across roles 1-3 with **none** for Agent (4) or Viewer (5); five `users:*`
permissions under the `UserManagement` feature; `User`/`UserRole` still
`SYSTEM_VERSIONED_TEMPORAL_TABLE` and `Role` still `NON_TEMPORAL_TABLE`; `IDX_Role_Rank` present and
non-unique.

Deviations from the plan as written, with reasons:

1. **No `IUnitOfWork` transaction** (§3.3, §4.3). Each operation now lands in a single
   `SaveChangesAsync`, which EF already executes atomically, so an explicit transaction adds nothing —
   and it would actively break the managed-identity path, where `EnableRetryOnFailure` installs
   `SqlServerRetryingExecutionStrategy`, which rejects user-initiated transactions.
2. **Route id moved out of the Application DTOs** (§4.1). `IC.Application` does not reference MVC, so it
   cannot carry `[FromRoute]`. The service takes `UpdateAsync(Guid id, UpdateUserRequest request)` /
   `AssignRolesAsync(Guid id, AssignRolesRequest request)`, and the route+body binding models
   (`UpdateUserApiRequest`, `AssignRolesApiRequest`) live beside their endpoints in `IC.WebAPI`.
3. **`Created($"/api/users/{id}", result)` instead of `CreatedAtRoute`** (§5), which would couple the
   Create endpoint to another endpoint class by route name.
4. **New `IC.Domain/Constants/SystemRoles.cs`.** The service needs the Viewer and SuperAdmin ids for G7
   and G4, but `RoleData` lives in Infrastructure, which Application cannot reference. Role ids, names
   and ranks now live in Domain, and `RoleData` seeds from them.
5. **New `IC.WebAPI/Middleware/CurrentUserMiddleware.cs`.** §1.4 called for the internal user id to be
   resolved once per request; a middleware is what makes that possible without blocking on async inside
   `AuditSaveChangesInterceptor`, which reads `UserId` synchronously. `ICurrentUserService` gained
   `ResolveUserIdAsync` for it to call.
6. **Migrations split manually** (§6). EF scaffolded the Rank column and the permission seed as one
   migration; it was removed, the `HasData` calls were temporarily disabled to scaffold `AddRoleRank`
   alone, then restored for `SeedUserManagementPermissions`, giving the two the plan specified.
7. **G8 (unknown role) throws `ArgumentOutOfRangeException`**, which `ExceptionHandlingMiddleware`
   already maps to 400, rather than introducing a third exception type.

Not done, and why: the manual role-by-role verification in §6 items 1-4 and 6-7 needs tokens for each
role against a configured Entra tenant, which this environment does not have. Items 5 (`401` when
unauthenticated) and the DB-level checks were verified as described above.

## 10. Deviation Reporting

If execution diverges from this plan — the self guard (assumption 1) is dropped, `Rank` is replaced
by a code-defined hierarchy (assumption 2), the `IsSystem` peer carve-out (assumption 3) needs its
own column instead, the `ICurrentUserService` identity fix turns out to need a wider change than
§1.4 describes, or the Context7 doc check contradicts an API used here — the deviation and its
reason will be raised with the user in the conversation as it happens, and `users.md` / `rbac.md`
updated, rather than being absorbed silently into the implementation.
