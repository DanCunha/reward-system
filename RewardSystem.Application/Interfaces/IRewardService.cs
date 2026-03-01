using RewardSystem.Application.DTOs.Reward;

namespace RewardSystem.Application.Interfaces;

public interface IRewardService
{
    Task<RewardResponse> CreateAsync(CreateRewardRequest request);
    Task<IEnumerable<RewardResponse>> GetAllAsync();
    Task<bool> RedeemRewardAsync(RedeemRewardRequest request);
}
