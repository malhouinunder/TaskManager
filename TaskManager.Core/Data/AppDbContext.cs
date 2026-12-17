
using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data;

public class AppDbContext : DbContext
{
    public DbSet<TaskItem> TaskItems { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Status> Statuses { get; set; }

    public DbSet<Subtask> Subtasks { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Status>().HasData(
            new Status { Id = 1, Name = "Не выполнена" },
            new Status { Id = 2, Name = "Выполнена" }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = 1,
                Name = "Учёба",
                Color = "#2196F3"
            },
            new Category
            {
                Id = 2,
                Name = "Личное",
                Color = "#4CAF50"
            },
            new Category
            {
                Id = 3,
                Name = "Покупки",
                Color = "#FF9800"
            }
        );
    }
}
