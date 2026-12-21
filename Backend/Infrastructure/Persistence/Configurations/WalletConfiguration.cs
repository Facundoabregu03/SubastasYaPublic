using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class WalletConfiguration: IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            builder.ToTable("Wallet");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Id).ValueGeneratedOnAdd();
            builder.Property(b => b.BalanceHeld).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(b => b.BalanceTotal).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(b => b.Version).IsRowVersion().IsConcurrencyToken();

            builder
                .HasOne(b=> b.User)
                .WithOne(u=>u.Wallet)
                .HasForeignKey<Wallet>(b=>b.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
