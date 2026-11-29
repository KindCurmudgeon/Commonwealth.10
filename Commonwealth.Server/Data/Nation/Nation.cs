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
  public List<Village> Villages { get; set; } = [];
  public List<Spy> Spies { get; set; } = [];
  public List<Trade> Trades { get; set; } = [];
  public List<Expedition> Expeditions {get;set;} = [];
  public List<Asset> GoodsAvailable { get; set; } = [];
  public required int Population { get; set; }
  public Report? NationReport { get; set; }

  [JsonConstructor] public Nation() { }

  [SetsRequiredMembers]
  public Nation(string gameName, int nationCode, string playerName)
  {
    Id = Guid.NewGuid();
    Identity = new NationIdentity(gameName, nationCode);
    PlayerName = playerName;
    SeasonCount = -1;
    Naming = new NationNaming() { NationCode = nationCode };
    LineupState = LineupState.Invited;
    OrdersState = OrdersState.None;
  }

}


