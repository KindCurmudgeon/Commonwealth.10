using System.Text.Json.Serialization;


namespace Commonwealth.Shared.EndpointDTOs;

public class PlayerRequest : RequestBase
{
    public PlayerRequestType? RequestType { get; set; }
    public List<string>? FriendIds { get; set; }
}
public enum PlayerRequestType { NONE = 0, GetProfile=10, GetPortfolio = 20, GetFriends = 30, AddFriends = 35, RemoveFriends = 39, NewPlayer = 90, RemovePlayer = 99 };

public class PlayerResponse : ResponseBase
{
    public List<GameSummary>? GameSummaries { get; set; }
   // public string? PlayerName { get; set; }
    public PlayerProfile? PlayerProfile {get;set;}
}

public class GameSummary
{
    public required string GameName { get; set; }
    public GameState GameState { get; set; }
    public bool IsGamemaster { get; set; }
    public bool IsCreator { get; set; }
    public bool HasGamemasterPriviledge => IsGamemaster || IsCreator;
    public int NationsReadyCount {get;set;}
    public int NationsCount {get;set;}
    public string? GameDate { get; set; }
    public string? StatusMsg { get; set; }
    public bool? TimedOut { get; set; }
    public NationSummaryDTO? NationSummary { get; set; }
    public bool ArchiveRequestState { get; set; }
}
public record GamemasterOption(string Text,  bool IsDisabled);
public class NationSummaryDTO
{
    public required NationIdentity Identity { get; set; }
    public LineupState EntryState { get; set; }
    public NationNaming? Naming { get; set; }
    public string? HomeDistrict { get; set; }
    public OrdersState OrdersState { get; set; }
}
public partial class PlayerProfile
{
    public required string UserName { get; set; }
    public string? Email { get; set; }
    public string? GivenName { get; set; }
    public string? FamilyName { get; set; }
    public int? AuthorityLevel {get; set;}
    [JsonConstructor] public PlayerProfile() { }

}
public static class RoleLevel
{
    public const int BASE = 0;
    public const int Admin = 50;
    public const int Developer = 100;
}
