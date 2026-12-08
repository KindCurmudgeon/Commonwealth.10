using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class ExpeditionMgr 
{
    public void HandleExpeditionCosts(IAccountingManager source, AccountingService accountingService)
    {
           List<Asset> cost = GetCost();
        (int adjustedCount, REASON reason) = accountingService.EconMath.Consume(1, cost, 0, source, nameof(Accounting.Expeditions));
        if (adjustedCount > 0)
        {
            Order.ExpeditionAction = ExpeditionAction.NONE;
            source.Adjustments?.Add($" inactive due to insufficient resources.");
        }

        List<Asset> GetCost()
        {
            ExpeditionParms expeditionParms = accountingService.EconParms.ExpeditionParms;
            switch (Order.ExpeditionAction)
            {
                case ExpeditionAction.SUPPORT:
                case ExpeditionAction.CLAIM: 
                    return expeditionParms.Claim;
                case ExpeditionAction.MAINTAIN: return expeditionParms.Maintain;
                case ExpeditionAction.DISBAND: return expeditionParms.Disband;

                default: return [];
            }
        }
    } 
}