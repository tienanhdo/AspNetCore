using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;

namespace Infrastructure.AggregatesModel.Master.SystemAdministration
{
    public class Team : BaseEntitys
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public Guid OfficeId { get; set; }
        public virtual Office Office { get; set; }
        public virtual ICollection<ApplicationUser> ApplicationUsers { get; set; }
    }
}
