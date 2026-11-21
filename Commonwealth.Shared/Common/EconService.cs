using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;


public partial class EconService
{
     public EconParms EconParms {get;set;}
     public IEconMath EconMath {get; set;}
     public List<DistrictMgr> AllDistrictMgrs {get;set;} = [];
     public List<NationMgr> AllNationMgrs {get;set;} = [];


     public EconService(List<NationMgr> nationMgrs, List<DistrictMgr> districtMgrs, IEconMath math, EconParms parms)
     {
          EconMath = math;
          EconParms = parms;
          AllDistrictMgrs = districtMgrs;
          AllNationMgrs = nationMgrs;
     }
     public void GetResults()
     {
          ResetEconomics();
          foreach (NationMgr nationMgr in AllNationMgrs) HandleNationTrades(nationMgr);
          foreach (DistrictMgr districtMgr in AllDistrictMgrs) HandlePopulationConsumption(districtMgr);
          foreach (DistrictMgr districtMgr in AllDistrictMgrs) HandleVillageTransactions(districtMgr);
          foreach (NationMgr nationMgr in AllNationMgrs) HandleNationSpies(nationMgr);
    }
    private void ResetEconomics()
    {
        foreach (NationMgr nationMgr in AllNationMgrs) nationMgr.Reset();
        foreach (DistrictMgr districtMgr in AllDistrictMgrs) districtMgr.Reset();
    }
     
    public List<Asset> GetDistrictNeed(DistrictMgr? districtMgr)
     {
          if (districtMgr is null || districtMgr.VillageMgrs.Count == 0) return [];
          List<Asset> assets = districtMgr.Initial?.DeepCopy() ?? [];
          assets.ConsumeWithoutLimits(districtMgr.FoodMetrics.AllocatedFoodConsumed);
          foreach (VillageMgr villageMgr in districtMgr.VillageMgrs)
          {
               VillageParm? villageParm = EconParms.VillageParms.Find(p => p.Name == villageMgr.Identity.Name);

               assets.ConsumeWithoutLimits(villageParm?.Activation?.MultiplyBy(villageMgr.Order.Activate) ?? []);
               assets.ConsumeWithoutLimits(villageParm?.Operation?.MultiplyBy(villageMgr.NetActive) ?? []);
               assets.ConsumeWithoutLimits(villageParm?.Construction?.MultiplyBy(villageMgr.Order.Build) ?? []);
          }
          return assets.ExtractNegatives();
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
}

