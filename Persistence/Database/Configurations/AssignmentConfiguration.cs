using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Database.Configurations
{
    public class AssignmentConfiguration : BaseEntityConfiguration<Assignment>
    {
        public override void Configure(EntityTypeBuilder<Assignment> builder)
        {
            base.Configure(builder);

            builder.ToTable("Assignments");
            builder.Property(x=>x.Title).IsRequired().HasMaxLength(250);
            builder.Property(x=>x.Description).HasMaxLength(4000);
            
            builder.Property(x=>x.WorkStatus).IsRequired().HasConversion<int>();
            
            builder.HasOne(x=>x.Inspector)
                .WithMany(x=>x.Assignments)
                .HasForeignKey(x => x.InspectorId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(x=>x.Department)
                .WithMany(x=>x.Assignments)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x=>x.AssignmentTracks)
                .WithOne(x=>x.Assignment)
                .HasForeignKey(x => x.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x=>x.Attachments)
                .WithOne(x=>x.Assignment)
                .HasForeignKey(x => x.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
