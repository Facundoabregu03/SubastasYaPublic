using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Persistence.Configurations
{
    public class AuditLogConfiguration: IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLog");
            builder.HasKey(au => au.Id);
            builder.Property(au => au.Id).ValueGeneratedOnAdd();
            builder.Property(au => au.Entity).HasMaxLength(50).IsRequired();
            builder.Property(au => au.EntityId).IsRequired();
            builder.Property(au => au.Action).HasMaxLength(50).IsRequired();
            builder.Property(au => au.Detail).HasMaxLength(500);
            builder.Property(au => au.AuditDate).IsRequired().HasColumnType("datetime");

            builder.HasOne<User>().WithMany(u => u.Audits).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
        }

    }
}
