using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.SystemAdministration
{
    public class TeamConfiguration : BaseEntityConfiguration<Team>
    {
        public override void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.ToTable("SystemAdministration_Team");
            
            builder.HasOne(x => x.Office).WithMany(c => c.Teams).HasForeignKey(c => c.OfficeId).OnDelete(DeleteBehavior.Restrict);
            base.Configure(builder);
        }
    }
}
