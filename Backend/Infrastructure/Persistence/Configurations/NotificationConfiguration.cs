

using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.Title).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Message).IsRequired().HasMaxLength(500);
            builder.Property(s => s.Type).IsRequired().HasMaxLength(50);
            builder.Property(s => s.CreatedAt).IsRequired().HasColumnType("datetime");
            builder.Property(s => s.IsRead).IsRequired().HasDefaultValue(false);

            builder.HasOne(s => s.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(s => s.Auction)
                .WithMany(u => u.Notifications)
                .HasForeignKey(s => s.AuctionId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
