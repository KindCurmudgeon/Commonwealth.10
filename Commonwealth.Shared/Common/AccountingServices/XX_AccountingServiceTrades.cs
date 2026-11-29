using System.Runtime;
using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;

// public partial class AccountingService
// {
//     public void HandleNationTrades(NationMgr nationMgr)
//     {
//         foreach (TradeMgr tradeMgr in nationMgr.TradeMgrs)
//         {
//             HandleTransaction(tradeMgr, nationMgr);
//         }
//     }
//     public void HandleTransaction(TradeMgr tradeMgr, NationMgr nationMgr)
//     {
//         TradeOrder order = tradeMgr.Order;
//         if (order is null) return;
//         if (order.SendNeededGoods is true)
//         {
//             DistrictMgr? districtMgr = AllDistrictMgrs.Find(d => d.Name == order.DistrictName);
//             order.Send = GetDistrictNeed(districtMgr);
//         }
//         (int tradeAltered, REASON reason) = EconMath.Consume(1,order.Send,0,nationMgr, nameof(Accounting.Trades));
//         if (tradeAltered > 0)
//         {
//             order.IsNullified = true;    
//             nationMgr.Adjustments.Add(CreateAjustmentString(tradeAltered, ADJTYPE.ACTIVATION, reason));
//         }
//         HandleTradeReceive(order, nationMgr);
//     }
//     // private void HandleTradeSend(TradeOrder order, NationMgr nationMgr, EconActivity target)
//     // {
//     //     bool isSufficient = nationMgr.Final?.IsSufficient(order.Send) ?? false;
//     //     if (isSufficient is true)
//     //     {
//     //         nationMgr.ConsumeGoods(nameof(EconActivity.Trades), order.Send);
//     //     }
//     //     else
//     //     {
//     //         Order.IsNullified = true;
//     //         nationMgr.Adjustments?.Add($"Failed to send trade order of {Order.Send?.AssetString()} due to insufficient resources.");
//     //     }
//     // }
//     private void HandleTradeReceive(TradeOrder order, NationMgr nationMgr)
//     {
//         //  if (order?.Receive is null) return;
//         if (order.IsNullified == true) return;
//         Accounting? target = null;
//         switch (order.TradeType)
//         {
//             case TRADETYPE.NATION:
//                 target = AllNationMgrs.Find(n => n.NationCode == order.ReceiverNationCode);
//                 target?.AddGoods(nameof(Accounting.Trades), order.Send);
//                 break;
//             case TRADETYPE.DISTRICT:
//                 target = AllDistrictMgrs.Find(d => d.Name == order.DistrictName);
//                 target?.AddGoods(nameof(Accounting.Trades), order.Send);
//                 break;
//             case TRADETYPE.MARKET:
//                 if (order.Receive is null) break;
//                 nationMgr.AddGoods(nameof(Accounting.Trades), new List<Asset>() { order.Receive });
//                 break;
//             default: break;
//         }
//     }
// }

