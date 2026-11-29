using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class VillageMgr
{
    public void HandleVillageActivations(IAccounting source, AccountingService accountingService)
    {
        if (Order.Activate == 0) return;
        List<Asset>? activationCost = accountingService.EconParms.FindVillageParm(Identity.Name)?.Activation;
        if (activationCost is not null)
        {
            (int alteredVillages, REASON reason) = accountingService.EconMath.Consume(Order.Activate, activationCost, 0, source, nameof(Accounting.Villages));
            if (alteredVillages > 0)
            {
                Order.Activate -= alteredVillages;
                Adjustments.Add(accountingService.AdjustmentMsg(alteredVillages, ADJTYPE.ACTIVATION, reason));
            }

        }
    }
    public void HandleVillageOperation(IAccounting source, AccountingService accountingService)
    {
        if (NetActive == 0) return;
        List<Asset>? operationCost = accountingService.EconParms.FindVillageParm(Identity.Name)?.Operation;
        if (operationCost is not null)
        {
            (int alteredVillages, REASON reason) = accountingService.EconMath.Consume(NetActive, operationCost, 0, source, nameof(Accounting.Villages));
            if (alteredVillages > 0)
            {
                Order.Activate -= alteredVillages;
                Adjustments.Add(accountingService.AdjustmentMsg(alteredVillages, ADJTYPE.OPERATION, reason));
            }
        }
    }

    public void HandleVillageConstruction(IAccounting source, AccountingService accountingService)
    {
        if (Order.Build == 0) return;
        List<Asset>? constructionCost = accountingService.EconParms.FindVillageParm(Identity.Name)?.Construction;
        if (constructionCost is not null)
        {
            (int alteredVillages, REASON reason) = accountingService.EconMath.Consume(Order.Build, constructionCost, 0, source, nameof(Accounting.Villages));
            if(alteredVillages > 0)
            {
                Order.Build -= alteredVillages;
                Adjustments.Add(accountingService.AdjustmentMsg(alteredVillages, ADJTYPE.CONSTRUCTION,reason));
            }            
        }
    }

     public void HandleVillageProduction(IAccounting recipient, AccountingService accountingService)
    {
        if (Active <= 0) return;
        Asset? production = accountingService.EconParms.FindVillageParm(Identity.Name)?.Production;
        if (production is null) return;
        production = production.MultiplyBy(Active);
        recipient.AddGoods(nameof(Accounting.Production), new List<Asset>() { production });
    }



}