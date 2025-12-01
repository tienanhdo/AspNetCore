using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.SystemAdministration
{
    public class PageConfiguration : BaseEntityConfiguration<Page>
    {
        public override void Configure(EntityTypeBuilder<Page> builder)
        {
            builder.ToTable("SystemAdministration_Page");
            
            builder.HasOne(x => x.Module).WithMany(c => c.Pages).HasForeignKey(c => c.ModuleId).OnDelete(DeleteBehavior.Restrict);
            base.Configure(builder);
        }
    }
}
