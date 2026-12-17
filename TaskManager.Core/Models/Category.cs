using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Models;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Color { get; set; } = "#808080";

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
