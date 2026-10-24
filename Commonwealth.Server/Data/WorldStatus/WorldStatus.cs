using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;

namespace Commonwealth.Server.Data;

public partial class WorldStatus : IBlobObject
{
     public required string GameName { get; set; }
     public required List<DistrictStatus> Districts { get; set; }
     [JsonConstructor] public WorldStatus() { }
     
     [SetsRequiredMembers] public WorldStatus(WorldSetup worldSetup, List<Nation> nations, InitParms initParms, EconParms econParms)
     {
          GameName = worldSetup.GameName;
          Districts = [];
          foreach (DistrictSetup setup in worldSetup.Districts)
          {
               Districts.Add(new DistrictStatus(setup, initParms, econParms));
          }
          foreach (Nation nation in nations)
          {
               DistrictStatus status = GetDistrict(nation.HomeDistrict);
               status.Owner = nation.Identity.NationCode;
          }
     }
}




