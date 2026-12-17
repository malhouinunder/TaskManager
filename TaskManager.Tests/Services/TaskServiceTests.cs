
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Tests.Services;

public class TaskServiceTests
{
    [Fact]
    public async Task AddTaskAsync_ShouldAddTask()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var category = new Category
        {
            Name = "Учёба",
            Color = "#0000FF"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var task = new TaskItem
        {
            Title = "Подготовить лабораторную",
            CategoryId = category.Id,
            StatusId = 1
        };

        await service.AddTaskAsync(task);

        var savedTask = await context.TaskItems
            .FirstOrDefaultAsync(t => t.Title == "Подготовить лабораторную");

        Assert.NotNull(savedTask);
        Assert.Equal("Подготовить лабораторную", savedTask.Title);
        Assert.Equal(category.Id, savedTask.CategoryId);
        Assert.Equal(1, savedTask.StatusId);

        await connection.CloseAsync();
    }


    [Fact]
    public async Task GetTasksAsync_ShouldReturnTasks()
    {

        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var category = new Category
        {
            Name = "Учёба",
            Color = "#0000FF"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        context.TaskItems.AddRange(
            new TaskItem
            {
                Title = "Сделать лабораторную",
                CategoryId = category.Id,
                StatusId = 1
            },
            new TaskItem
            {
                Title = "Подготовиться к экзамену",
                CategoryId = category.Id,
                StatusId = 1
            }
        );

        await context.SaveChangesAsync();

        var tasks = await service.GetTasksAsync();

        Assert.NotNull(tasks);
        Assert.Equal(2, tasks.Count);
        Assert.Contains(tasks, t => t.Title == "Сделать лабораторную");
        Assert.Contains(tasks, t => t.Title == "Подготовиться к экзамену");

        await connection.CloseAsync();
    }


    [Fact]
    public async Task UpdateTaskAsync_ShouldUpdateTask()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var category = new Category
        {
            Name = "Учёба",
            Color = "#0000FF"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var task = new TaskItem
        {
            Title = "Старая задача",
            CategoryId = category.Id,
            StatusId = 1
        };

        context.TaskItems.Add(task);
        await context.SaveChangesAsync();

        task.Title = "Обновлённая задача";
        task.StatusId = 2;

        await service.UpdateTaskAsync(task);

        var updatedTask = await context.TaskItems
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == task.Id);

        Assert.NotNull(updatedTask);
        Assert.Equal("Обновлённая задача", updatedTask.Title);
        Assert.Equal(2, updatedTask.StatusId);

        await connection.CloseAsync();
    }


    [Fact]
    public async Task DeleteTaskAsync_ShouldDeleteTask()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var category = new Category
        {
            Name = "Учёба",
            Color = "#0000FF"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var task = new TaskItem
        {
            Title = "Задача для удаления",
            CategoryId = category.Id,
            StatusId = 1
        };

        context.TaskItems.Add(task);
        await context.SaveChangesAsync();

        int taskId = task.Id;

        await service.DeleteTaskAsync(taskId);

        var deletedTask = await context.TaskItems
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == taskId);

        Assert.Null(deletedTask);

        await connection.CloseAsync();
    }


    [Fact]
    public async Task DeleteTaskAsync_ShouldNotThrow_WhenTaskDoesNotExist()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var exception = await Record.ExceptionAsync(
            () => service.DeleteTaskAsync(999)
        );

        Assert.Null(exception);

        await connection.CloseAsync();
    }


    [Fact]
    public async Task UpdateTaskAsync_ShouldThrow_WhenTaskDoesNotExist()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var category = new Category
        {
            Name = "Учёба",
            Color = "#0000FF"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var task = new TaskItem
        {
            Id = 999,
            Title = "Несуществующая задача",
            CategoryId = category.Id,
            StatusId = 1
        };

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => service.UpdateTaskAsync(task)
        );

        await connection.CloseAsync();
    }

    [Fact]
    public async Task AddSubtaskAsync_ShouldAddSubtask()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var category = new Category
        {
            Name = "Учёба",
            Color = "#0000FF"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var task = new TaskItem
        {
            Title = "Подготовить лабораторную",
            CategoryId = category.Id,
            StatusId = 1
        };

        context.TaskItems.Add(task);
        await context.SaveChangesAsync();

        var subtask = new Subtask
        {
            Title = "Написать код",
            TaskItemId = task.Id,
            StatusId = 1
        };

        await service.AddSubtaskAsync(subtask);

        var savedSubtask = await context.Subtasks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == subtask.Id);

        Assert.NotNull(savedSubtask);
        Assert.Equal("Написать код", savedSubtask.Title);
        Assert.Equal(task.Id, savedSubtask.TaskItemId);
        Assert.Equal(1, savedSubtask.StatusId);

        await connection.CloseAsync();
    }

    [Fact]
    public async Task UpdateSubtaskAsync_ShouldUpdateSubtask()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var category = new Category
        {
            Name = "Учёба",
            Color = "#0000FF"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var task = new TaskItem
        {
            Title = "Подготовить лабораторную",
            CategoryId = category.Id,
            StatusId = 1
        };

        context.TaskItems.Add(task);
        await context.SaveChangesAsync();

        var subtask = new Subtask
        {
            Title = "Старое название",
            TaskItemId = task.Id,
            StatusId = 1
        };

        context.Subtasks.Add(subtask);
        await context.SaveChangesAsync();

        subtask.Title = "Новое название";
        subtask.StatusId = 2;

        await service.UpdateSubtaskAsync(subtask);

        var updatedSubtask = await context.Subtasks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == subtask.Id);

        Assert.NotNull(updatedSubtask);
        Assert.Equal("Новое название", updatedSubtask.Title);
        Assert.Equal(2, updatedSubtask.StatusId);

        await connection.CloseAsync();
    }

    [Fact]
    public async Task DeleteSubtaskAsync_ShouldDeleteSubtask()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new TaskService(context);

        var category = new Category
        {
            Name = "Учёба",
            Color = "#0000FF"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var task = new TaskItem
        {
            Title = "Подготовить лабораторную",
            CategoryId = category.Id,
            StatusId = 1
        };

        context.TaskItems.Add(task);
        await context.SaveChangesAsync();

        var subtask = new Subtask
        {
            Title = "Удалить эту подзадачу",
            TaskItemId = task.Id,
            StatusId = 1
        };

        context.Subtasks.Add(subtask);
        await context.SaveChangesAsync();

        int subtaskId = subtask.Id;

        await service.DeleteSubtaskAsync(subtaskId);

        var deletedSubtask = await context.Subtasks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == subtaskId);

        Assert.Null(deletedSubtask);

        await connection.CloseAsync();
    }

}
