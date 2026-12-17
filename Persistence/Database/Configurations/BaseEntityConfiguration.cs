using Core.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Database.Configurations
{
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(x=>x.Id);

            builder.Property(x => x.UpdatedDate)
                .IsRequired();

            builder.Property(x=>x.UpdatedDate)
                .IsRequired(false);
        }
    }
}
