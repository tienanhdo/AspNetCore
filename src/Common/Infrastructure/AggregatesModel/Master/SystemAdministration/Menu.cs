using Core.Models.Base;

namespace Infrastructure.AggregatesModel.Master.SystemAdministration
{
    public class Menu : BaseEntitys
    {
        public string Name { get; set; }
        public Guid PageId { get; set; } // Tham chiếu đến Page
        public Guid? ParentId { get; set; } // Tham chiếu đến Menu cha
        public int SortOrder { get; set; }
        public virtual Page Page { get; set; } // Liên kết với Page
        public virtual Menu? ParentMenu { get; set; } // Liên kết với Menu cha
        public virtual ICollection<Menu> ChildMenus { get; set; }
    }
}
