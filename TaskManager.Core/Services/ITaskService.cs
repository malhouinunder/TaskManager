using TaskManager.Models;

namespace TaskManager.Services;

public interface ITaskService
{
    Task<List<TaskItem>> GetTasksAsync();

    Task<TaskItem> AddTaskAsync(TaskItem task);

    Task UpdateTaskAsync(TaskItem task);

    Task DeleteTaskAsync(int id);

    Task<List<Category>> GetCategoriesAsync();

    Task<Subtask> AddSubtaskAsync(Subtask subtask);
    Task UpdateSubtaskAsync(Subtask subtask);
    Task DeleteSubtaskAsync(int id);
}
