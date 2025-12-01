using Core.Models.Base;

namespace Infrastructure.AggregatesModel.Master.SystemAdministration
{
    public class Module : BaseEntitys
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public virtual ICollection<Page> Pages { get; set; }
    }
}
