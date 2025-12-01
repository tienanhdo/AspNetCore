using Core.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.AggregatesModel.Master.Identity
{
    /// <summary>
    /// Bảng này chứa thông tin về các vai trò có sẵn trong hệ thống, bao gồm tên và mô tả của vai trò.
    /// </summary>
    public class ApplicationRole : IdentityRole<Guid>, IAuditableEntity
    {
        public string? Description { get; set; }
        public string? TypeColor { get; set; }
        public ICollection<ApplicationUserRole> UserRoles { get; set; }
        public ICollection<ApplicationRoleClaim> RoleClaims { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
