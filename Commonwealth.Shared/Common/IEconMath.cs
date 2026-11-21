using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;

public interface IEconMath
{
     public (int, REASON) Consume(
          int itemCount,
          List<Asset> goodsCost,
          int staffCost,
          Accounting source,
          string account);
}