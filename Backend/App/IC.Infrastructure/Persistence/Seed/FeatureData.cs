using System;
using IC.Domain.Entities;
using PermissionKeys = IC.Domain.Constants.Permission;

namespace IC.Infrastructure.Persistence.Seed
{
    public static class FeatureData
    {
        public const int UserFeatureId = 1;

        private static readonly DateTime SeededAt = new(2026, 12, 28, 0, 0, 0, DateTimeKind.Utc);

        public static readonly Feature[] Features =
        [
            new Feature
            {
                Id = UserFeatureId,
                Name = PermissionKeys.User.Feature,
                Description = "Administration of user accounts and their role assignments.",
                IsEnabled = true,
                CreatedAt = SeededAt,
                UpdatedAt = SeededAt
            }
        ];
    }
}
