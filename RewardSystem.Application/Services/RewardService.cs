using RewardSystem.Application.DTOs.Reward;
using RewardSystem.Application.Interfaces;
using RewardSystem.Core.Entities;
using RewardSystem.Core.Repositories;

namespace RewardSystem.Application.Services;

public class RewardService : IRewardService
{
    private readonly IRewardRepository _rewardRepository;
    private readonly IChildRepository _childRepository;
    private readonly IPointsHistoryRepository _pointsHistoryRepository;

    public RewardService(
        IRewardRepository rewardRepository,
        IChildRepository childRepository,
        IPointsHistoryRepository pointsHistoryRepository)
    {
        _rewardRepository = rewardRepository;
        _childRepository = childRepository;
        _pointsHistoryRepository = pointsHistoryRepository;
    }

    public async Task<RewardResponse> CreateAsync(CreateRewardRequest request)
    {
        var reward = new Reward
        {
            Id = Guid.NewGuid().ToString(),
            Name = request.Name,
            RequiredPoints = request.RequiredPoints,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _rewardRepository.CreateAsync(reward);
        return MapToResponse(created);
    }

    public async Task<IEnumerable<RewardResponse>> GetAllAsync()
    {
        var rewards = await _rewardRepository.GetAllAsync();
        return rewards.Select(MapToResponse);
    }

    public async Task<bool> RedeemRewardAsync(RedeemRewardRequest request)
    {
        var reward = await _rewardRepository.GetByIdAsync(request.RewardId);
        if (reward == null || !reward.IsActive) throw new Exception("Reward not found or inactive");

        var child = await _childRepository.GetByIdAsync(request.ChildId);
        if (child == null) throw new Exception("Child not found");

        if (child.PointsBalance < reward.RequiredPoints)
            throw new Exception("Not enough points");

        // Regra de Negócio: Deduzir pontos
        child.PointsBalance -= reward.RequiredPoints;

        // Regra de Negócio: Histórico
        var history = new PointsHistory
        {
            Id = Guid.NewGuid().ToString(),
            ChildId = child.Id,
            Type = TransactionType.Spent,
            Points = reward.RequiredPoints,
            ReferenceId = reward.Id,
            Description = $"Redeemed reward: {reward.Name}",
            CreatedAt = DateTime.UtcNow
        };

        await _childRepository.UpdateAsync(child);
        await _pointsHistoryRepository.CreateAsync(history);

        return true;
    }

    private static RewardResponse MapToResponse(Reward reward)
    {
        return new RewardResponse(
            reward.Id,
            reward.Name,
            reward.RequiredPoints,
            reward.IsActive,
            reward.CreatedAt
        );
    }
}
