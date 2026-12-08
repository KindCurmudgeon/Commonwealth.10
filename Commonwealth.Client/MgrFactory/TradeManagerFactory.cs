using Commonwealth.Shared.EconomicMgrs;

public static class TradeMgrFactory
{
     public static TradeMgr Create(TRADETYPE type)
     {
          return new TradeMgr()
          {
               Id = Guid.NewGuid(),
               HasChanged = true,
               Order = new TradeOrder()
               {
                    TradeType = type,
                    SendNeededGoods =false,
                    IsStandingTrade = false,
                    IsNullified = false
               }
          };
     }
}