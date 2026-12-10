using Microsoft.EntityFrameworkCore;
using TaskFlow.Models;

namespace TaskFlow.Data;

/// Represents the database context for the TaskFlow application
/// Manages the database entities and their relationships
public class TaskFlowContext : DbContext
{
    /// Configuration options used to connect to the database.
    public TaskFlowContext(DbContextOptions<TaskFlowContext> options)
    : base(options)
    {
    }
    /// Gets or sets the collection of users stored in the database.
    public DbSet<User> Users { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ensures that each user has a unique username.

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}
