
using System.Runtime.InteropServices;
using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Commonwealth.Server.MgrFactory;

// public static class DistrictMgrFactory
// {
//      public static DistrictMgr Create(DistrictStatus status, DistrictSetup setup, List<Nation> nations)
//      {
//           List<VillageMgr> villageMgrsHere = AssembleVillageMgrs(nations,status.Name);
//           return new DistrictMgr(status.Name, status.Goods, status.FoodMetrics, status.StaffAvailable, villageMgrsHere)
//           {
//                Owner = status.Owner,
//                Population = status.Population,
//                AllowedVillages = setup.AllowedVillages,
//                FoodMetrics = status.FoodMetrics,
//                ForeignVillageCount = status.ForeignVillageCount,
//                LastSeasonGoodsReport = status.LastSeasonGoodsReport,
//                LastSeasonVillageReport = status.LastSeasonVillageReport
//           };
//      }
//      public static List<DistrictMgr> AssembleDistrictMgrs(this List<DistrictStatus> source, WorldSetup worldSetup, List<Nation> nations)
//      {
//           List<DistrictMgr> districtMgrs = [];
//           foreach (DistrictStatus status in source)
//           {
//                string districtName = status.Name;
//                DistrictSetup setup = worldSetup.GetDistrict(districtName);
//                DistrictMgr mgr = Create(status, setup, nations);
//                districtMgrs.Add(mgr);
//           }
//           return districtMgrs;
//      }
//      public static List<VillageMgr> AssembleVillageMgrs(List<Nation> nations, string districtName)
//      {
//           List<VillageMgr> villageMgrs = [];
//           foreach (Nation nation in nations)
//           {
//                List<Village> villagesHere = nation.Villages.Where(v=>v.Identity.District == districtName).ToList();
//                foreach (Village village in villagesHere)
//                {
//                     villageMgrs.Add(VillageMgrFactory.CreateMgr(village));
//                }
//           }
//           return villageMgrs;
//      }
//      public static List<DistrictMgr> AssembleExpansionDistrictMgrs(this List<DistrictStatus> sources, List<Village>? villages, List<Trade>? trades)
//      {
//           List<DistrictMgr> expansionDistrictMgrs = [];
//           foreach (DistrictStatus status in sources)
//           {
//                if (AnyInterestsHere(status.Name))
//                {
//                     DistrictMgr districtMgr = new DistrictMgr()
//                     {
//                          Name = status.Name,
//                          FoodMetrics = new FoodMetrics(),
//                     };
//                     expansionDistrictMgrs.Add(districtMgr);
//                }
//           }
//           return expansionDistrictMgrs;

//           bool AnyInterestsHere(string districtName)
//           {
//                int myVillagesHereCount = villages?.Count(v => v.Identity.District == districtName) ?? 0;
//                if (myVillagesHereCount > 0) return true;
//                return trades?.Any(t => t.Order.Receiver?.Name == districtName) ?? false;
//           }
//      }
// }
