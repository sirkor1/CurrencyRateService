using CurrencyRates.Shared.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyRates.Shared.Domain.Configurations;

public class UserFavoriteConfiguration : IEntityTypeConfiguration<UserFavorite>
{
    public void Configure(EntityTypeBuilder<UserFavorite> builder)
    {
        builder.ToTable("user_favorites");

        builder.HasKey(uf => uf.Id);

        builder.Property(uf => uf.Id)
            .HasColumnName("id");

        builder.Property(uf => uf.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(uf => uf.CurrencyId)
            .HasColumnName("currency_id")
            .IsRequired();

        builder.Property(uf => uf.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("NOW()")
            .IsRequired();

        builder.HasIndex(uf => new { uf.UserId, uf.CurrencyId })
            .IsUnique();

        builder.HasIndex(uf => uf.UserId)
            .HasDatabaseName("idx_user_favorites_user_id");

        builder.HasOne(uf => uf.User)
            .WithMany(u => u.Favorites)
            .HasForeignKey(uf => uf.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(uf => uf.Currency)
            .WithMany(c => c.UserFavorites)
            .HasForeignKey(uf => uf.CurrencyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
