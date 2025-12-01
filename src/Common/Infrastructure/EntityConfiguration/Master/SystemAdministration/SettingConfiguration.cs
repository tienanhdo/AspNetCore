using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.SystemAdministration
{
    public class SettingConfiguration : BaseEntityConfiguration<Setting>
    {
        public override void Configure(EntityTypeBuilder<Setting> builder)
        {
            builder.ToTable("SystemAdministration_Setting");
            
            base.Configure(builder);
        }
    }
}
