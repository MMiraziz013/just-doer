using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataLayer.Persistence.Configurations;

public class RefreshTokenConfigurations : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Token)
            .IsRequired()
            .HasColumnName("token");

        builder.Property(t => t.ExpiresAt)
            .IsRequired()
            .HasColumnName("expires_at");

        builder.Property(t => t.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(t => t.UserId)
            .IsRequired()
            .HasColumnName("user_id");

        builder.Property(g => g.IsRevoked)
            .HasColumnName("is_revoked");

        builder.Property(g => g.UpdatedAt)
            .HasColumnName("updated_at");

    }
}