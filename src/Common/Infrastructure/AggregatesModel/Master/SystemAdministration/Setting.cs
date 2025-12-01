using Core.Models.Base;

namespace Infrastructure.AggregatesModel.Master.SystemAdministration
{
    public class Setting : BaseEntitys
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}