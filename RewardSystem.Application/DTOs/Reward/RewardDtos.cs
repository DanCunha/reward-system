namespace RewardSystem.Application.DTOs.Reward;

public record CreateRewardRequest(string Name, int RequiredPoints);

public record RewardResponse(
    string Id,
    string Name,
    int RequiredPoints,
    bool IsActive,
    DateTime CreatedAt
);

public record RedeemRewardRequest(string ChildId, string RewardId);
