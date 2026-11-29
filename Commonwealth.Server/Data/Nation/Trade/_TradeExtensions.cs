using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.Data;
public partial class Trade
{
     public TradeMgr CreateMgr()
     {
          return new TradeMgr()
          {
            Order = Order,
               HasChanged = false,
               Adjustments = [],
          };
     }
}