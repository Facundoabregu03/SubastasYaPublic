using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Persistence.Configurations
{
    public class BidConfiguration: IEntityTypeConfiguration<Bid>
    {
        public void Configure(EntityTypeBuilder<Bid> builder)
        {
            builder.ToTable("Bid");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.Amount).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(s => s.BidDate).IsRequired().HasColumnType("datetime");

            builder.HasOne(p=>p.Auction).WithMany(s=>s.Bids).HasForeignKey(p=>p.AuctionId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.Buyer).WithMany(s => s.Bids).HasForeignKey(p => p.BuyerId).OnDelete(DeleteBehavior.Restrict);

        }

    }
}
