using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Shared.Common;

public class ClientEconMath : IAccountingMath
{
         public (int, REASON) Consume(
          int itemCount,
          List<Asset> goodsCost,
         int staffCost,
          IAccounting source,
          string account)
     {
          while (itemCount > 0)
          {
               if (staffCost > source.StaffRemaining) return (itemCount, REASON.STAFFING);
               source.ConsumeStaff(staffCost);
               source.ConsumeGoods(account, goodsCost);
               itemCount--;
          }
          return (0, REASON.NONE);
     }
}