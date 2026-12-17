namespace TaskManager.Models;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public int StatusId { get; set; }

    public Status Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? DueDate { get; set; }

    public ICollection<Subtask> Subtasks { get; set; }
        = new List<Subtask>();
}