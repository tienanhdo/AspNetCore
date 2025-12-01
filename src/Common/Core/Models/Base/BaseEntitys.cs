using Microsoft.EntityFrameworkCore;

namespace Core.Models.Base
{
    public class BaseEntitys : AuditableEntity
    {
        [Comment("Id bảng, khóa chính")]
        public Guid Id { get; set; }
    }
}