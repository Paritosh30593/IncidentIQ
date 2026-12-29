using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IC.Application.RepositoryContracts.Command;
using IC.Domain.Entities;
using IC.Infrastructure.Persistence.DBContext;
using Microsoft.EntityFrameworkCore;
using UserEntity = IC.Domain.Entities.User;

namespace IC.Infrastructure.Repositories.Command
{
    public class UserCommands : IUserCommands
    {
        private readonly AppDbContext _context;

        public UserCommands(AppDbContext context)
        {
            _context = context
                ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<UserEntity> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Include(x => x.UserRoles)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(UserEntity user, CancellationToken cancellationToken = default)
        {
            await _context.Users.AddAsync(user, cancellationToken);
        }

        public void ReplaceRoles(UserEntity user, IReadOnlyCollection<int> roleIds, Guid? assignedBy)
        {
            if (user is null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            IReadOnlyCollection<int> targetRoleIds = roleIds ?? [];

            List<UserRole> removed = [.. user.UserRoles.Where(x => !targetRoleIds.Contains(x.RoleId))];

            foreach (UserRole userRole in removed)
            {
                user.UserRoles.Remove(userRole);
            }

            _context.UserRoles.RemoveRange(removed);

            DateTime assignedAt = DateTime.UtcNow;

            foreach (int roleId in targetRoleIds.Where(roleId => user.UserRoles.All(x => x.RoleId != roleId)))
            {
                user.UserRoles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = roleId,
                    AssignedBy = assignedBy,
                    AssignedAt = assignedAt
                });
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
