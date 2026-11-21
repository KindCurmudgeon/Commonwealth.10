
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Client.ClientEconomics;
// public partial class ClientEconomicMgr
// {
//     public void DetermineResults()
//     {
//         ResetEconomics();
//         HandleTradeTransactions();
//     //    HandleTradeReceives();
//         foreach (DistrictMgr districtMgr in AllDistrictMgrs) districtMgr.HandlePopulationConsumption(EconMath);
//         foreach (DistrictMgr districtMgr in AllDistrictMgrs) districtMgr.HandleVillageTransactions(this, EconMath);
//         HandleSpyTransactions();
//     }
//     private void ResetEconomics()
//     {
//         NationMgr.Reset();
//         foreach (DistrictMgr mgr in AllDistrictMgrs) mgr.Reset();
//     }
//     // private void HandleVillagesHere(DistrictMgr districtMgr)
//     // {
//     //     List<VillageMgr> vMgrHere = AllVillageMgrs.Here(districtMgr.Name).OrderByDescending(vm => vm.Order.PremiumWages).ToList();
//     //     foreach (VillageMgr mgr in vMgrHere) VillageActivation(mgr, districtMgr, NationMgr);
//     //     foreach (VillageMgr mgr in vMgrHere) VillageOperation(mgr, districtMgr, NationMgr);
//     //     foreach (VillageMgr mgr in vMgrHere) VillageConstruction(mgr, districtMgr, NationMgr);
//     //     foreach (VillageMgr mgr in vMgrHere) VillageProduction(mgr, NationMgr);
//     // }
    
//     private void HandleTradeTransactions()
//     {
//         foreach (TradeMgr tradeMgr in AllTradeMgrs)
//         {
//             tradeMgr.HandleTransaction(NationMgr, AllNationMgrs, AllDistrictMgrs, AllVillageMgrs, EconMath);
//         }
//     }
//     // private void HandleTradeReceives()
//     // {
//     //     foreach (TradeMgr mgr in AllTradeMgrs)
//     //     {
//     //    //     HandleTradeReceive(mgr, NationMgr);
//     //    mgr.HandleEconReceive(NationMgr, EconMath);
//     //     }
//     // }
//     private void HandleSpyTransactions()
//     {
//         foreach (SpyMgr spyMgr in AllSpyMgrs)
//         {
//       //      HandleSpy(spyMgr, NationMgr);
//             spyMgr.HandleTransaction(NationMgr, EconParms.SpyParms, EconMath);
//         }
//     }

// }