using System;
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
                Id = 1,
                Name = "SuperAdmin",
                Description = "Full system access, including feature and role-permission management.",
                IsSystem = true,
                CreatedAt = SeededAt
            },
            new Role
            {
                Id = 2,
                Name = "Admin",
                Description = "Full access to day-to-day administration, excluding feature and role-permission management.",
                IsSystem = true,
                CreatedAt = SeededAt
            },
            new Role
            {
                Id = 3,
                Name = "Manager",
                Description = "Manages incidents and reports within their team.",
                IsSystem = false,
                CreatedAt = SeededAt
            },
            new Role
            {
                Id = 4,
                Name = "Agent",
                Description = "Handles day-to-day incident work: view, create, and update incidents.",
                IsSystem = false,
                CreatedAt = SeededAt
            },
            new Role
            {
                Id = 5,
                Name = "Viewer",
                Description = "View-only access to incidents and reports. Default role for new users.",
                IsSystem = false,
                CreatedAt = SeededAt
            }
        ];
    }
}
