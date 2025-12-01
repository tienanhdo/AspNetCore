using Core.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.AggregatesModel.Master.Identity
{
    /// <summary>
    /// Bảng này chứa thông tin về các quyền của người dùng trong hệ thống, bao gồm khóa ngoại đến bảng AspNetUsers, loại quyền và giá trị quyền.
    /// </summary>
    public class ApplicationUserClaim : IdentityUserClaim<Guid>, IAuditableEntity
    {
        public bool IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
