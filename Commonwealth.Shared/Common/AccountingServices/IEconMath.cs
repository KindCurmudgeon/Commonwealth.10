using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;

public interface IAccountingMath
{
     public (int, REASON) Consume(
          int itemCount,
          List<Asset> goodsCost,
          int staffCost,
          IAccounting source,
          string account);
}