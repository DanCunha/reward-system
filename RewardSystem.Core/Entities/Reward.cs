namespace RewardSystem.Core.Entities;

public class Reward : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int RequiredPoints { get; set; }
    public bool IsActive { get; set; } = true;
}
