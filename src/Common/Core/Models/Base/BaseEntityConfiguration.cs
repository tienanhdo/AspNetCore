using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection;

namespace Core.Models.Base
{
    public abstract class BaseEntityConfiguration<TBase> : IEntityTypeConfiguration<TBase> where TBase : class , IAuditableEntity
    {
        public virtual void Configure(EntityTypeBuilder<TBase> builder)
        {
            //base Configuration
            // Kiểm tra nếu có property tên "Id"
            var hasIdProperty = typeof(TBase).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                             .Any(p => p.Name == "Id");

            if (hasIdProperty)
            {
                builder.HasKey("Id");
            }
            builder.Property(e => e.IsDeleted).HasColumnName("IS_DELETE").IsRequired().HasDefaultValue(false);
            builder.Property(e => e.CreatedBy).HasColumnName("CREATE_BY").HasMaxLength(16);
            builder.Property(e => e.CreatedDate).HasColumnName("CREATE_DATE").IsRequired(false);
            builder.Property(e => e.UpdatedBy).HasColumnName("UPDATE_BY").HasMaxLength(16);
            builder.Property(e => e.UpdatedDate).HasColumnName("UPDATE_DATE").IsRequired(false);
            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
