using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.Identity
{
    public class ApplicationRoleClaimConfiguration : BaseEntityConfiguration<ApplicationRoleClaim>
    {
        public override void Configure(EntityTypeBuilder<ApplicationRoleClaim> builder)
        {
            builder.ToTable("Application_RoleClaim");
            builder.HasOne(ur => ur.Role).WithMany(r => r.RoleClaims).HasForeignKey(ur => ur.RoleId).OnDelete(DeleteBehavior.Restrict);
            base.Configure(builder);
        }
    }
}

