using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Data;

public partial class Nation : IBlobObject
{
    public void Activate(int population,InitParms initParms)
    {
        GoodsAvailable = GoodStat.GetRandomGoodStat(initParms.InitialNationGoods);
        Population = population;
        OrdersState = OrdersState.AwaitOrders;
   //     Expeditions.Add(Expedition.CreateHomeExpedition(HomeDistrict ?? "Error"));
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

    public void ConfirmPlayerAllowed(PlayerProfile profile)
    {
        if (profile.UserName == PlayerName) return;
        if (profile.AuthorityLevel >= RoleLevel.Admin) return;
        throw new AppException(ExceptionType.Auth, AuthFailType.UserNotAuthorized, profile.UserName);
    }
    public static Nation Create(string gameName, int nationCode, string playerName)
    {
        return new Nation()
        {
            Id = Guid.NewGuid(),
            Identity = new NationIdentity(gameName, nationCode),
            PlayerName = playerName,
            SeasonCount = -1,
            Naming = new NationNaming() { NationCode = nationCode },
            LineupState = LineupState.Invited,
            OrdersState = OrdersState.None
        };
    }

    public NationMgr CreateMgr()
    {
        NationMgr mgr = new NationMgr()
        {
            Id = Id,
            Identity = Identity,
            Naming = Naming,
            OrdersState = OrdersState,
            SeasonCount = SeasonCount,
            Population = Population,
            LastSeasonReport = NationReport,
            SpyMgrs = Spies.Select(s => s.CreateMgr()).ToList(),
            TradeMgrs = Trades.Select(s => s.CreateMgr()).ToList(),
        };
        mgr.AccountingInit(GoodsAvailable, Population);
        return mgr;
    }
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
