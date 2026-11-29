using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Shared.Utilities;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class ExpeditionMgr : IOrderMgr<ExpeditionOrder>
{
    public Guid Id { get; set; }
    public bool HasChanged { get; set; }
    public string? District { get; set; }
    public int OwnerId { get; set; }
    public List<string> Adjustments { get; set; } = [];
    public required ExpeditionOrder Order { get; set; }
   public int NameCode { get; set; }
    public string Name { get => NameCode.ToOrdinal(); }

    [JsonConstructor] public ExpeditionMgr() { }

    public void ChangeOrder(ExpeditionOrder order) { Order = order; HasChanged = true; }

}

public class ExpeditionOrder
{
    public Guid Id { get; set; }
    public required string District { get; set; }
    public int Age { get; set; }
    public ExpeditionAction ExpeditionAction { get; set; }
    [JsonConstructor] public ExpeditionOrder() { }
    [SetsRequiredMembers]
    public ExpeditionOrder(string? district)
    {
        District = district ?? string.Empty;
        ExpeditionAction = ExpeditionAction.CLAIM;
        Age = 0;
    }

    public ExpeditionOrder DeepCopy()
    {
        return new ExpeditionOrder()
        {
            Id = Guid.NewGuid(),
            District = District,
            ExpeditionAction = ExpeditionAction,
            Age = Age
        };
    }
}
public enum ExpeditionAction { NONE = 0, CLAIM = 10, MAINTAIN = 20, SUPPORT = 50, RETURN = 99 }