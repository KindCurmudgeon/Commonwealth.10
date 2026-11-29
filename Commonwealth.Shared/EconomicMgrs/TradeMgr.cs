using Commonwealth.Shared.Common;
using System.Text.Json.Serialization;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class TradeMgr : IOrderMgr<TradeOrder>
{
    public Guid Id { get => Order.Id; }
    public bool HasChanged { get; set; } = false;
    public required TradeOrder Order { get; set; }
    public List<string> Adjustments { get; set; } = [];
    [JsonConstructor] public TradeMgr() {}

    public void ChangeOrder(TradeOrder tradeOrder)
    {
        Order = tradeOrder;
        HasChanged = true;
    }
    // public void HandleTransaction(NationMgr nationMgr, List<NationMgr> nationMgrs, List<DistrictMgr> districtMgrs, List<VillageMgr> villageMgrs, EconMath econMath)
    // {
    //     if (Order is null) return;
    //     if (Order.SendNeededGoods is true)
    //     {
    //         List<VillageMgr> myVillageMgrsHere = villageMgrs.Where(v => v.Identity.District == Order.Receiver?.Name).
    //             Where(v => v.Identity.Owner == Order.SendingNationCode).ToList();
    //         Order.Send =( Order.Receiver as DistrictMgr)?.GetDistrictNeed(accountingService) ?? [];
    //     }
    //     HandleTradeSend(nationMgr);
    //     HandleTradeReceive(nationMgr, nationMgrs, districtMgrs);
    // }
    // private void HandleTradeSend(NationMgr nationMgr)
    // {
    //     bool isSufficient = nationMgr.Final?.IsSufficient(Order.Send) ?? false;
    //     if (isSufficient is true)
    //     {
    //         nationMgr.ConsumeGoods(nameof(Accounting.Trades), Order.Send);
    //     }
    //     else
    //     {
    //         Order.IsNullified = true;
    //         nationMgr.Adjustments?.Add($"Failed to send trade order of {Order.Send?.AssetString()} due to insufficient resources.");
    //     }
    // }
    // private void HandleTradeReceive(Accounting source, List<NationMgr> nationMgrs, List<DistrictMgr> districtMgrs)
    // {
    //     //  if (order?.Receive is null) return;
    //     if (Order.IsNullified == true) return;
    //     Order.Receiver?.AddGoods(nameof(Accounting.Trades), Order.Send);
    //     // Accounting? target = null;
    //     // switch (Order.TradeType)
    //     // {
    //     //     case TRADETYPE.NATION:
    //     //         target = nationMgrs.Find(n => n.NationCode == Order.ReceiverNationCode);
    //     //         target?.AddGoods(nameof(Accounting.Trades), Order.Send);
    //     //         break;
    //     //     case TRADETYPE.DISTRICT:
    //     //         target = districtMgrs.Find(d => d.Name == Order.DistrictName);
    //     //         target?.AddGoods(nameof(Accounting.Trades), Order.Send);
    //     //         break;
    //     //     case TRADETYPE.MARKET:
    //     //         target = source;
    //     //         if (Order.Receive is null) break;
    //     //         target.AddGoods(nameof(Accounting.Trades), new List<Asset>() { Order.Receive });
    //     //         break;
    //     //     default: break;
    //     // }
    // }
}
public class TradeOrder
{
    public Guid Id { get; set; }
    public TRADETYPE TradeType { get; set; }
    public int SendingNationCode { get; set; }
    public IAccountingManager? Receiver {get;set;} 
  //  public int? ReceiverNationCode { get; set; }
  //  public string? ReceiverNationName { get; set; }
  //  public string? DistrictName { get; set; }
    public List<Asset> Send { get; set; } = [];
    public Asset? Receive { get; set; }
    public bool SendNeededGoods { get; set; }
    //   public bool SendNeededVillages { get; set; }
    public bool IsStandingTrade { get; set; }
    public bool IsNullified { get; set; }
    [JsonConstructor] public TradeOrder() { }

