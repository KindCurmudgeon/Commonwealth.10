using System.ComponentModel;
using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;

// public partial class AccountingService
// {
//     public void HandlePopulationConsumption(DistrictMgr districtMgr)
//     {
//         List<Asset> foodConsumed = districtMgr.FoodMetrics.AllocatedFoodConsumed;
//         EconMath.Consume(1, foodConsumed, 0, districtMgr, nameof(Accounting.Food));
//     }
//     public void HandleVillageCosts(DistrictMgr districtMgr)
//     {
//         List<VillageMgr> villageMgrs = districtMgr.VillageMgrs;

//         //Need Prioritized Short
//         foreach (VillageMgr mgr in villageMgrs) VillageActivation(mgr, districtMgr);
//         foreach (VillageMgr mgr in villageMgrs) VillageOperation(mgr, districtMgr);
//         foreach (VillageMgr mgr in villageMgrs) VillageConstruction(mgr, districtMgr);

//         // foreach (VillageMgr mgr in prioritizedMgrs) mgr.Operation(this, econMgr, econService);
//         // foreach (VillageMgr mgr in prioritizedMgrs) mgr.Construction(this, econMgr, econService);
//         // foreach (VillageMgr mgr in prioritizedMgrs) mgr.Production(this, econMgr, econService);
//     }
//     public void HandleVillageProduction(DistrictMgr districtMgr)
//     {
//               foreach (VillageMgr mgr in districtMgr.VillageMgrs) VillageProduction(mgr, districtMgr);  
//     }
//     public void VillageActivation(VillageMgr villageMgr, DistrictMgr districtMgr)
//     {
//         List<Asset>? activationCost = EconParms.FindVillageParm(villageMgr.Identity.Name)?.Activation;
//         if (activationCost is not null)
//         {
//             (int alteredVillages, REASON reason) = EconMath.Consume(villageMgr.Order.Activate, activationCost, 0, districtMgr, nameof(Accounting.Villages));
//             if (alteredVillages > 0)
//             {
//                 villageMgr.Order.Activate -= alteredVillages;
//                 villageMgr.Adjustments.Add(CreateAjustmentString(alteredVillages, ADJTYPE.ACTIVATION, reason));
//             }

//         }
//     }
//     public void VillageOperation(VillageMgr villageMgr, DistrictMgr districtMgr)
//     {
//         int netActive = villageMgr.NetActive;
//         List<Asset>? operationCost = EconParms.FindVillageParm(villageMgr.Identity.Name)?.Operation;
//         if (operationCost is not null)
//         {
//             (int alteredVillages, REASON reason) = EconMath.Consume(netActive, operationCost, 0, districtMgr, nameof(Accounting.Villages));
//             if (alteredVillages > 0)
//             {
//                 villageMgr.Order.Activate -= alteredVillages;
//                 villageMgr.Adjustments.Add(CreateAjustmentString(alteredVillages, ADJTYPE.OPERATION, reason));
//             }
//         }
//     }

//     public void VillageConstruction(VillageMgr villageMgr, DistrictMgr districtMgr)
//     {
//         List<Asset>? constructionCost = EconParms.FindVillageParm(villageMgr.Identity.Name)?.Construction;
//         if (constructionCost is not null)
//         {
//             (int alteredVillages, REASON reason) = EconMath.Consume(villageMgr.Order.Build, constructionCost, 0, districtMgr, nameof(Accounting.Villages));
//             if(alteredVillages > 0)
//             {
//                 villageMgr.Order.Build -= alteredVillages;
//                 villageMgr.Adjustments.Add(CreateAjustmentString(alteredVillages, ADJTYPE.CONSTRUCTION,reason));
//             }            
//         }
//     }

//      public void VillageProduction(VillageMgr villageMgr, DistrictMgr districtMgr)
//     {
//         if (villageMgr.Active <= 0) return;
//         Asset? production = EconParms.FindVillageParm(villageMgr.Identity.Name)?.Production;
//         if (production is null) return;
//         production = production.MultiplyBy(villageMgr.Active);
//         NationMgr? nationMgr = AllNationMgrs.Find(n => n.Identity.NationCode == villageMgr.Identity.Owner);
//         nationMgr?.AddGoods(nameof(Accounting.Production), new List<Asset>() { production });
//     }
// }