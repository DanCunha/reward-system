namespace RewardSystem.Core.Entities;

public enum TransactionType
{
    Earned,
    Spent
}

public class PointsHistory : BaseEntity
{
    public string ChildId { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public int Points { get; set; }
    public string ReferenceId { get; set; } = string.Empty; // Id of Activity or Reward
    public string Description { get; set; } = string.Empty;
}
