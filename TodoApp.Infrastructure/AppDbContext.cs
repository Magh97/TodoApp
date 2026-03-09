using Microsoft.EntityFrameworkCore;

namespace TodoApp.Infrastructure;

public class AppDbContext: DbContext
{
    public DbSet<TodoApp.Domain.Entities.User> Users { get; set; } = null!;
    public DbSet<TodoApp.Domain.Entities.TodoItem> TodoItems { get; set; } = null!;

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TodoApp.Domain.Entities.User>()
            .HasMany(u => u.TodoItems)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId);

        modelBuilder.Entity<TodoApp.Domain.Entities.User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        
        modelBuilder.Entity<TodoApp.Domain.Entities.User>()
            .Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<TodoApp.Domain.Entities.User>()
            .Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);
        
        modelBuilder.Entity<TodoApp.Domain.Entities.User>()
            .Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
        
        modelBuilder.Entity<TodoApp.Domain.Entities.TodoItem>()
            .Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<TodoApp.Domain.Entities.TodoItem>()
            .Property(t => t.Description)
            .HasMaxLength(1000);

        modelBuilder.Entity<TodoApp.Domain.Entities.TodoItem>()
            .Property(t => t.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        modelBuilder.Entity<TodoApp.Domain.Entities.TodoItem>()
            .HasOne(t => t.User)
            .WithMany(u => u.TodoItems)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);


        
    }
}
