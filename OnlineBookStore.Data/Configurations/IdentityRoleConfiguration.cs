using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Constants;

namespace OnlineBookStore.Data.Configurations;

public class IdentityRoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Id = "a1b2c3d4-0001-4000-8000-000000000001",
                Name = AppRoles.Admin,
                NormalizedName = AppRoles.Admin.ToUpperInvariant(),
                ConcurrencyStamp = "a1b2c3d4-0001-4000-8000-000000000001"
            },
            new IdentityRole
            {
                Id = "a1b2c3d4-0002-4000-8000-000000000002",
                Name = AppRoles.Customer,
                NormalizedName = AppRoles.Customer.ToUpperInvariant(),
                ConcurrencyStamp = "a1b2c3d4-0002-4000-8000-000000000002"
            }
        );
    }
}
