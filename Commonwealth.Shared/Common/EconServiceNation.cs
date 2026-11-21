using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class EconService
{
    public void HandleNations()
    {
        foreach (NationMgr nationMgr in AllNationMgrs)
        {
            HandleNationTrades(nationMgr);
        }
    }

    public void HandleTrades()
    {
        
    }

    public void HandleSpies()
    {
        
    }
}