using System.Reflection.Metadata;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.Utilities;


namespace Commonwealth.Shared.EconomicMgrs;


public partial class AccountingService
{
     public required EconParms EconParms { get; set; }
     public required IAccountingMath EconMath { get; set; }
     public List<DistrictMgr> AllDistrictMgrs { get; set; } = [];
     public List<NationMgr> AllNationMgrs { get; set; } = [];
     public AccountingService() { }

     public static AccountingService Create(List<NationMgr> nationMgrs, List<DistrictMgr> districtMgrs, IAccountingMath math, EconParms parms)
     {
          return new AccountingService()
          {
               EconMath = math,
               EconParms = parms,
               AllDistrictMgrs = districtMgrs,
               AllNationMgrs = nationMgrs,
          };
     }


     public void Execute()
     {
          ResetAllAccounting();

          foreach (NationMgr nationMgr in AllNationMgrs) HandleNationTrades(nationMgr);
          foreach (DistrictMgr districtMgr in AllDistrictMgrs) HandlePopulationConsumption(districtMgr);
          foreach (DistrictMgr districtMgr in AllDistrictMgrs) HandleVillageCosts(districtMgr);
          foreach (DistrictMgr districtMgr in AllDistrictMgrs) HandleVillageProduction(districtMgr);
          foreach (NationMgr nationMgr in AllNationMgrs) HandleSpyCosts(nationMgr);
          foreach (DistrictMgr districtMgr in AllDistrictMgrs) HandleExpeditionCosts(districtMgr);

          void HandleNationTrades(NationMgr nationMgr)
          {
               foreach (TradeMgr tradeMgr in nationMgr.TradeMgrs)
               {
                    tradeMgr.HandleTransaction(nationMgr, this);
               }
          }

          void HandlePopulationConsumption(DistrictMgr districtMgr)
          {
               districtMgr.HandlePopulationConsumption(this);
          }

          void HandleVillageCosts(DistrictMgr districtMgr)
          {
               foreach (VillageMgr villageMgr in districtMgr.VillageMgrs)
               {
                    villageMgr.HandleVillageActivations(districtMgr, this);
               }
               foreach (VillageMgr villageMgr in districtMgr.VillageMgrs)
               {
                    villageMgr.HandleVillageOperation(districtMgr, this);
               }
               foreach (VillageMgr villageMgr in districtMgr.VillageMgrs)
               {
                    villageMgr.HandleVillageConstruction(districtMgr, this);
               }
          }

          void HandleVillageProduction(DistrictMgr districtMgr)
          {
               foreach (VillageMgr villageMgr in districtMgr.VillageMgrs)
               {
                    villageMgr.HandleVillageProduction(districtMgr, this);
               }
          }

          void HandleSpyCosts(NationMgr nationMgr)
          {
               foreach (SpyMgr spyMgr in nationMgr.SpyMgrs)
               {
                    spyMgr.HandleSpyCosts(nationMgr, this);
               }
          }
          void HandleExpeditionCosts(DistrictMgr districtMgr)
          {
              foreach (ExpeditionMgr expeditionMgr in districtMgr.ExpeditionMgrs)
               {
                    expeditionMgr.HandleExpeditionCosts(districtMgr,this);
               }
          }
     }
     private void ResetAllAccounting()
     {
          foreach (NationMgr nationMgr in AllNationMgrs) nationMgr.AccountingReset();
          foreach (DistrictMgr districtMgr in AllDistrictMgrs) districtMgr.AccountingReset();
     }

     public List<Asset> GetDistrictNeed(DistrictMgr? districtMgr)
     {
          if (districtMgr is null || districtMgr.VillageMgrs.Count == 0) return [];
          List<Asset> assets = districtMgr.Initial?.DeepCopy() ?? [];
          assets.ConsumeWithoutLimits(districtMgr.FoodMetrics.AllocatedFoodConsumed);
          foreach (VillageMgr villageMgr in districtMgr.VillageMgrs)
          {
               VillageParm? villageParm = EconParms.VillageParms.Find(p => p.Name == villageMgr.VillageType);

               assets.ConsumeWithoutLimits(villageParm?.Activation?.MultiplyBy(villageMgr.Order.Activate) ?? []);
               assets.ConsumeWithoutLimits(villageParm?.Operation?.MultiplyBy(villageMgr.NetActive) ?? []);
               assets.ConsumeWithoutLimits(villageParm?.Construction?.MultiplyBy(villageMgr.Order.Build) ?? []);
          }
          return assets.ExtractNegatives();
     }
     public string AdjustmentMsg(int amount, ADJTYPE type, REASON reason)
     {
          string typeString = type switch
          {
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

