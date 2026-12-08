using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;


namespace Commonwealth.Server.Data;

public partial class Village
{
    public Guid Id {get;set;}
    public required string VillageType {get;set;} 
    public required VillageOrder Order { get; set; }
    public int Count { get; set; }
    public int Active { get; set; }
    [JsonConstructor] public Village() { }



}
