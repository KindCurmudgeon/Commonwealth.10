using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Shared.EconomicMgrs;

public partial class DistrictMgr
{
    public void HandlePopulationConsumption(AccountingService accountingService)
    {
        List<Asset> foodConsumed = FoodMetrics.AllocatedFoodConsumed;
        accountingService.EconMath.Consume(1, foodConsumed, 0, this, nameof(Accounting.Food));
    }
    public List<Asset> GetDistrictNeed(AccountingService accountingService)
    {

        List<Asset> accum = Initial?.DeepCopy() ?? [];
        accum.ConsumeWithoutLimits(FoodMetrics.AllocatedFoodConsumed);
        foreach (VillageMgr villageMgr in VillageMgrs)
        {
            VillageParm? villageParm = accountingService.EconParms.FindVillageParm(villageMgr.Identity.Name);

            accum.ConsumeWithoutLimits(villageParm?.Activation?.MultiplyBy(villageMgr.Order.Activate) ?? []);
            accum.ConsumeWithoutLimits(villageParm?.Operation?.MultiplyBy(villageMgr.NetActive) ?? []);
            accum.ConsumeWithoutLimits(villageParm?.Construction?.MultiplyBy(villageMgr.Order.Build) ?? []);
        }
        return accum.ExtractNegatives();
    }
}