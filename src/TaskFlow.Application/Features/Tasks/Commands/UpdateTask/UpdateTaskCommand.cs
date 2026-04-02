using FluentValidation;
using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Mappings;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Tasks.Commands.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid Id,
    string Title,
    string? Description,
    TaskPriority Priority,
    TaskStatus Status,
    DateTime? DueDate
) : IRequest<Result<TaskDto>>;

public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000).When(x => x.Description is not null);
    }
}

public sealed class UpdateTaskCommandHandler(
    ITaskRepository taskRepository,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateTaskCommand, Result<TaskDto>>
{
    public async Task<Result<TaskDto>> Handle(UpdateTaskCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is null)
            throw new UnauthorizedException();

        var task = await taskRepository.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(TaskFlow.Domain.Entities.TaskItem), request.Id);

        if (task.UserId != currentUser.UserId.Value)
            throw new UnauthorizedException("You do not have permission to update this task.");

        task.Update(request.Title, request.Description, request.Priority, request.DueDate);
        task.ChangeStatus(request.Status);

        await taskRepository.UpdateAsync(task, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<TaskDto>.Success(task.ToDto());
    }
}
