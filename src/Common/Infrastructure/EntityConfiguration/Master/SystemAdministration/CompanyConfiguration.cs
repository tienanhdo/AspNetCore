using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.SystemAdministration
{
    public class CompanyConfiguration : BaseEntityConfiguration<Company>
    {
        public override void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("SystemAdministration_Company");
            
            base.Configure(builder);
        }
    }
}
