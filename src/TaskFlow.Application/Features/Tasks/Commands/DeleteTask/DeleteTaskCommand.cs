using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Tasks.Commands.DeleteTask;

public sealed record DeleteTaskCommand(Guid Id) : IRequest<Result>;

public sealed class DeleteTaskCommandHandler(
    ITaskRepository taskRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTaskCommand, Result>
{
    public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is null)
            throw new UnauthorizedException();

        var task = await taskRepository.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(TaskFlow.Domain.Entities.TaskItem), request.Id);

        if (task.UserId != currentUser.UserId.Value)
            throw new UnauthorizedException("You do not have permission to delete this task.");

        await taskRepository.DeleteAsync(task, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
