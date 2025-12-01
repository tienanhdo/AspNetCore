using Core.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.AggregatesModel.Master.Identity
{
    /// <summary>
    ///  Bảng này chứa thông tin về các mã thông báo được sử dụng để xác thực người dùng, bao gồm khóa ngoại đến bảng AspNetUsers, loại mã thông báo và giá trị mã thông báo.
    /// </summary>
    public class ApplicationUserToken : IdentityUserToken<Guid>, IAuditableEntity
    {
        public virtual ApplicationUser ApplicationUser { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
