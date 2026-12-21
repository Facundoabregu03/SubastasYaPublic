using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class TokenConfiguration : IEntityTypeConfiguration<Token>
    {
        public void Configure(EntityTypeBuilder<Token> builder)
        {
            builder.ToTable("Token");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.TokenHash).HasMaxLength(64).IsRequired();
            builder.Property(s => s.Type).HasMaxLength(30).IsRequired();
            builder.Property(s => s.DateIssue).IsRequired().HasColumnType("datetime");
            builder.Property(s => s.DateExpiration).IsRequired().HasColumnType("datetime");
            builder.Property(s => s.DateUse).HasColumnType("datetime");
            builder.Property(s => s.DateRevoked).HasColumnType("datetime");

            builder.HasIndex(t => t.TokenHash).IsUnique();

            builder.HasOne(s => s.User).WithMany(v => v.Tokens).HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
