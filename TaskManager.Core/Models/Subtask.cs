namespace TaskManager.Models;

public class Subtask
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public int TaskItemId { get; set; }

    public TaskItem TaskItem { get; set; } = null!;

    public int StatusId { get; set; }

    public Status Status { get; set; } = null!;
}