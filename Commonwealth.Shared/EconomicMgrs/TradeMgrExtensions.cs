namespace Commonwealth.Shared.EconomicMgrs;

public partial class TradeMgr
{
    public void HandleTransaction(IAccountingManager source, AccountingService accountingService)
    {
        if (Order is null) return;
        if (Order.SendNeededGoods is true)
        {
            DistrictMgr? districtMgr = accountingService.AllDistrictMgrs.Find(d => d.Name == source.Name);
            Order.Send = districtMgr?.GetDistrictNeed(accountingService) ?? [];
        }
        (int tradeAltered, REASON reason) = accountingService.EconMath.Consume(1, Order.Send, 0, source, nameof(Accounting.Trading));
        if (tradeAltered > 0)
        {
            Order.IsNullified = true;
            source.Adjustments.Add(accountingService.AdjustmentMsg(tradeAltered, ADJTYPE.ACTIVATION, reason));
        }
        HandleTradeReceive(Order);
    }

    private void HandleTradeReceive(TradeOrder order)
    {
        //  if (order?.Receive is null) return;
        if (order.IsNullified == true) return;
        switch (order.TradeType)
        {
            case TRADETYPE.NATION:
            case TRADETYPE.DISTRICT:
                order.Receiver?.AddGoods(nameof(Accounting.Trading), order.Send);
                break;
            case TRADETYPE.MARKET:
                if (order.Receive is null) break;
       //         destination.AddGoods(nameof(Accounting.Trades), new List<Asset>() { order.Receive });
                break;
            default: break;
        }
    }
}