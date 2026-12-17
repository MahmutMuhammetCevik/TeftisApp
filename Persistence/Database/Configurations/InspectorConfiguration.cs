using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Database.Configurations
{
    public class InspectorConfiguration : BaseEntityConfiguration<Inspector>
    {
        public override void Configure(EntityTypeBuilder<Inspector> builder)
        {
            base.Configure(builder);

            builder.ToTable("Inspectors");

            builder.Property(x=>x.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasMany(x => x.Assignments)
                .WithOne(x => x.Inspector)
                .HasForeignKey(x => x.InspectorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
