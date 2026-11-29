using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.Data;

public partial class Spy: ICreationFactory<Spy, SpyMgr>
{
    public Guid Id { get; set; }
    public int CodeName { get; set; }
    public Report? Report { get; set; }
    public string? District { get; set; }
    public required SpyOrder Order { get; set; }
    [JsonConstructor] public Spy() { }
    
}