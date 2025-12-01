using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.Identity
{
    public class ApplicationUserClaimConfiguration : BaseEntityConfiguration<ApplicationUserClaim>
    {
        public override void Configure(EntityTypeBuilder<ApplicationUserClaim> builder)
        {
            builder.ToTable("Application_UserClaim");
            base.Configure(builder);
        }
    }
}
