using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Shared.Common;

namespace Commonwealth.Server.Data;

public partial class WorldStatus
{
     public List<District> GetOwnedDistricts(int nationCode)
     {
          return Districts.Where(d => d.Owner == nationCode).ToList();
     }
     public District GetDistrict(string? districtName)
     {
          District? district = Districts.Find(d => d.Name == districtName);
          if (district == null) throw new AppException(ExceptionType.Blob, BlobFailType.NotFound, $"District: {districtName ?? "null"}");
          return district;
     }
     public static WorldStatus Create(WorldSetup worldSetup, List<Nation> nations, InitParms initParms, EconParms econParms)
     {
          WorldStatus worldStatus = new WorldStatus()
          {
               GameName = worldSetup.GameName,
               Districts = worldSetup.Districts.Select(d => District.Create(d.Name, initParms, econParms)).ToList(),
          };
          foreach (Nation nation in nations)
          {
               District? district = worldStatus.Districts.Find(d => d.Name == nation.HomeDistrict);
               district?.Owner = nation.Identity.NationCode;
               district?.Expeditions.Add(Expedition.CreateHomeExpedition(nation.HomeDistrict!));
          }
          return worldStatus;
     }
}