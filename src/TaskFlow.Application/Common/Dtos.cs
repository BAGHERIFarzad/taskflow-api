using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Common;

public sealed record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    TaskStatus Status,
    TaskPriority Priority,
    DateTime? DueDate,
    Guid UserId,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public sealed record AuthResponse(
    string AccessToken,
    string Email,
    string FullName,
    DateTime ExpiresAt
);
