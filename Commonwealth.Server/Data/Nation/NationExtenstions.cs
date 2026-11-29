using System.Reflection.Metadata.Ecma335;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Data;

public partial class Nation : IBlobObject
{
    public void Activate(InitParms initParms)
    {
        GoodsAvailable = GoodStat.GetRandomGoodStat(initParms.InitialNationGoods);
        OrdersState = OrdersState.AwaitOrders;
        // DistrictSetup? home = gameSetup.FindDistrictSetup(HomeDistrict);
        // Population = home?.Population ?? 0;
        // NationReport = new($"Report for {Naming.FormalNation} - {game.GameDate}");
        // NationReport.AddItem($"<b><u>Owned Districts</u></b>: {home?.Name ?? "None"}");
        // EconActivity econActivity = new EconActivity(GoodsAvailable);
        // NationReport.AddTitledList("<b><u>Economics Summary</u></b>:", econActivity.SummarizeEcon());
    }
    public bool UpdateHomeDistrict(string? newDistrict)
    {
        if (newDistrict is null) return false;
        HomeDistrict = newDistrict;
        return true;
    }
    // public void CreateReport(Game game)
    // {
    //     NationReport = new($"Report for {Naming.FormalNation} - {game.GameDate}");
    //     List<District> owned = game.Districts.OwnedBy(Identity.NationCode);
    //     NationReport.AddItem($"<b><u>Owned Districts</u></b>: {string.Join(", ", owned.Select(d => d.Name))}");
    //     FoodMetrics? foodMetrics = Economics.Economics.GetFoodMetrics(Population, GoodsAvailable, game.EconParms);
    //     NationReport.AddTitledList("<b><u>Economics Summary</u></b>:", Economics.Economics.SummarizeEcon(GoodsAvailable));
    // }

    public void SeasonUpdate(NationMgr nationMgr, List<DistrictMgr> myDistrictMgrs, GameDate gameDate, List<string> goodNames)
    {
        SeasonCount = gameDate.SeasonCount;
        Population = myDistrictMgrs.Sum(d => d.Population);
        OrdersState = OrdersState.AwaitOrders;
        GoodsAvailable = nationMgr.Final;

        NationReport = nationMgr.CreateReport("Last Season", myDistrictMgrs, goodNames);
    }
    // public void CreateReport(NationMgr mgr, GameDate? gameDate)
    // {
    //     NationReport = new($"{Naming.FormalNation} - Last Season");
    //     string districtList = string.Join(", ", mgr.DistrictMgrs.Select(d => d.Name));
    //     NationReport.AddItem($"<b><u>Owned Districts</u></b>: ({mgr.DistrictMgrs.Count}) {districtList}");
    //     NationReport.AddItem($"<b><u>Net Population</u></b>: {Population}");
    //     if (mgr?.Adjustments.Count > 0) NationReport.AddTitledList("<b><u>Activity</u></b>:", mgr.Adjustments);
    //     NationReport.AddTitledList("<b><u>Economic Activity</u></b>:", mgr?.SummarizeEcon());

    // }
    public void SeasonUpdateSpies(List<SpyMgr> spyMgrs)
    {
        foreach (SpyMgr spyMgr in spyMgrs)
        {
            Spy? spy = Spies.Find(s => s.Id == spyMgr.Id);
            spy?.SeasonUpdate(spyMgr, this.Spies);
        }
        Spies.RemoveAll(s => s.Order.Status == SpyState.ToBeRetired);
    }

    public void SeasonUpdateTrades()
    {
        Trades.RemoveAll(t => t.Order.IsStandingTrade == false);
    }

    public void SeasonUpdateExpeditions(List<ExpeditionMgr> expeditionMgrs)
    {
        foreach (ExpeditionMgr expeditionMgr in expeditionMgrs)
        {
            Expedition? expedition = Expeditions.Find(e => e.Order.Id == expeditionMgr.Order.Id);
            expedition?.SeasonUpdate(expeditionMgr);
        }
    }
    public void SeasonUpdateVillages(List<VillageMgr> myVillageMgrs)
    {
        foreach (VillageMgr villageMgr in myVillageMgrs)
        {
            Village? village = Villages.Find(v => v.Identity.District == villageMgr.Identity.District && v.Identity.Name == villageMgr.Identity.Name);
            village?.SeasonUpdate(villageMgr);
        }
    }

