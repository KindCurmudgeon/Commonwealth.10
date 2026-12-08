using Commonwealth.Server.Data;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.MgrFactory;

public static class MgrPackageFactory
{
     public static MgrPackage Create(Nation nation, WorldSetup worldSetup, WorldStatus worldStatus, List<Nation> nations)
     {
          return new MgrPackage()
          {
               NationMgr = nation.CreateMgr(),
               DistrictMgrs = AssembleDistrictMgrs(),
          };

          List<DistrictMgr> AssembleDistrictMgrs()
          {
               List<District> districtsOwned = worldStatus.Districts.Where(d => d.Owner == nation.Identity.NationCode).ToList();
               List<DistrictMgr> districtMgrs = [];
               foreach (District status in districtsOwned)
               {
                    DistrictSetup setup = worldSetup.GetDistrict(status.Name);
                    districtMgrs.Add(status.CreateMgr(setup, districtsOwned));
               }
               return districtMgrs;
          }
     }
}