using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Persistence.Configurations
{
    public class AuctionConfiguration: IEntityTypeConfiguration<Auction>
    {
        public void Configure(EntityTypeBuilder<Auction> builder)
        {
            builder.ToTable("Auction");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.Title).HasMaxLength(200).IsRequired();
            builder.Property(s => s.Description).HasMaxLength(200).IsRequired();
            builder.Property(s => s.ImageUrl).HasMaxLength(200).IsRequired();
            builder.Property(s => s.BasePrice).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(s => s.MinimumIncrement).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(s => s.CurrentPrice).HasColumnType("decimal(18,2)");
            builder.Property(s => s.CurrentLeaderId);
            builder.Property(s => s.StartDate).IsRequired().HasColumnType("datetime");
            builder.Property(s => s.FinishDate).IsRequired().HasColumnType("datetime");
            builder.Property(s => s.Status).HasMaxLength(200).IsRequired();
            builder.Property(s => s.Version).IsRowVersion().IsConcurrencyToken();

            builder.HasIndex(s => new { s.Status, s.FinishDate});

            builder.HasOne(s => s.Seller).WithMany(v => v.Auctions).HasForeignKey(s => s.SellerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(s => s.Category).WithMany(c => c.Auctions).HasForeignKey(s => s.CategoryId).OnDelete(DeleteBehavior.Restrict);

        }

    }
}
