using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.MgrFactory;

public static class VillageMgrFactory
{
     // public static List<VillageMgr> AssembleVillageMgrs(this List<Nation> nations)
     // {
     //      List<VillageMgr> mgrs = [];
     //      foreach (Nation nation in nations)
     //      {
     //           mgrs.AddRange(nation.AssembleVillageMgrs());
     //      }
     //      return mgrs;
     // }
     // public static List<VillageMgr> AssembleVillageMgrs(this List<DistrictStatus> districts)
     // {
     //      List<VillageMgr> villageMgrs = [];
     //      foreach (DistrictStatus status in districts) {
     //      foreach (Village village in nation.Villages ?? [])
     //      {
     //           villageMgrs.Add(village.CreateMgr());
     //      }
     //      }
     //      return villageMgrs;
     // }
     // public static VillageMgr CreateMgr(string villageType)
     // {
     //      return new VillageMgr()
     //      {
     //           VillageType = villageType,
     //           HasChanged = false,
     //           Count = 0,
     //           Active = 0,
     //           Order = new VillageOrder()
     //      };
     // }
}