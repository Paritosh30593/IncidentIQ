using System;
using IC.Domain.Constants;
using IC.Domain.Entities;

namespace IC.Infrastructure.Persistence.Seed
{
    public static class RoleData
    {
        private static readonly DateTime SeededAt = new(2026, 12, 18, 0, 0, 0, DateTimeKind.Utc);

        public static readonly Role[] Roles =
        [
            new Role
            {
                Id = SystemRole.SuperAdminId,
                Name = SystemRole.SuperAdmin,
                Description = "Full system access, including feature and role-permission management.",
                IsSystem = true,
                Rank = SystemRole.SuperAdminRank,
                CreatedAt = SeededAt
            },
            new Role
            {
                Id = SystemRole.AdminId,
                Name = SystemRole.Admin,
                Description = "Full access to day-to-day administration, excluding feature and role-permission management.",
                IsSystem = true,
                Rank = SystemRole.AdminRank,
                CreatedAt = SeededAt
            },
            new Role
            {
                Id = SystemRole.ManagerId,
                Name = SystemRole.Manager,
                Description = "Manages incidents and reports within their team.",
                IsSystem = false,
                Rank = SystemRole.ManagerRank,
                CreatedAt = SeededAt
            },
            new Role
            {
                Id = SystemRole.AgentId,
                Name = SystemRole.Agent,
                Description = "Handles day-to-day incident work: view, create, and update incidents.",
                IsSystem = false,
                Rank = SystemRole.AgentRank,
                CreatedAt = SeededAt
            },
            new Role
            {
                Id = SystemRole.ViewerId,
                Name = SystemRole.Viewer,
                Description = "View-only access to incidents and reports. Default role for new users.",
                IsSystem = false,
                Rank = SystemRole.ViewerRank,
                CreatedAt = SeededAt
            }
        ];
    }
}
