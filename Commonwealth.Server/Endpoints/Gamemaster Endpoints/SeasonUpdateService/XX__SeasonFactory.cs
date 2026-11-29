using Commonwealth.Server.Data;
using Commonwealth.Server.MgrFactory;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

// public static partial class SeasonFactory
// {
//     public static async Task DetermineResults(GameSetup gameSetup, BlobService blobService, GamemasterResponse response)
//     {
//         string gameName = gameSetup.GameName;
//         GameStatus gameStatus = await GameStatus.RetrieveAsync(gameName, blobService);
//         WorldSetup worldSetup = await WorldSetup.RetrieveAsync(gameName, blobService);
//         WorldStatus worldStatus = await WorldStatus.RetrieveAsync(gameName, blobService);
//         List<Nation> nations = await GameFactory.GatherNationsAsync(gameName, blobService);
//         AccountingService accountingService = CreateAccountingService(nations, gameSetup, worldStatus, worldSetup);
//         accountingService.Execute();
//         accountingService.HandleExpeditionResults();
//         accountingService.Immigration(worldSetup);
        
//         Report worldNews = new Report($"World Report for Last Season");


//         // WHERE IS OWNERSHJIP UPDATED
//         // WHERE ARE REPORTS CREATED (Nation, DISTRICTVILLAGES, DISTRICTGOODS)
//         // Before gameStatus is updated.

//         response.AddMessage($"{gameSetup.GameName} has been updated for {gameStatus.GameDate}");
//     }
//     public static void UpdateStatus(this AccountingService econService, WorldStatus worldStatus, List<Nation> nations, GameSetup gameSetup, GameStatus gameStatus, Report worldNews)
//     {
//                 foreach (DistrictMgr districtMgr in econService.AllDistrictMgrs)
//         {
//             DistrictStatus? districtStatus = worldStatus.Districts.Find(d=>d.Name == districtMgr.Name); 
//             districtStatus?.SeasonUpdate(districtMgr, worldNews, econService.AllNationMgrs, nations.AssembleNationNamings(), gameSetup.EconParms);
//         }        

//         gameStatus.SeasonUpdate(gameSetup, null, null);  // Add Game and WorldNews here once figured out

//         List<VillageMgr> villageMgrs = GatherVillageMgrs(econService.AllDistrictMgrs);
//         foreach (NationMgr nationMgr in econService.AllNationMgrs)
//         {
//             Nation? nation = nations.Find(n=>n.Identity.NationCode == nationMgr.Identity.NationCode);
//             List<VillageMgr> myVillageMgrs = villageMgrs.Where(vm=> vm.Identity.Owner == nationMgr.Identity.NationCode).ToList();
//             List<DistrictMgr> myDistrictMgrs = econService.AllDistrictMgrs.Where(dm=>dm.Owner == nationMgr.Identity.NationCode).ToList();
//             nation?.SeasonUpdate(nationMgr, myDistrictMgrs,myVillageMgrs ,gameStatus.GameDate, econService.EconParms.GoodParms.Select(gp=>gp.Name).ToList());
//         }
//     }

//         public static AccountingService Create(List<Nation> nations, GameSetup gameSetup, WorldStatus status, WorldSetup setup)
//     {
//         List<NationMgr> nationMgrs = nations.AssembleNationMgrs();
//         List<DistrictMgr> districtMgrs = status.Districts.AssembleDistrictMgrs(setup, nations);
//         return new AccountingService(nationMgrs, districtMgrs, new ServerEconMath(), gameSetup.EconParms);
//     }
//     public static List<VillageMgr> GatherVillageMgrs(List<DistrictMgr> districtMgrs)
//     {
//         return districtMgrs.SelectMany(dm=>dm.VillageMgrs).ToList();
//     }

 

    // public static void UpdateTrades(List<NationMgr> nationMgrs, List<Nation> nations)
    // {
    //     foreach (NationMgr nationMgr in nationMgrs)
    //     {
    //         Nation? nation = nations.Find(n => n.Identity.NationCode == nationMgr.Identity.NationCode);
    //         nation?.Trades.RemoveAll(t => t.Order.IsStandingTrade == false);
    //     }
    // }
    // public static void UpdateVillages(List<DistrictMgr> districtMgrs, List<Nation> nations)
    // {
    //     foreach (DistrictMgr districMgr in districtMgrs)
    //     {
    //         foreach (VillageMgr villageMgr in districMgr.VillageMgrs)
    //         {
    //             Nation? nation = nations.Find(n => n.Identity.NationCode == villageMgr.Identity.Owner);
    //             Village? village = nation?.Villages.Find(v => v.Identity.District == districMgr.Name && v.Identity.Name == villageMgr.Identity.Name);
    //             village?.SeasonUpdate(villageMgr);
    //         }
    //     }
    // }


//}