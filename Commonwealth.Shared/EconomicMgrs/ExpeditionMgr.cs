using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Shared.Utilities;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class ExpeditionMgr : IOrderMgr<ExpeditionOrder>
{
    public Guid Id { get; set; }
    public bool HasChanged { get; set; }
    public string? Host { get; set; }
    public ExpeditionResult Result { get; set; }
    public int OwnerId { get; set; }
    public List<string> Adjustments { get; set; } = [];
    public required ExpeditionOrder Order { get; set; }
    public int NameCode { get; set; }
    public string Name { get => (NameCode == 0) ? "Home" : NameCode.ToOrdinal(); }

    [JsonConstructor] public ExpeditionMgr() { }

    public void ChangeOrder(ExpeditionOrder order) { Order = order; HasChanged = true; }

}

public class ExpeditionOrder
{
    public string? Target { get; set; }
    public int? SupportedNationCode {get;set;}
    public int Age { get; set; }
    public ExpeditionAction ExpeditionAction { get; set; }
    [JsonConstructor] public ExpeditionOrder() { }
    public static ExpeditionOrder Create()
    {
        return new ExpeditionOrder()
        {
            Target = null,
            ExpeditionAction = ExpeditionAction.NONE,
            Age = 0,
        };
    }

    public ExpeditionOrder DeepCopy()
    {
        return new ExpeditionOrder()
        {
            Target = Target,
            ExpeditionAction = ExpeditionAction,
            Age = Age
        };
    }
}
public enum ExpeditionAction { NONE = 0, MAINTAIN = 10, CLAIM = 20, SUPPORT = 25, DISBAND = 99 }
public enum ExpeditionResult { NONE = 0, SUCCESS = 10, FAILURE = 20 }
public enum ExpeditionState { NONE = 0, Added = 10, Registered = 20, Active = 30, ToBeDisbanded = 99 }