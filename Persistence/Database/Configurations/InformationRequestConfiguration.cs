using System.Security.Cryptography;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Database.Configurations
{
    public class InformationRequestConfiguration : BaseEntityConfiguration<InformationRequest>
    {
        public override void Configure(EntityTypeBuilder<InformationRequest> builder)
        {
            base.Configure(builder);

            builder.ToTable("InformationRequests");

            builder.Property(x=>x.Subject).IsRequired().HasMaxLength(250);
            builder.Property(x=>x.Description).HasMaxLength(4000);
            builder.Property(x=>x.RequestDate).IsRequired();
            builder.Property(x=>x.ResponseDate).IsRequired(false);
            builder.Property(x=>x.IsCompleted).IsRequired().HasDefaultValue(false);
            builder.HasOne(x=>x.Department)
                .WithMany(x=>x.InformationRequests)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.DepartmentId);
            builder.HasIndex(x => x.RequestDate);
        }
    }
}
