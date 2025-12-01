using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.SystemAdministration
{
    public class PositionConfiguration : BaseEntityConfiguration<Position>
    {
        public override void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.ToTable("SystemAdministration_Position");
            
            base.Configure(builder);
        }
    }
}
