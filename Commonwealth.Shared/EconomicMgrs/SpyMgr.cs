using Commonwealth.Shared.Common;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Commonwealth.Shared.EconomicMgrs;

public class SpyMgr : IOrderMgr<SpyOrder>
{
    public Guid Id { get; set; }
    public bool HasChanged { get; set; }
    public int NationCode { get; set; }
    public int NameCode { get; set; }
    public SpyOrder Order { get => _order; }
    [JsonRequired] private SpyOrder _order { get; set; }
    public string? District { get; set; }
    public Report? Report { get; set; }
    public List<string> Adjustments { get; set; } = [];
    public string Name { get => NameCode.ToString("D3"); }

    [JsonConstructor, SetsRequiredMembers]
    public SpyMgr(SpyOrder order, bool isNew = false)
    {
        Id = Guid.NewGuid();
        _order = order;
        HasChanged = isNew;
    }

    public void ChangeOrder(SpyOrder order)
    {
        _order = order;
        HasChanged = true;
    }
    // public void HandleTransaction(NationMgr nationMgr, SpyParms spyParms, EconMath econMath)
    // {
    //     List<Asset> cost = GetCost();
    //     (int adjustedCount, REASON reason) = econMath.DependentConsume(1, cost, nationMgr, nationMgr, nationMgr, nameof(EconActivity.Spying), 0);
    //     if (adjustedCount == 0 && Order.Status == SpyState.Inactive)
    //     {
    //         Order.Status = SpyState.Active;
    //     }
    //     if (adjustedCount > 0)
    //     {
    //         Order.Status = SpyState.Active;
    //         nationMgr.Adjustments?.Add($"Spy {Name} inactive due to insufficient resources.");
    //     }

    //     List<Asset> GetCost()
    //     {
    //         switch (Order.Status)
    //         {
    //             case SpyState.Added:
    //             case SpyState.Registered:
    //                 return spyParms.Training;
    //             case SpyState.Active:
    //                 return (Order.NewDistrict is null) ? spyParms.Operation : spyParms.Transfer;
    //             case SpyState.ToBeRetired:
    //             case SpyState.Inactive:
    //             default:
    //                 return [];
    //         }
    //     }
    // }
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

// public class SpyHelper : EconMath
// {
//     private SpyParms SpyParms { get; init; } = default!;
//     public SpyHelper(SpyParms spyParms, List<GoodParm> goodParms, bool isClient) : base(goodParms, isClient)
//     {
//         SpyParms = spyParms;
//     }


//     public void HandleEcon(SpyMgr spyMgr, NationMgr nationMgr)
//     {
//         List<Asset>? cost = GetCost();
//         (int adjustedCount, REASON reason) = DependentConsume(1, cost, null, nationMgr, null, nameof(EconActivity.Spying), null);
//         if (adjustedCount == 0 && spyMgr.Order.Status == SpyState.Inactive)
//         {
//             spyMgr.Order.Status = SpyState.Active;
//         }
//         if (adjustedCount > 0)
//         {
//             spyMgr.Order.Status = SpyState.Active;
//             nationMgr.Adjustments?.Add($"Spy {spyMgr.Name} inactive due to insufficient resources.");
//         }

//         List<Asset>? GetCost()
//         {
//             switch (spyMgr.Order.Status)
//             {
//                 case SpyState.Added:
//                 case SpyState.Registered:
//                     return SpyParms.Training;
//                 case SpyState.Active:
//                     return (spyMgr.Order.NewDistrict is null) ? SpyParms.Operation : SpyParms.Transfer;
//                 case SpyState.ToBeRetired:
//                 case SpyState.Inactive:
//                 default:
//                     return null;
//             }
//         }
//     }
// }

// public class SpyIdentity(int nationCode, int spyId)
// {
//     public int SpyId { get; set; } = spyId;
//     public int NationCode { get; set; } = nationCode;

//     public bool Equals(SpyIdentity other)
//     {
//         if (NationCode != other.NationCode) return false;
//         if (SpyId != other.SpyId) return false;
//         return true;
//     }
//     public override string ToString() => SpyId.ToString("D3");
// }
//public enum SpyAction { NONE = 0, TOBEADDED = 10, TOBEREMOVED = 99 }

// public partial class EconomicMgr
// {
//     public void HandleSpy(SpyMgr spyMgr, NationMgr nationMgr)
//     {
//         List<Asset>? cost = GetCost(spyMgr);
//         (int adjustedCount, REASON reason) = DependentConsume(1, cost, null, nationMgr, null, nameof(EconActivity.Spying), null);
//         if (adjustedCount == 0 && spyMgr.Order.Status == SpyState.Inactive)
//         {
//             spyMgr.Order.Status = SpyState.Active;
//         }
//         if (adjustedCount > 0)
//         {
//             spyMgr.Order.Status = SpyState.Active;
//             nationMgr.Adjustments?.Add($"Spy {spyMgr.Name} inactive due to insufficient resources.");
//         }

//         List<Asset>? GetCost(SpyMgr mgr)
//         {
//             switch (mgr.Order.Status)
//             {
//                 case SpyState.ToBeRetired:
//                     return null;
//                 case SpyState.Added:
//                 case SpyState.Registered:
//                     return EconParms.SpyParms.Training;
//                 case SpyState.Active:
//                     return (mgr.Order.NewDistrict is null) ? EconParms.SpyParms.Operation : EconParms.SpyParms.Transfer;
//                 case SpyState.Inactive:
//                 default:
//                     return null;

//             }
//         }
//     }
// }