    public TradeOrder DeepCopy()
    {
        return new TradeOrder()
        {
            Id = Id,
            SendingNationCode = SendingNationCode,
            TradeType = TradeType,
            Receiver = Receiver,
            // ReceiverNationCode = ReceiverNationCode,
            // ReceiverNationName = ReceiverNationName,
            // DistrictName = DistrictName,
            Send = Send.DeepCopy(),
            SendNeededGoods = SendNeededGoods,
            Receive = Receive?.DeepCopy(),
            IsStandingTrade = IsStandingTrade,
            IsNullified = IsNullified
        };
    }
    public bool IsValidTrade()
    {
        if (string.IsNullOrEmpty(Receiver?.Name)) return false;
        if (SendNeededGoods is false)
        {
            if (Send is null) return false;
        }
        return true;
    }
    private static string Incomplete = "(Incomplete Trade)";
    public string Summary()
    {

        if (IsValidTrade() is false) return Incomplete;

        switch (TradeType)
        {
            case TRADETYPE.DISTRICT:
                string asNeededString = (SendNeededGoods) ? " (as needed)" : "";
                return $"Send {Send?.AssetString()} to {Receiver?.Name}{asNeededString}";
            // case TRADETYPE.NATION:
            //     isValidTrade = ReceiverNationCode is not null;
            //     summary = $"Send {Send?.AssetString()} to {ReceiverNationName ?? "[]"}.";
            //     break;
            // case TRADETYPE.MARKET:
            //     //   Receive!.Amount = updater?.GetMarketTradeReceive(this) ?? 0;
            //     string rcv = Asset.Exists(Receive) ? $"{Receive!.Amount} {Receive.Name}" : "[]";
            //     summary = $"Market Trade: Send {Send?.AssetString()} for {rcv}.";
            //     break;
            default: return Incomplete;
        }
    }
}

public enum TRADETYPE { NONE, DISTRICT, NATION, MARKET }

// public partial class EconomicMgr
// {
//     public void HandleTradeSend(TradeMgr tradeMgr, NationMgr source)
//     {
//         TradeOrder? order = tradeMgr.Order;
//         if (order is null) return;
//         if (order.SendNeededGoods is true)
//         {
//             DistrictMgr? districtMgr = AllDistrictMgrs.Find(d => d.Name == tradeMgr.Order.DistrictName);
//             order.Send = districtMgr?.GetDistrictNeed(AllVillageMgrs, EconParms.VillageParms, EconParms.GoodParms);
//         }
//         bool isSufficient = source.Final?.IsSufficient(order.Send) ?? false;
//         if (isSufficient is true)
//         {
//             source.ConsumeGoods(nameof(EconActivity.Trades), order.Send);
//         }
//         else
//         {
//             order.IsNullified = true;
//             source.Adjustments?.Add($"Failed to send trade order of {order.Send?.AssetString()} due to insufficient resources.");
//         }
//         // (int adjustedCount, REASON reason) = DependentConsume(1, send, source);
//         // if (adjustedCount > 0)
//         // {
//         //     order.IsNullified = true;
//         //     source.Activities?.Add($"Failed to send trade order of {order.Send.Name} to due to insufficient resources.");
//         //     return;
//         // }
//     }

//     public void HandleTradeReceive(TradeMgr mgr, EconActivity source)
//     {
//         TradeOrder? order = mgr.Order;
//         //  if (order?.Receive is null) return;
//         if (order.IsNullified == true) return;
//         EconActivity? target = null;
//         switch (order.TradeType)
//         {
//             case TRADETYPE.NATION:
//                 target = AllNationMgrs.Find(n => n.NationCode == mgr.Order.ReceiverNationCode);
//                 target?.AddGoods(nameof(EconActivity.Trades), order.Send);
//                 break;
//             case TRADETYPE.DISTRICT:
//                 target = AllDistrictMgrs.Find(d => d.Name == mgr.Order.DistrictName);
//                 target?.AddGoods(nameof(EconActivity.Trades), order.Send);
//                 break;
//             case TRADETYPE.MARKET:
//                 target = source;
//                 if (order.Receive is null) break;
//                 target.AddGoods(nameof(EconActivity.Trades), new List<Asset>() { order.Receive });
//                 break;
//             default: break;
//         }
//     }
//     public void SetMarketTradeReceive(TradeOrder order)
//     {
//         if (order.Receive is null) return;
//         double sendPrice = 0;
//         foreach (Asset asset in order.Send ?? [])
//         {
//             double price = GetMarketPrice(asset);
//             sendPrice += price * asset.Amount;
//         }

//         double? receivePrice = MarketPrices?.Find(m => m.Name == order.Receive?.Name)?.Price;
//         if (receivePrice == null || sendPrice == 0) return;
//         double nominalReceiveAmount = sendPrice / (double)receivePrice;
//         double adjustedReceiveAmount = nominalReceiveAmount * (1 - EconParms.MarketParms.Commission ?? 0);
//         order.Receive.Amount = (int)adjustedReceiveAmount;
//     }
// }