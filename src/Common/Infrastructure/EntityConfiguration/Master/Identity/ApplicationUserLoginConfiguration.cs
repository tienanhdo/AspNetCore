using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.Identity
{
    public class ApplicationUserLoginConfiguration : BaseEntityConfiguration<ApplicationUserLogin>
    {
        public override void Configure(EntityTypeBuilder<ApplicationUserLogin> builder)
        {
            builder.ToTable("Application_UserLogin");
            // Định nghĩa composite key
            builder.HasKey(x => new { x.LoginProvider, x.ProviderKey });
            base.Configure(builder);
        }
    }
}
