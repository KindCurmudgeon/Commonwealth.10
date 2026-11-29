using Commonwealth.Shared.Common;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class SpyMgr : IOrderMgr<SpyOrder>
{
    public required Guid Id { get; set; }
    public bool HasChanged { get; set; } 
    public string? District { get; set; }
    public Report? Report { get; set; }
    public List<string> Adjustments { get; set; } = [];

 public int NameCode { get; set; }

    public required SpyOrder Order { get; set; }
    public string CodeName { get => NameCode.ToString("D3"); }
    [JsonConstructor] public SpyMgr(){}

    public void ChangeOrder(SpyOrder order)
    {
        Order = order;
        HasChanged = true;
        NameCode = 0;
    }
}

public class SpyOrder
{
    public SpyState Status { get; set; }
    public string? NewDistrict { get; set; }
    [JsonConstructor] public SpyOrder() {}

    public SpyOrder DeepCopy()
    {
        return new SpyOrder()
        {
            Status = Status,
            NewDistrict = NewDistrict
        };
    }
}
public enum SpyState { NONE = 0, Added = 10, Registered = 20, Active = 30, Inactive = 90, ToBeRetired = 99 }

