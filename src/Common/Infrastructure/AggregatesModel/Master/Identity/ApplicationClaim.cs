using Core.Models.Base;

namespace Infrastructure.AggregatesModel.Master.Identity
{
    public class ApplicationClaim : BaseEntitys
    {
        public string Name { get; set; }
        public string ClaimValue { get; set; }
        public string ClaimType { get; set; }
        public string? Description { get; set; }
    }
}
