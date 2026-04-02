using FluentAssertions;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;
using Xunit;

namespace TaskFlow.UnitTests.Features.Tasks;

public sealed class TaskItemDomainTests
{
    [Fact]
    public void Create_ValidInput_CreatesTask()
    {
        var userId = Guid.NewGuid();
        var task = TaskItem.Create("My task", "desc", TaskPriority.High, null, userId);

        task.Title.Should().Be("My task");
        task.Priority.Should().Be(TaskPriority.High);
        task.Status.Should().Be(TaskStatus.Todo);
        task.UserId.Should().Be(userId);
    }

    [Fact]
    public void Create_EmptyTitle_ThrowsDomainException()
    {
        var act = () => TaskItem.Create("", null, TaskPriority.Low, null, Guid.NewGuid());
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void ChangeStatus_CompletedToTodo_ThrowsDomainException()
    {
        var task = TaskItem.Create("task", null, TaskPriority.Low, null, Guid.NewGuid());
        task.ChangeStatus(TaskStatus.Completed);

        var act = () => task.ChangeStatus(TaskStatus.Todo);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Update_ValidInput_UpdatesFieldsAndSetsUpdatedAt()
    {
        var task = TaskItem.Create("old title", null, TaskPriority.Low, null, Guid.NewGuid());
        task.Update("new title", "new desc", TaskPriority.High, null);

        task.Title.Should().Be("new title");
        task.Description.Should().Be("new desc");
        task.Priority.Should().Be(TaskPriority.High);
        task.UpdatedAt.Should().NotBeNull();
    }
}
