using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.Entities;

public sealed class TaskItem : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskStatus Status { get; private set; } = TaskStatus.Todo;
    public TaskPriority Priority { get; private set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; private set; }
    public Guid UserId { get; private set; }

    private TaskItem() { }

    public static TaskItem Create(
        string title,
        string? description,
        TaskPriority priority,
        DateTime? dueDate,
        Guid userId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");

        if (title.Length > 200)
            throw new DomainException("Task title cannot exceed 200 characters.");

        return new TaskItem
        {
            Title = title.Trim(),
            Description = description?.Trim(),
            Priority = priority,
            DueDate = dueDate,
            UserId = userId
        };
    }

    public void Update(string title, string? description, TaskPriority priority, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeStatus(TaskStatus newStatus)
    {
        if (Status == TaskStatus.Completed && newStatus == TaskStatus.Todo)
            throw new DomainException("Cannot reopen a completed task.");

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
}
