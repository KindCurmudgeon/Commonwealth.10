
using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class OrdersEndpoints
{
    public static async Task UpdateOrdersAsync(OrdersRequest request, Nation nation, BlobService blobService, OrdersResponse response)
    {
        string gameName = nation.Identity.GameName;
        int nationCode = nation.Identity.NationCode;
        GameSetup gameSetup = await GameSetup.RetrieveAsync(gameName, blobService);
        GameStatus gameStatus = await GameStatus.RetrieveAsync(gameName, blobService);
        gameStatus.ConfirmSameSeason(nation);
        UpdateExpeditionOrders();
        UpdateVillageOrders();
        UpdateDistrictOrders();
        UpdateSpyOrders();
        UpdateTradeOrders();
        nation.OrdersState = request.SubmissionState ?? OrdersState.None;

        await nation.SaveAsync(blobService);
        response.AddMessage(nation.OrdersState == OrdersState.OrdersSubmitted ?
            "Orders Saved & Authorized" : "Orders Saved");
        void UpdateVillageOrders()
        {
            foreach (VillageMgr mgr in request.VillageMgrs ?? [])
            {
                Village? match = nation.Villages?.Find(v => v.Identity.Equals(mgr.Identity));
                if (match is null)
                {
                    (nation.Villages ??= new List<Village>()).Add(new Village(mgr));
                }
                else match.Order = mgr.Order;
            }
        }
        void UpdateDistrictOrders()
        {
            // foreach (DistrictOrder order in request.DistrictOrders ?? [])
            // {
            //     DistrictOrder? match = nation.DistrictOrders?.Find(d => d.Name == order.Name);
            //     if (match is null)
            //     {
            //         (nation.DistrictOrders ?? []).Add(order);
            //     }
            //     else match = order;
            // }
        }
        void UpdateSpyOrders()
        {
            foreach (SpyMgr mgr in request.SpyMgrs ?? [])
            {
                switch (mgr.Order.Status)
                {
                    case SpyState.Added:
                        Spy spy = new Spy(mgr) { Order = mgr.Order };
                        spy.Order.Status = SpyState.Registered;
                        (nation.Spies ??= []).Add(spy);
                        break;
                    default:
                        Spy? spy1 = nation.Spies?.Find(s => s.Id == mgr.Id);
                        spy1?.Order = mgr.Order;
                        break;
                }
            }
        }
        void UpdateTradeOrders()
        {
            foreach (TradeMgr mgr in request.TradeMgrs ?? [])
            {
                Trade? match = nation.Trades?.Find(t => t.Id == mgr.Id);
                if (match is null)
                {
                    (nation.Trades ??= []).Add(new Trade(mgr));
                }
                else match.Order = mgr.Order;
            }
        }
        void UpdateExpeditionOrders()
        {
            foreach (ExpeditionMgr mgr in request.ExpeditionMgrs ?? [])
            {
                Expedition? match = nation.Expeditions.Find(t => t.Order.Id == mgr.Order.Id);
                if (match is null)
                {
                    nation.Expeditions.Add(new Expedition(mgr.Order));
                }
                else match.Order = mgr.Order;
            }
        }
    }
}

