namespace RewardSystem.Application.DTOs.Child;

public record CreateChildRequest(string Name, int Age);

public record ChildResponse(
    string Id,
    string Name,
    int Age,
    int PointsBalance,
    DateTime CreatedAt
);
