using Core.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.AggregatesModel.Master.Identity
{

    public class ApplicationRoleClaim : IdentityRoleClaim<Guid> , IAuditableEntity
    {
        public ApplicationRole? Role { get; set; }
        public bool IsDeleted { get ; set ; }
        public DateTime? CreatedDate { get ; set ; }
        public Guid? CreatedBy { get ; set ; }
        public DateTime? UpdatedDate { get ; set ; }
        public Guid? UpdatedBy { get ; set ; }
    }
}
