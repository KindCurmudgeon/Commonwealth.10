using Commonwealth.Server.Data;
using Commonwealth.Server.MgrFactory;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static class SeasonFactory
{
    public static async Task Update(GameSetup gameSetup, BlobService blobService, GamemasterResponse response)
    {
        string gameName = gameSetup.GameName;
        GameStatus gameStatus = await GameStatus.RetrieveAsync(gameName, blobService);
        WorldSetup worldSetup = await WorldSetup.RetrieveAsync(gameName, blobService);
        WorldStatus worldStatus = await WorldStatus.RetrieveAsync(gameName, blobService);
        List<Nation> nations = await GameFactory.GatherNationsAsync(gameName, blobService);
        EconService econService = CreateEconService(nations, gameSetup, worldStatus, worldSetup);
        econService.GetResults();
        econService.Immigration(worldSetup);

        Report worldNews = new Report($"World Report for Last Season");

        foreach (DistrictMgr districtMgr in econService.AllDistrictMgrs)
        {
            DistrictStatus? districtStatus = worldStatus.Districts.Find(d=>d.Name == districtMgr.Name); 
            districtStatus?.SeasonUpdate(districtMgr, worldNews, nations.AssembleNationNamings(), gameSetup.EconParms);
        }        

        gameStatus.SeasonUpdate(gameSetup, null, null);  // Add Game and WorldNews here once figured out

        List<VillageMgr> villageMgrs = GatherVillageMgrs(econService.AllDistrictMgrs);
        foreach (NationMgr nationMgr in econService.AllNationMgrs)
        {
            Nation? nation = nations.Find(n=>n.Identity.NationCode == nationMgr.Identity.NationCode);
            List<VillageMgr> myVillageMgrs = villageMgrs.Where(vm=> vm.Identity.Owner == nationMgr.Identity.NationCode).ToList();
            List<DistrictMgr> myDistrictMgrs = econService.AllDistrictMgrs.Where(dm=>dm.Owner == nationMgr.Identity.NationCode).ToList();
            nation?.SeasonUpdate(nationMgr, myDistrictMgrs,myVillageMgrs ,gameStatus.GameDate, econService.EconParms.GoodParms.Select(gp=>gp.Name).ToList());
        }
        // WHERE IS OWNERSHJIP UPDATED
        // WHERE ARE REPORTS CREATED (Nation, DISTRICTVILLAGES, DISTRICTGOODS)
        // Before gameStatus is updated.

        response.AddMessage($"{gameSetup.GameName} has been updated for {gameStatus.GameDate}");
    }

    public static EconService CreateEconService(List<Nation> nations, GameSetup gameSetup, WorldStatus status, WorldSetup setup)
    {
        List<NationMgr> nationMgrs = nations.AssembleNationMgrs();
        List<DistrictMgr> districtMgrs = status.Districts.AssembleDistrictMgrs(setup, nations);
        return new EconService(nationMgrs, districtMgrs, new ServerEconMath(), gameSetup.EconParms);
    }
    public static List<VillageMgr> GatherVillageMgrs(List<DistrictMgr> districtMgrs)
    {
        return districtMgrs.SelectMany(dm=>dm.VillageMgrs).ToList();
    }

    public static void Immigration(this EconService econService, WorldSetup worldSetup)
    {
        List<DistrictMgr> districtMgrs = econService.AllDistrictMgrs;
        List<Movement> movements = GetMovements();
        UpdatePopulations();


        List<Movement> GetMovements()
        {
            List<Movement> Movements = [];
            foreach (DistrictMgr mgr in districtMgrs)
            {
                DistrictSetup districtSetup = worldSetup.GetDistrict(mgr.Name);

                foreach (string destination in districtSetup.Connections)
                {
                    DistrictMgr? target = districtMgrs.Find(e => e.Name == destination);
                    if (target is null) continue;
                    double delta = target.FoodMetrics?.SeasonsOfFood ?? 0 - mgr.FoodMetrics?.SeasonsOfFood ?? 0;
                    if (delta <= 0) continue;
                    int amount = (int)Math.Floor(delta * econService.EconParms.ImmigrationFactor);
                    Movements.Add(new Movement(mgr, target, amount));
                }
            }
            return Movements;
        }

        void UpdatePopulations()
        {
            foreach (DistrictMgr mgr in districtMgrs)
            {
                List<Movement> fromDistrict = movements.Where(m => m.Source.Name == mgr.Name).OrderByDescending(m => m.Amount).ToList();
                foreach (Movement movement in fromDistrict)
                {
                    movement.Emmigration();
                }
            }
            foreach (DistrictMgr mgr in districtMgrs)
            {
                List<Movement> toDistrict = movements.Where(m => m.Target.Name == mgr.Name).ToList();
                foreach (Movement movement in toDistrict)
                {
                    movement.Immigration();
                }
            }
        }
    }
    private class Movement(DistrictMgr source, DistrictMgr target, int amount)
    {
        public DistrictMgr Source = source;
        public DistrictMgr Target = target;
        public int Amount = amount;

        public void Emmigration()
        {
            if (Amount > Source.Population) Amount = Source.Population;
            Source.Population -= Amount;
            Target.Population += Amount;
        }
        public void Immigration()
        {
            Source.Population -= Amount;
            Target.Population += Amount;
        }
    }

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


}