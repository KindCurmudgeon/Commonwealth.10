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
               List<DistrictStatus> districts = worldStatus.Districts.Where(d => d.Owner == nation.Identity.NationCode).ToList();
               foreach (Village village in nation.Villages)
               {
                    AddIfNew(village.Identity.District);
               }
               foreach (Trade trade in nation.Trades)
               {
                    if (trade.Order.TradeType == TRADETYPE.DISTRICT) AddIfNew(trade.Order.Receiver?.Name);
               }
               List<DistrictMgr> districtMgrs = [];
               foreach (DistrictStatus status in districts)
               {
                    DistrictSetup setup = worldSetup.GetDistrict(status.Name);
                    districtMgrs.Add(DistrictMgrFactory.Create(status, setup, nations));
               }
               return districtMgrs;

               void AddIfNew(string? districtName)
               {
                    DistrictStatus? existing = districts.Find(d => d.Name == districtName);
                    if (existing is null)
                    {
                         districts.Add(worldStatus.GetDistrict(districtName));
                    }
               }
          }
     }
}