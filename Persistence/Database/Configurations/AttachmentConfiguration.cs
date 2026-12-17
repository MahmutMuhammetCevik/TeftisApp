using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Database.Configurations
{
    public class AttachmentConfiguration : BaseEntityConfiguration<Attachment>
    {
        public override void Configure(EntityTypeBuilder<Attachment> builder)
        {
            base.Configure(builder);
            builder.ToTable("Attachments");

            builder.Property(x => x.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.FilePath)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x=>x.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x=>x.FileSize)
                .IsRequired();

            builder.HasOne(x => x.Assignment)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.AssignmentId);
        }
    }
}
