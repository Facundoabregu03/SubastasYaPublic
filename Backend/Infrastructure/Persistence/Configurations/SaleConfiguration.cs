using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Persistence.Configurations
{
    public class SaleConfiguration: IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.ToTable("Sale");
            builder.HasKey(v => v.Id);
            builder.Property(v => v.Id).ValueGeneratedOnAdd();
            builder.Property(v => v.Amount).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(v => v.SaleDate).IsRequired().HasColumnType("datetime");

            builder.HasOne(v=> v.Auction).WithOne(s=>s.Sale).HasForeignKey<Sale>(v=>v.AuctionId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(v => v.Seller).WithMany(u=> u.Sales).HasForeignKey(v => v.SellerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(v => v.Buyer).WithMany(u => u.Buys).HasForeignKey(v => v.BuyerId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
