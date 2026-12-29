using IC.Domain.Entities;
using IC.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IC.Infrastructure.Persistence.EntityConfigurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable(nameof(Role), "rbac");

            builder.HasKey(x => x.Id)
                .HasName("PK_Role_Id");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Rank)
                .IsRequired();

            builder.HasIndex(x => x.Name)
                .IsUnique()
                .HasDatabaseName("UK_Role_Name");

            // Non-unique: future custom roles may share a privilege tier.
            builder.HasIndex(x => x.Rank)
                .HasDatabaseName("IDX_Role_Rank");

            builder.HasData(RoleData.Roles);
        }
    }
}
