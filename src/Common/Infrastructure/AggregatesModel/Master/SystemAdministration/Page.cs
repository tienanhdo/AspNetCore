using Core.Models.Base;

namespace Infrastructure.AggregatesModel.Master.SystemAdministration
{
    public class Page : BaseEntitys
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public Guid ModuleId { get; set; }
        public virtual Module Module { get; set; }
        public virtual ICollection<Permission> Permissions { get; set; }
        public virtual ICollection<Menu> Menus { get; set; }
    }

}
