using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class SpyMgr
{
    public void HandleSpyCosts(IAccountingManager source, AccountingService accounting)
    {
        List<Asset> cost = GetCost();
        (int adjustedCount, REASON reason) = accounting.EconMath.Consume(1, cost, 0, source, nameof(Accounting.Spying));
        if (adjustedCount > 0)
        {
            Order.Status = SpyState.Inactive;
            source.Adjustments?.Add($"Spy {CodeName} inactive due to insufficient resources.");
        }

        List<Asset> GetCost()
        {
            SpyParms spyParms = accounting.EconParms.SpyParms;
            switch (Order.Status)
            {
                case SpyState.Added:
                case SpyState.Registered:
                    return spyParms.Training;
                case SpyState.Active:
                    return (Order.NewDistrict is null) ? spyParms.Operation : spyParms.Transfer;
                case SpyState.ToBeRetired:
                case SpyState.Inactive:
                default:
                    return [];
            }
        }
    }
}