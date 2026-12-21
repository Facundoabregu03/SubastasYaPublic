using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class TransactionLedgerConfiguration: IEntityTypeConfiguration<TransactionLedger>
    {
        public void Configure(EntityTypeBuilder<TransactionLedger> builder)
        {
            builder.ToTable("TransactionLedger");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedOnAdd();
            builder.Property(t=> t.Type).HasMaxLength(50);
            builder.Property(t=>t.Amount).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(t => t.TransactionDate).IsRequired().HasColumnType("datetime");

            builder.HasOne(t => t.Wallet).WithMany(c => c.TransactionLedgers).HasForeignKey(p => p.WalletId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.Auction).WithMany(c => c.TransactionLedgers).HasForeignKey(p => p.AuctionId).OnDelete(DeleteBehavior.Restrict);


        }

    }
}
