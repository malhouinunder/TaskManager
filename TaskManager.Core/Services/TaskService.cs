
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> GetTasksAsync()
    {
        return await _context.TaskItems
            .AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.Status)
            .Include(t => t.Subtasks)
            .ToListAsync();
    }

    public async Task<TaskItem> AddTaskAsync(TaskItem task)
    {
        _context.TaskItems.Add(task);

        await _context.SaveChangesAsync();

        return task;
    }

    public async Task UpdateTaskAsync(TaskItem task)
    {
        var existingTask = await _context.TaskItems.FindAsync(task.Id);

        if (existingTask == null)
            throw new DbUpdateConcurrencyException(
                "Задача не найдена.");

        existingTask.Title = task.Title;
        existingTask.CategoryId = task.CategoryId;
        existingTask.StatusId = task.StatusId;
        existingTask.DueDate = task.DueDate;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteTaskAsync(int id)
    {
        var task = await _context.TaskItems.FindAsync(id);

        if (task != null)
        {
            _context.TaskItems.Remove(task);

            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task AddCategoryAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task<Subtask> AddSubtaskAsync(Subtask subtask)
    {
        _context.Subtasks.Add(subtask);
        await _context.SaveChangesAsync();

        return subtask;
    }

    public async Task UpdateSubtaskAsync(Subtask subtask)
    {
        var existingSubtask = await _context.Subtasks
            .FindAsync(subtask.Id);

        if (existingSubtask == null)
            throw new DbUpdateConcurrencyException(
                "Подзадача не найдена.");

        existingSubtask.Title = subtask.Title;
        existingSubtask.StatusId = subtask.StatusId;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteSubtaskAsync(int id)
    {
        var subtask = await _context.Subtasks.FindAsync(id);

        if (subtask != null)
        {
            _context.Subtasks.Remove(subtask);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
            return false;

        bool hasTasks = await _context.TaskItems
            .AnyAsync(t => t.CategoryId == id);

        if (hasTasks)
            return false;

        _context.Categories.Remove(category);

        await _context.SaveChangesAsync();

        return true;
    }
}
