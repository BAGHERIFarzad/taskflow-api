using FluentAssertions;
using NSubstitute;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Features.Tasks.Commands.CreateTask;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;
using Xunit;

namespace TaskFlow.UnitTests.Features.Tasks;

public sealed class CreateTaskCommandTests
{
    private readonly ITaskRepository _taskRepository = Substitute.For<ITaskRepository>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    private CreateTaskCommandHandler CreateHandler() =>
        new(_taskRepository, _currentUser, _unitOfWork);

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSuccess()
    {
        var userId = Guid.NewGuid();
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.UserId.Returns(userId);

        var command = new CreateTaskCommand("Test task", "A description", TaskPriority.High, null);
        var handler = CreateHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Title.Should().Be("Test task");
        result.Value.UserId.Should().Be(userId);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Unauthenticated_ThrowsUnauthorizedException()
    {
        _currentUser.IsAuthenticated.Returns(false);
        _currentUser.UserId.Returns((Guid?)null);

        var command = new CreateTaskCommand("Test", null, TaskPriority.Low, null);
        var handler = CreateHandler();

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            handler.Handle(command, CancellationToken.None));
    }
}
