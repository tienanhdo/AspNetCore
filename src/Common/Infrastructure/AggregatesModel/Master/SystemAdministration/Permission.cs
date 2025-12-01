using Core.Models.Base;

namespace Infrastructure.AggregatesModel.Master.SystemAdministration
{
    public class Permission : BaseEntitys
    {
        public Guid PageId { get; set; }
        public string Name { get; set; }
        public string? Action { get; set; }
        public virtual Page? Page { get; set; }
    }
}
