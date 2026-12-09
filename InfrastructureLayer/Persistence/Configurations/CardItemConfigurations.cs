using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataLayer.Persistence.Configurations;

public class CardItemConfigurations : IEntityTypeConfiguration<CardItem>
{
    public void Configure(EntityTypeBuilder<CardItem> builder)
    {
        builder.ToTable("card_items");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("title");

        builder.Property(c => c.Description)
            .HasMaxLength(300)
            .HasColumnName("description");

        builder.Property(c => c.IsCompleted)
            .HasColumnName("is_completed");

        builder.Property(c => c.Deadline)
            .HasColumnName("deadline");

        builder.Property(c => c.Position)
            .HasColumnName("position");

        builder.HasOne(c => c.Creator)
            .WithMany(u => u.CreatedCards)
            .HasForeignKey(c=> c.CreatorId);

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at");

        builder.HasMany(c => c.TaskItems)
            .WithOne(t => t.CardItem);

    }
}