using Commonwealth.Shared.Common;
using Commonwealth.Shared.Utilities;

namespace Commonwealth.Shared.EconomicMgrs;

public class EconMath
{
     //   public List<GoodParm> GoodParms { get; init; }
     public EconParms EconParms { get; set; }
     public bool IsClient { get; init; }

     public EconMath(EconParms econParms, bool isClient)
     {
          EconParms = econParms;
          IsClient = isClient;
     }

     public (int, REASON) DependentConsume(
                int count,
                List<Asset> cost,
                Accounting? goodsSource,
                Accounting? currencySource,
                Accounting? staffingSource,
                string account,
                int staffNeeded)
     {
          if (count == 0) return (0, REASON.NONE);
          return IsClient ?
               FullConsume(count, cost, goodsSource, currencySource, staffingSource, account, staffNeeded) :
               LimitedConsume(count, cost, goodsSource, currencySource, staffingSource, account, staffNeeded);
     }
     private (int, REASON) FullConsume(
             int count,
             List<Asset> cost,
             Accounting? goodsSource,
             Accounting? currencySource,
             Accounting? staffSource,
             string account,
             int staffNeeded)
     {
          while (count > 0)
          {
               List<Asset> goodsCost = ExtractAllButTypeFrom(cost, GOODTYPE.CURRENCY);
               List<Asset> currencyCost = ExtractTypeFrom(cost, GOODTYPE.CURRENCY);
               if (goodsCost.IsEmpty() is false && goodsSource is not null) return (count, REASON.NOGOODSOURCE);
               if (currencyCost.IsEmpty() is false && currencySource is not null) return (count, REASON.NOCURRENCYSOURCE);
               if (staffNeeded > 0 && staffSource is null) return (count, REASON.NOSTAFFSOURCE);
               if ((staffSource?.StaffRemaining ?? 0) < staffNeeded) return (count, REASON.STAFFING);
               goodsSource?.ConsumeGoods(account, goodsCost);
               currencySource?.ConsumeGoods(account, currencyCost);
               staffSource?.ConsumeStaff(staffNeeded);
               count--;
          }
          return (0, REASON.NONE);
     }
     private (int, REASON) LimitedConsume(
                int count,
                List<Asset> cost,
                Accounting? goodsSource,
                Accounting? currencySource,
                Accounting? staffSource,
                string account,
                int staffNeeded)
     {
          while (count > 0)
          {    
               List<Asset> goodsCost = ExtractAllButTypeFrom(cost, GOODTYPE.CURRENCY);
               List<Asset> currencyCost = ExtractTypeFrom(cost, GOODTYPE.CURRENCY);
               if (goodsCost.IsEmpty() is false && goodsSource is not null) return (count, REASON.NOGOODSOURCE);
               if (currencyCost.IsEmpty() is false && currencySource is not null) return (count, REASON.NOCURRENCYSOURCE);
               if (staffNeeded > 0 && staffSource is null) return (count, REASON.NOSTAFFSOURCE);
               
               List<Asset> goods = ExtractAllButTypeFrom(goodsSource?.Final, GOODTYPE.CURRENCY);
               if (goods.IsSufficient(goodsCost) is false) return (count, REASON.GOODS);
               List<Asset> currency = ExtractTypeFrom(currencySource?.Final, GOODTYPE.CURRENCY);
               if (currency.IsSufficient(currencyCost) is false) return (count, REASON.MONEY);
               if ((staffSource?.StaffRemaining ?? 0) < staffNeeded) return (count, REASON.STAFFING);
               goodsSource?.ConsumeGoods(account, goodsCost);
               currencySource?.ConsumeGoods(account, currencyCost);
               staffSource?.ConsumeStaff(staffNeeded);
               count--;
          }
          return (0, REASON.NONE);
     }
     public List<Asset> ExtractTypeFrom(List<Asset>? source, string goodType)
     {
          List<Asset> result = [];
          foreach (Asset asset in source ?? [])
          {
               GoodParm? parm = EconParms.FindGoodParm(asset.Name);
               if (parm?.Type == goodType) result.Add(asset);
          }
          return result;
     }
     public List<Asset> ExtractAllButTypeFrom(List<Asset>? source, string goodType)
     {
          List<Asset> goods = [];
          foreach (Asset asset in source ?? [])
          {
               GoodParm? parm = EconParms.FindGoodParm(asset.Name);
               if (parm?.Type != goodType) goods.Add(asset);
          }
          return goods;
     }
     public static string CreateAjustmentString(int amount, ADJTYPE type, REASON reason)
     {
          string typeString = type switch
          {
               //   ADJTYPE.ACTIVATION => "activation",
               ADJTYPE.OPERATION => "operation",
               ADJTYPE.CONSTRUCTION => "construction",
               _ => "unknown"
          };
          string reasonString = reason switch
          {
               REASON.NONE => "none",
               REASON.STAFFING => "staffing",
               REASON.GOODS => "goods",
               REASON.MONEY => "money",
               REASON.NOGOODSOURCE => "no good source",
               REASON.NOCURRENCYSOURCE => "no currency source",
               REASON.NOSTAFFSOURCE => "no staff source",
               _ => "unknown"
          };
          return $"{typeString.Pluralize(amount)} rescinded due to {reasonString}.";
     }
     public List<Asset> GetDistrictNeed(DistrictMgr districtMgr, List<VillageMgr> myVillagesHere)
     {
          List<Asset> assets = districtMgr.Initial?.DeepCopy() ?? [];
          assets.ConsumeWithoutLimits(districtMgr.FoodMetrics.AllocatedFoodConsumed);
          foreach (VillageMgr villageMgr in myVillagesHere)
          {
               VillageParm? villageParm = EconParms.VillageParms.Find(p => p.Name == villageMgr.VillageType);

               assets.ConsumeWithoutLimits(villageParm?.Activation?.MultiplyBy(villageMgr.Order.Activate) ?? []);
               assets.ConsumeWithoutLimits(villageParm?.Operation?.MultiplyBy(villageMgr.NetActive) ?? []);
               assets.ConsumeWithoutLimits(villageParm?.Construction?.MultiplyBy(villageMgr.Order.Build) ?? []);
          }
          return ExtractAllButTypeFrom(assets, GOODTYPE.CURRENCY).ExtractNegatives();
     }
     public int GetMarketPrice(Asset asset, List<MarketPrice> marketPrices)
     {
          GoodParm? goodParm = EconParms.GoodParms.Find(g => g.Name == asset.Name);
          if (goodParm?.Type == GOODTYPE.CURRENCY) return 1;
          double Price = marketPrices?.Find(m => m.Name == asset.Name)?.Price ?? 0.0;
          return (int)(Price * (1 - EconParms.MarketParms.Commission ?? 0));
          //    MarketPrice? price = MarketPrices.Find(p => p.Name == asset.Name)
     }
}
public enum REASON { NONE, STAFFING, GOODS, MONEY, NOGOODSOURCE, NOCURRENCYSOURCE, NOSTAFFSOURCE }
public record Adjustment(int Amount, ADJTYPE Type, REASON Reason);
public enum ADJTYPE { ACTIVATION, OPERATION, CONSTRUCTION }