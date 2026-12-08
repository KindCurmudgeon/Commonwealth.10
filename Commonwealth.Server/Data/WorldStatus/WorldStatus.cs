using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;

namespace Commonwealth.Server.Data;

public partial class WorldStatus : IBlobObject
{
     public required string GameName { get; set; }
     public required List<District> Districts { get; set; }
     [JsonConstructor] public WorldStatus() { }
     

}




