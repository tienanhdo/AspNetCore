using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.SystemAdministration
{
    public class PermissionConfiguration : BaseEntityConfiguration<Permission>
    {
        public override void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("SystemAdministration_Permission");
            
            // Cho phép NULL;
            //builder.Property(x => x.ParentId).IsRequired(false);
            builder.HasOne(x => x.Page).WithMany(c => c.Permissions).HasForeignKey(c => c.PageId).OnDelete(DeleteBehavior.Restrict);
            //// Cấu hình mối quan hệ cha - con
            //builder.HasMany(p => p.Children).WithOne(c => c.Parent).HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Restrict); // Hoặc .OnDelete(DeleteBehavior.NoAction)
            base.Configure(builder);
        }
    }
}