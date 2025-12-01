using Microsoft.EntityFrameworkCore;

namespace Core.Models.Base
{
    public interface IAuditableEntity
    {
        [Comment("Xóa mềm")]
        public bool IsDeleted { get; set; }

        [Comment("Ngày tạo")]
        public DateTime? CreatedDate { get; set; } 

        [Comment("Mã người tạo")]
        public Guid? CreatedBy { get; set; }

        [Comment("Ngày cập nhật")]
        public DateTime? UpdatedDate { get; set; }

        [Comment("Mã người cập nhật")]
        public Guid? UpdatedBy { get; set; }
    }
    public class AuditableEntity : IAuditableEntity
    {
        [Comment("Xóa mềm")]
        public bool IsDeleted { get; set; } = false;

        [Comment("Ngày tạo")]
        public DateTime? CreatedDate { get; set; }

        [Comment("Mã người tạo")]
        public Guid? CreatedBy { get; set; }

        [Comment("Ngày cập nhật")]
        public DateTime? UpdatedDate { get; set; }

        [Comment("Mã người cập nhật")]
        public Guid? UpdatedBy { get; set; }
    }
}