    public void ConfirmPlayerAllowed(PlayerProfile profile)
    {
        if (profile.UserName == PlayerName) return;
        if (profile.AuthorityLevel >= RoleLevel.Admin) return;
        throw new AppException(ExceptionType.Auth, AuthFailType.UserNotAuthorized, profile.UserName);
    }

    public NationMgr CreateMgr()
    {
        return new NationMgr()
        {
            Identity = Identity,
            Naming = Naming,
            OrdersState = OrdersState,
            SeasonCount = SeasonCount,
            Population = Population,
            LastSeasonReport = NationReport,
            SpyMgrs = AssembleSpyMgrs(),
            TradeMgrs = AssembleTradeMgrs(),
            ExpeditionMgrs = AssembleExpeditionMgrs(),
        };

        List<SpyMgr> AssembleSpyMgrs()
        {
            List<SpyMgr> mgrs = [];
            foreach (Spy spy in Spies)
            {
                mgrs.Add(spy.CreateMgr());
            }
            return mgrs;
        }
        List<TradeMgr> AssembleTradeMgrs()
        {
            List<TradeMgr> mgrs = [];
            foreach (Trade trade in Trades ?? [])
            {
                mgrs.Add(trade.CreateMgr());
            }
            return mgrs;
        }
        List<ExpeditionMgr> AssembleExpeditionMgrs()
        {
            List<ExpeditionMgr> mgrs = [];
            foreach (Expedition expedition in Expeditions)
            {
                mgrs.Add(expedition.CreateMgr(Identity.NationCode));
            }
            return mgrs;
        }
    }
    // public List<Asset> FoodGoodsProratedPerVillage(int foodPerVillage, List<string> foodTypes)
    // {
    //     int foodAvail = NetFoodAvailable(foodTypes);
    //     List<Asset> goodsNeeded = [];
    //     int netGoodsPerVillage = 0;
    //     foreach (Asset good in GoodsAvailable ?? [])
    //     {
    //         if (foodTypes.Contains(good.Name) is false) continue;
    //         double ratio = (double)good.Amount / foodAvail;
    //         int goodPerVillage = (int)Math.Floor(ratio * foodPerVillage);
    //         goodsNeeded.Add(new Asset(good.Name, goodPerVillage));
    //         netGoodsPerVillage += goodPerVillage;
    //     }
    //     int shortfall = foodPerVillage - netGoodsPerVillage;
    //     int n = 0;
    //     while (shortfall > 0)
    //     {
    //         if (n >= goodsNeeded.Count) n = 0;
    //         goodsNeeded[n++].Amount += 1;
    //         shortfall--;
    //     }
    //     return goodsNeeded;
    // }

    // public int NetFoodAvailable(List<string> foodTypes)
    // {
    //     int netFood = 0;
    //     foreach (Asset asset in GoodsAvailable ?? [])
    //     {
    //         if (foodTypes.Contains(asset.Name) is false) continue;
    //         netFood += asset.Amount;
    //     }
    //     return netFood;
    // }
    // public bool UpdateHome(string newHome)
    // {
    //     if (newHome is null) return false;
    //     HomeDistrict = newHome;
    //     return true;
    // }
    public bool UpdateNaming(NationNaming? newNaming)
    {
        if (newNaming is null) return false;
        Naming.Name = newNaming.Name;
        Naming.Possessive = newNaming.Possessive;
        Naming.LeaderTitle = newNaming.LeaderTitle;
        Naming.Government = newNaming.Government;
        return true;
    }
    public bool UpdateAcceptance(bool isAccepted)
    {
        LineupState before = LineupState;
        LineupState = isAccepted ? LineupState.Accepted : LineupState.Regrets;
        if (LineupState == before) return false;
        return true;
    }
}
// public static class NationExtensions
// {
//     public static string NameOf(this List<Nation> nations, int? nationCode)
//     {
//         return nations.Find(n => n.Identity.NationCode == nationCode)?.Naming.Name ?? "unknown";
//     }
//     // public static List<Village> GatherVillages(this List<Nation> nations)
//     // {
//     //     List<Village> villages = [];
//     //     foreach (Nation nation in nations)
//     //     {
//     //         villages.AddRange(nation.Villages ?? []);
//     //     }
//     //     return villages;
//     // }


// }
