using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Database.Configurations
{
    public class AssignmentTrackConfiguration : BaseEntityConfiguration<AssignmentTrack>
    {
        public override void Configure(EntityTypeBuilder<AssignmentTrack> builder)
        {
            base.Configure(builder);

            builder.ToTable("AssignmentTracks");
            
            builder.Property(x=>x.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.HasOne(x=>x.Assignment)
                .WithMany(x=>x.AssignmentTracks)
                .HasForeignKey(x=>x.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
