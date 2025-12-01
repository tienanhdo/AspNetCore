using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.SystemAdministration
{
    public class OfficeConfiguration : BaseEntityConfiguration<Office>
    {
        public override void Configure(EntityTypeBuilder<Office> builder)
        {
            builder.ToTable("SystemAdministration_Office");
            builder.HasOne(x => x.Company).WithMany(c => c.Offices).HasForeignKey(c => c.CompanyId).OnDelete(DeleteBehavior.Restrict);
            base.Configure(builder);
        }
    }
}
