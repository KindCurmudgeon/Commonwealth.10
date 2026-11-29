using System.Reflection.Metadata;
using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;

// public partial class AccountingService
// {
//     public void HandleSpyCosts(NationMgr nationMgr)
//     {
//         foreach (SpyMgr spyMgr in nationMgr.SpyMgrs)
//         {
//             HandleSpy(spyMgr, nationMgr);
//         }
//     }
//     public void HandleSpy(SpyMgr spyMgr, NationMgr nationMgr)
//     {
//         List<Asset> cost = GetCost();
//         (int adjustedCount, REASON reason) = EconMath.Consume(1, cost, 0, nationMgr, nameof(Accounting.Spying));
//         if (adjustedCount > 0)
//         {
//             spyMgr.Order.Status = SpyState.Inactive;
//             nationMgr.Adjustments?.Add($"Spy {spyMgr.Name} inactive due to insufficient resources.");
//         }

//         List<Asset> GetCost()
//         {
//             switch (spyMgr.Order.Status)
//             {
//                 case SpyState.Added:
//                 case SpyState.Registered:
//                     return EconParms.SpyParms.Training;
//                 case SpyState.Active:
//                     return (spyMgr.Order.NewDistrict is null) ? EconParms.SpyParms.Operation : EconParms.SpyParms.Transfer;
//                 case SpyState.ToBeRetired:
//                 case SpyState.Inactive:
//                 default:
//                     return [];
//             }
//         }
//     }
// }