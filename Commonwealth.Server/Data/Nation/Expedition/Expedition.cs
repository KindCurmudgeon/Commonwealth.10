using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Shared.EconomicMgrs;
using Microsoft.AspNetCore.Http.HttpResults;

public partial class Expedition
{
    public Guid Id {get;set;}
    public string? District {get;set;}
    public int NameCode {get;set;}
    public required ExpeditionOrder Order {get;set;}
    [JsonConstructor] public Expedition(){}

}
