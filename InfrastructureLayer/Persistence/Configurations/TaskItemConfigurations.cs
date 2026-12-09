using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataLayer.Persistence.Configurations;

public class TaskItemConfigurations :IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("task_items");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("title");

        builder.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(250)
            .HasColumnName("description");

        builder.Property(t => t.CardId)
            .HasColumnName("card_id");

        builder.Property(t => t.IsCompleted)
            .HasColumnName("is_completed");

        builder.Property(t => t.LabelId)
            .HasColumnName("label_id");

        builder.Property(t => t.Priority)
            .HasColumnName("priority");

        builder.Property(t => t.Deadline)
            .HasColumnName("deadline");

        builder.Property(t => t.AssigneeId)
               .HasColumnName("assignee_id");

        builder.Property(g => g.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(g => g.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasOne(t => t.CardItem)
            .WithMany(c=> c.TaskItems)
            .HasForeignKey(t=> t.CardId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Author)
            .WithMany(u => u.CreatedTasks)
            .HasForeignKey(t=> t.AuthorId);

        builder.HasMany(t => t.Assignees)
            .WithMany(a => a.AssignedTasks);

        builder.HasMany(t => t.Labels);
    }
}