using RewardSystem.Application.DTOs.Activity;
using RewardSystem.Application.Interfaces;
using RewardSystem.Core.Entities;
using RewardSystem.Core.Repositories;

namespace RewardSystem.Application.Services;

public class ActivityService : IActivityService
{
    private readonly IActivityRepository _activityRepository;
    private readonly IChildRepository _childRepository;
    private readonly IPointsHistoryRepository _pointsHistoryRepository;

    public ActivityService(
        IActivityRepository activityRepository,
        IChildRepository childRepository,
        IPointsHistoryRepository pointsHistoryRepository)
    {
        _activityRepository = activityRepository;
        _childRepository = childRepository;
        _pointsHistoryRepository = pointsHistoryRepository;
    }

    public async Task<ActivityResponse> CreateAsync(CreateActivityRequest request)
    {
        var activity = new Activity
        {
            Id = Guid.NewGuid().ToString(),
            ChildId = request.ChildId,
            Title = request.Title,
            Description = request.Description,
            Points = request.Points,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        var createdActivity = await _activityRepository.CreateAsync(activity);
        return MapToResponse(createdActivity);
    }

    public async Task<ActivityResponse> CompleteActivityAsync(string id)
    {
        var activity = await _activityRepository.GetByIdAsync(id);
        if (activity == null) throw new Exception("Activity not found");
        if (activity.IsCompleted) throw new Exception("Activity already completed");

        var child = await _childRepository.GetByIdAsync(activity.ChildId);
        if (child == null) throw new Exception("Child not found");

        // Regra de Ngócio: Concluir atividade
        activity.IsCompleted = true;
        activity.CompletedAt = DateTime.UtcNow;

        // Regra de Ngócio: Somar pontos
        child.PointsBalance += activity.Points;

        // Regra de Ngócio: Histórico
        var history = new PointsHistory
        {
            Id = Guid.NewGuid().ToString(),
            ChildId = child.Id,
            Type = TransactionType.Earned,
            Points = activity.Points,
            ReferenceId = activity.Id,
            Description = $"Earned from activity: {activity.Title}",
            CreatedAt = DateTime.UtcNow
        };

        // Salvar tudo (em mongodb ideal seria transaction, mas aqui faremos sequencial)
        await _childRepository.UpdateAsync(child);
        await _pointsHistoryRepository.CreateAsync(history);
        await _activityRepository.UpdateAsync(activity);

        return MapToResponse(activity);
    }

    private static ActivityResponse MapToResponse(Activity activity)
    {
        return new ActivityResponse(
            activity.Id,
            activity.ChildId,
            activity.Title,
            activity.Description,
            activity.Points,
            activity.IsCompleted,
            activity.CompletedAt,
            activity.CreatedAt
        );
    }
}
