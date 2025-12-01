using Core.Models.Base;

namespace Infrastructure.AggregatesModel.Master.SystemAdministration
{
    public class Company : BaseEntitys
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public virtual ICollection<Office> Offices { get; set; }
    }
}
