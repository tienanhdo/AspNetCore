using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.Identity
{
    public class ApplicationUserConfiguration : BaseEntityConfiguration<ApplicationUser>
    {
        public override void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("Application_User");
            builder.HasKey(x => new { x.Id });
            builder.Property(x => x.IsFirstLogin).HasDefaultValue(false);
            builder.Property(x => x.IsSuperAdmin).HasDefaultValue(false);
            builder.Property(x => x.IsAdmin).HasDefaultValue(false);
            builder.Property(x => x.TeamId).IsRequired(false);
            builder.Property(x => x.PositionId).IsRequired(false);

            builder.HasOne(x => x.Team).WithMany(c => c.ApplicationUsers).HasForeignKey(c => c.TeamId).OnDelete(DeleteBehavior.SetNull);
            builder.HasOne(x => x.Position).WithMany(c => c.ApplicationUsers).HasForeignKey(c => c.PositionId).OnDelete(DeleteBehavior.SetNull);
            base.Configure(builder);
        }
    }
}
