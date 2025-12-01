using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;

namespace Infrastructure.AggregatesModel.Master.SystemAdministration
{
    public class Position : BaseEntitys
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public int? Type { get; set; }
        public virtual ICollection<ApplicationUser> ApplicationUsers { get; set; }

    }
}
