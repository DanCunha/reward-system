using RewardSystem.Application.DTOs.Child;
using RewardSystem.Application.Interfaces;
using RewardSystem.Core.Entities;
using RewardSystem.Core.Repositories;

namespace RewardSystem.Application.Services;

public class ChildService : IChildService
{
    private readonly IChildRepository _childRepository;

    public ChildService(IChildRepository childRepository)
    {
        _childRepository = childRepository;
    }

    public async Task<ChildResponse> CreateAsync(CreateChildRequest request)
    {
        var child = new Child
        {
            Id = Guid.NewGuid().ToString(),
            Name = request.Name,
            Age = request.Age,
            PointsBalance = 0, // Starts with 0 points
            CreatedAt = DateTime.UtcNow
        };

        var createdChild = await _childRepository.CreateAsync(child);
        return MapToResponse(createdChild);
    }

    public async Task<IEnumerable<ChildResponse>> GetAllAsync()
    {
        var children = await _childRepository.GetAllAsync();
        return children.Select(MapToResponse);
    }

    public async Task<ChildResponse?> GetByIdAsync(string id)
    {
        var child = await _childRepository.GetByIdAsync(id);
        if (child == null) return null;
        
        return MapToResponse(child);
    }

    private static ChildResponse MapToResponse(Child child)
    {
        return new ChildResponse(
            child.Id,
            child.Name,
            child.Age,
            child.PointsBalance,
            child.CreatedAt
        );
    }
}
