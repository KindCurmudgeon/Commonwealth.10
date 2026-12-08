using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Data;

public partial class Nation : IBlobObject
{
  public int Version { get; set; } = 1;
  public Guid Id { get; set; }
  public required NationIdentity Identity { get; set; }
  public required string PlayerName { get; set; }
  public required NationNaming Naming { get; init; }
 [JsonInclude] public string? HomeDistrict { get; private set; }
  public LineupState LineupState { get; set; }
  public int SeasonCount { get; set; }
  public OrdersState OrdersState { get; set; }
  public List<Spy> Spies { get; set; } = [];
  public List<Trade> Trades { get; set; } = [];
 // public List<Expedition> Expeditions {get;set;} = [];
  public List<Asset> GoodsAvailable { get; set; } = [];
  public int Population { get; set; }
  public Report? NationReport { get; set; }

[JsonConstructor] public Nation() { }
 // [JsonConstructor] public Nation(List<Asset> goodsAvailable, int staffAvailable) : base(goodsAvailable, staffAvailable) { }

}


