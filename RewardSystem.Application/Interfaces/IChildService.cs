using RewardSystem.Application.DTOs.Child;

namespace RewardSystem.Application.Interfaces;

public interface IChildService
{
    Task<ChildResponse> CreateAsync(CreateChildRequest request);
    Task<IEnumerable<ChildResponse>> GetAllAsync();
    Task<ChildResponse?> GetByIdAsync(string id);
}
