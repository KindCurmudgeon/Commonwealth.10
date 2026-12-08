using Commonwealth.Server.Data;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.SeasonServices;

public partial class SeasonService
{
    public void UpdateWorldStatus()
    {
        foreach (DistrictMgr districtMgr in AccountingService.AllDistrictMgrs)
        {
            District? districtStatus = WorldStatus.Districts.Find(d => d.Name == districtMgr.Name);
            districtStatus?.SeasonUpdate(districtMgr, WorldNews, AccountingService.EconParms);
        }
    }
}