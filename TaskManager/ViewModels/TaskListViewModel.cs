
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.ViewModels;

public partial class TaskListViewModel : ObservableObject
{
    private readonly ITaskService _taskService;

    [ObservableProperty]
    private ObservableCollection<TaskItem> tasks = new();

    [ObservableProperty]
    private ObservableCollection<Category> categories = new();

    [ObservableProperty]
    private Category? selectedCategory;

    [ObservableProperty]
    private string newTaskTitle = string.Empty;

    [ObservableProperty]
    private string newSubtaskTitle = string.Empty;

    [ObservableProperty]
    private string newCategoryName = string.Empty;

    [ObservableProperty]
    private string newCategoryColor = "#2196F3";

    [ObservableProperty]
    private bool isCategoryFormVisible;

    [ObservableProperty]
    private string categoryActionMessage = string.Empty;

    public bool IsTaskListEmpty => Tasks.Count == 0;

    public TaskListViewModel(ITaskService taskService)
    {
        _taskService = taskService;

        Tasks.CollectionChanged += (sender, args) =>
        {
            OnPropertyChanged(nameof(IsTaskListEmpty));
        };
    }

    public async Task LoadTasksAsync()
    {
        var tasks = await _taskService.GetTasksAsync();

        Tasks.Clear();

        foreach (var task in tasks)
            Tasks.Add(task);
    }

    public async Task LoadCategoriesAsync()
    {
        var categories = await _taskService.GetCategoriesAsync();

        Categories.Clear();

        foreach (var category in categories)
            Categories.Add(category);

        SelectedCategory = Categories.FirstOrDefault();
    }

    public async Task AddTaskAsync(string title, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(title))
            return;

        var task = new TaskItem
        {
            Title = title,
            CategoryId = categoryId,
            Category = Categories.First(c => c.Id == categoryId),
            StatusId = 1
        };

        var addedTask = await _taskService.AddTaskAsync(task);

        Tasks.Add(addedTask);
    }

    public async Task DeleteTaskAsync(TaskItem task)
    {
        await _taskService.DeleteTaskAsync(task.Id);
        Tasks.Remove(task);
    }

    public async Task ToggleTaskStatusAsync(TaskItem task)
    {
        task.StatusId = task.StatusId == 1 ? 2 : 1;

        await _taskService.UpdateTaskAsync(task);

        System.Diagnostics.Debug.WriteLine(
        $"Новый StatusId: {task.StatusId}");

        await LoadTasksAsync();
    }

    [RelayCommand]
    private async Task AddTaskFromInputAsync()
    {
        if (SelectedCategory == null ||
            string.IsNullOrWhiteSpace(NewTaskTitle))
            return;

        await AddTaskAsync(NewTaskTitle, SelectedCategory.Id);

        NewTaskTitle = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteTask(TaskItem task)
    {
        await DeleteTaskAsync(task);
    }

    [RelayCommand]
    private async Task ToggleTaskStatus(TaskItem task)
    {
        await ToggleTaskStatusAsync(task);
    }

    public async Task AddSubtaskAsync(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(NewSubtaskTitle))
            return;

        var subtask = new Subtask
        {
            Title = NewSubtaskTitle,
            TaskItemId = task.Id,
            StatusId = 1
        };

        await _taskService.AddSubtaskAsync(subtask);

        NewSubtaskTitle = string.Empty;

        await LoadTasksAsync();
    }

    public async Task ToggleSubtaskStatusAsync(Subtask subtask)
    {
        subtask.StatusId = subtask.StatusId == 1 ? 2 : 1;

        await _taskService.UpdateSubtaskAsync(subtask);

        await LoadTasksAsync();
    }

    public async Task DeleteSubtaskAsync(Subtask subtask)
    {
        await _taskService.DeleteSubtaskAsync(subtask.Id);

        await LoadTasksAsync();
    }

    [RelayCommand]
    private async Task AddSubtask(TaskItem task)
    {
        await AddSubtaskAsync(task);
    }

    [RelayCommand]
    private async Task ToggleSubtaskStatus(Subtask subtask)
    {
        await ToggleSubtaskStatusAsync(subtask);
    }

    [RelayCommand]
    private async Task DeleteSubtask(Subtask subtask)
    {
        await DeleteSubtaskAsync(subtask);
    }

    [RelayCommand]
    private async Task AddCategoryFromInputAsync()
    {
        if (string.IsNullOrWhiteSpace(NewCategoryName))
            return;

        bool alreadyExists = Categories.Any(c =>
            string.Equals(
                c.Name.Trim(),
                NewCategoryName.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (alreadyExists)
            return;

        var category = new Category
        {
            Name = NewCategoryName.Trim(),
            Color = NewCategoryColor
        };

        await _taskService.AddCategoryAsync(category);
        
        Categories.Add(category);

        NewCategoryName = string.Empty;
        NewCategoryColor = "#2196F3";

        SelectedCategory = category;

        IsCategoryFormVisible = false;
    }

    [RelayCommand]
    private void ToggleCategoryForm()
    {
        IsCategoryFormVisible = !IsCategoryFormVisible;
    }

    [RelayCommand]
    private async Task DeleteCategoryAsync(Category category)
    {
        if (category == null)
            return;

        bool deleted = await _taskService.DeleteCategoryAsync(category.Id);

        if (!deleted)
        {
            CategoryActionMessage =
                $"Нельзя удалить категорию «{category.Name}»: она используется задачами.";

            return;
        }

        Categories.Remove(category);

        // Если удалили выбранную категорию, выбираем другую
        if (SelectedCategory?.Id == category.Id)
            SelectedCategory = Categories.FirstOrDefault();

        CategoryActionMessage =
            $"Категория «{category.Name}» удалена.";
    }
}
