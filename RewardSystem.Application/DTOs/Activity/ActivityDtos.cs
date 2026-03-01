namespace RewardSystem.Application.DTOs.Activity;

public record CreateActivityRequest(string ChildId, string Title, string Description, int Points);

public record ActivityResponse(
    string Id,
    string ChildId,
    string Title,
    string Description,
    int Points,
    bool IsCompleted,
    DateTime? CompletedAt,
    DateTime CreatedAt
);
