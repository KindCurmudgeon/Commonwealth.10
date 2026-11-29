using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.Endpoints;

public class ServerEconMath : IAccountingMath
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
               if (source.Final.IsSufficient(goodsCost) is false) return (itemCount, REASON.GOODS);
               if (staffCost > source.StaffRemaining) return (itemCount, REASON.STAFFING);
               source.ConsumeGoods(account, goodsCost);
               source.ConsumeStaff(staffCost);
               itemCount--;
          }
          return (0, REASON.NONE);
     }
    // public (int, REASON) Consume(
    //  int itemCount,
    //  List<Asset> goodsCost,
    // int staffCost,
    //  EconActivity source,
    //  string account)
    // {
    //     while (itemCount > 0)
    //     {
    //         if (staffCost > source.StaffRemaining) return (itemCount, REASON.STAFFING);
    //         source.ConsumeStaff(staffCost);
    //         source.ConsumeGoods(account, goodsCost);
    //         itemCount--;
    //     }
    //     return (0, REASON.NONE);
    // }
}