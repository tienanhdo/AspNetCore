using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.Identity
{
    public class ApplicationClaimConfiguration : BaseEntityConfiguration<ApplicationClaim>
    {
        public override void Configure(EntityTypeBuilder<ApplicationClaim> builder)
        {
            builder.ToTable("Application_Claim");
            base.Configure(builder);
        }
    }
}
