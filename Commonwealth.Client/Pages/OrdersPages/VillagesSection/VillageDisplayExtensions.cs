using System.Text;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Client.Pages;
public static class VillageDisplayExtensions
{
    public static string Summary(this VillageMgr villageMgr, string? owner = null)
    {
        VillageOrder orders = villageMgr.Order;
        string countString = villageMgr.Count == 0 ? "No" : villageMgr.Count.ToString();
        StringBuilder builder = new();
        builder.Append($"{countString} {owner} {villageMgr.VillageType} ");
        builder.Append((villageMgr.Count == 1) ? "Village" : "Villages");
        if (villageMgr.Count != villageMgr.Active) builder.Append($" ({villageMgr.Active} Active)");
        builder.Append("; ");
        return builder.ToString();
    }
    public static string? Activity(this VillageMgr villageMgr)
    {
        VillageOrder orders = villageMgr.Order;
        if (orders.Build > 0) return $"\u21D2 {villageMgr.Count + orders.Build}";
        if (orders.Activate > 0 && villageMgr.Active + orders.Activate == villageMgr.Count) return $"\u21D2 All Active";
        if (orders.Activate > 0) return $"\u21D2 {villageMgr.Active + orders.Activate} Active";
        if (orders.Deactivate > 0) return $"\u21D2 {villageMgr.Active - orders.Deactivate} Active";
        return null;
    }
    public static CellData SummaryCell(this VillageMgr villageMgr)
    {
        VillageOrder villageOrders = villageMgr.Order;
        string contents = "";
        string? activity = Activity();
        if (villageMgr.Count == 0)
        {
            contents = (activity is null) ? "-" : "";
        }
        else
        {
            contents = (villageMgr!.Count == villageMgr.Active) ? villageMgr.Count.ToString() :
            $"{villageMgr.Active}/{villageMgr.Count}";
        }
        return new CellData(contents, Activity(), true);

        string? Activity()
        {
            if (villageOrders.Build > 0) return $"\u21D2{villageMgr.Count + villageOrders.Build}";
            if (villageOrders.Activate > 0)
            {
                if (villageMgr.Active + villageOrders.Activate == villageMgr.Count) return $"\u21D2{villageMgr.Count}";
                return $"\u21D2{villageMgr.Active + villageOrders.Activate}/{villageMgr.Count}";
            }
            if (villageOrders.Deactivate > 0) return $"\u21D2{villageMgr.Active - villageOrders.Deactivate}/{villageMgr.Count}";
            return null;
        }
    }
}
public record CellData(string? Contents, string? Activity = null, bool Click = false);