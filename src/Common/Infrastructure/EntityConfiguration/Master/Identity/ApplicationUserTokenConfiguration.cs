using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.Identity
{
    public class ApplicationUserTokenConfiguration : BaseEntityConfiguration<ApplicationUserToken>
    {
        public override void Configure(EntityTypeBuilder<ApplicationUserToken> builder)
        {
            builder.ToTable("Application_UserToken");
            builder.HasKey(x => new { x.UserId , x.LoginProvider ,x.Name });
            builder.HasOne(x => x.ApplicationUser).WithMany(x => x.UserTokens).HasForeignKey(x => x.UserId).IsRequired();
            base.Configure(builder);
        }
    }
}
