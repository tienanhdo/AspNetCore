using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfiguration.SystemAdministration
{
    public class MenuConfiguration : BaseEntityConfiguration<Menu>
    {
        public override void Configure(EntityTypeBuilder<Menu> builder)
        {
            builder.ToTable("SystemAdministration_Menu");
            
            builder.Property(x => x.ParentId).IsRequired(false);
            builder.HasOne(m => m.Page)
                .WithMany()
                .HasForeignKey(m => m.PageId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete cho Page

            builder.HasOne(m => m.ParentMenu)
                .WithMany(m => m.ChildMenus)
                .HasForeignKey(m => m.ParentId)
                .OnDelete(DeleteBehavior.NoAction); // Không dùng Cascade delete cho ParentMenu

            //Cascade Delete:

            //Kích hoạt khi một bản ghi bị xóa và tất cả các bản ghi liên quan cũng bị xóa.
            //Trong trường hợp của bạn, mối quan hệ vòng lặp ParentId tạo ra nhiều đường dẫn có thể dẫn đến xóa cùng một bản ghi nhiều lần, gây lỗi.

            //NoAction:

            //Dùng để ngăn việc tự động xóa các bản ghi liên quan trong quan hệ cha-con.
            //Bạn cần xử lý việc xóa theo cách thủ công trong mã nếu cần.

            builder.Property(m => m.SortOrder).HasDefaultValue(0);
            base.Configure(builder);
        }
    }
}
