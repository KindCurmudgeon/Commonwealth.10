
using System.Runtime.InteropServices;
using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Commonwealth.Server.MgrFactory;

public static class DistrictMgrFactory
{
     public static DistrictMgr Create(DistrictStatus status, DistrictSetup setup)
     {
          return new DistrictMgr(status.Name, status.Goods, status.StaffAvailable)
          {
               Owner = status.Owner,
               Population = status.Population,
               AllowedVillages = setup.AllowedVillages,
               FoodMetrics = status.FoodMetrics,
               StaffAvailable = status.StaffAvailable,
               ForeignVillageCount = status.ForeignVillageCount,
               LastSeasonGoodsReport = status.LastSeasonGoodsReport,
               LastSeasonVillageReport = status.LastSeasonVillageReport
          };
     }
     public static List<DistrictMgr> AssembleDistrictMgrs(this List<DistrictStatus> source, WorldSetup worldSetup)
     {
          List<DistrictMgr> districtMgrs = [];
          foreach (DistrictStatus status in source)
          {
               string districtName = status.Name;
               DistrictSetup setup = worldSetup.GetDistrict(districtName);
               DistrictMgr mgr = Create(status, setup);
               districtMgrs.Add(mgr);
          }
          return districtMgrs;
     }
     public static List<DistrictMgr> AssembleExpansionDistrictMgrs(this List<DistrictStatus> sources, List<Village>? villages, List<Trade>? trades)
     //     List<DistrictStatus> districtStatus,
     //     List<Village>? allVillages,
     //     int nationCode,
     //     List<Trade>? trades)
     {
          List<DistrictMgr> expansionDistrictMgrs = [];
          foreach (DistrictStatus status in sources)
          {
               if (AnyInterestsHere(status.Name))
               {
                    DistrictMgr districtMgr = new DistrictMgr()
                    {
                         Name = status.Name
                    };
                    expansionDistrictMgrs.Add(districtMgr);
               }
          }
          return expansionDistrictMgrs;

          bool AnyInterestsHere(string districtName)
          {
               int myVillagesHereCount = villages?.Count(v => v.Identity.District == districtName) ?? 0;
               if (myVillagesHereCount > 0) return true;
               return trades?.Any(t => t.Order.DistrictName == districtName) ?? false;
          }
     }
}
