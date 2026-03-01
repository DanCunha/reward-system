using RewardSystem.Application.DTOs.Activity;

namespace RewardSystem.Application.Interfaces;

public interface IActivityService
{
    Task<ActivityResponse> CreateAsync(CreateActivityRequest request);
    Task<ActivityResponse> CompleteActivityAsync(string id);
}
