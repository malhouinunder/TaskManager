namespace TaskManager.Models;

public class Status
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<TaskItem> Tasks { get; set; }
        = new List<TaskItem>();

    public ICollection<Subtask> Subtasks { get; set; }
        = new List<Subtask>();
}