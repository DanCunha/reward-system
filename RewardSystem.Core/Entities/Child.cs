namespace RewardSystem.Core.Entities;

public class Child : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public int PointsBalance { get; set; }
}
