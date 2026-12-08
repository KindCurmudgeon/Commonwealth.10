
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
        WorldStatus worldStatus = await WorldStatus.RetrieveAsync(gameName, blobService);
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
                District? districtStatus = worldStatus.Districts.Find(d=>d.Name == mgr.District);
                if (districtStatus is null) continue;
                Village? match = districtStatus.Villages.Find(v => v.Id == mgr.Id);
                if (match is null) districtStatus.Villages.Add(Village.Create(mgr));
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
                        Spy spy = Spy.Create(mgr);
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
                worldStatus.Districts.Find(d => d.Name == mgr.Host)?.Expeditions.Select(e=>e.Order = mgr.Order);
            }
        }
    }
}

