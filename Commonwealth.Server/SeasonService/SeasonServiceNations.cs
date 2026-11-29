using System.Data;
using Commonwealth.Server.Data;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.SeasonServices;

public partial class SeasonService
{
    public void UpdateNations()
    {
        List<VillageMgr> villageMgrs = AccountingService.AllDistrictMgrs.SelectMany(dm => dm.VillageMgrs).ToList();
        foreach (NationMgr nationMgr in AccountingService.AllNationMgrs)
        {
            Nation? nation = Nations.Find(n => n.Identity.NationCode == nationMgr.Identity.NationCode);
            List<VillageMgr> myVillageMgrs = villageMgrs.Where(vm => vm.Identity.Owner == nationMgr.Identity.NationCode).ToList();
            List<DistrictMgr> myDistrictMgrs = AccountingService.AllDistrictMgrs.Where(dm => dm.Owner == nationMgr.Identity.NationCode).ToList();
            nation?.SeasonUpdate(nationMgr, myDistrictMgrs, GameStatus.GameDate, AccountingService.EconParms.GoodParms.Select(gp => gp.Name).ToList());
            nation?.SeasonUpdateSpies(nationMgr.SpyMgrs); // y
            nation?.SeasonUpdateTrades();  // y
            nation?.SeasonUpdateExpeditions(nationMgr.ExpeditionMgrs); //y
            nation?.SeasonUpdateVillages(myVillageMgrs);
        }
    }
}