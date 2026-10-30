using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Commonwealth.Server.Data;

public partial class Player
{
    public required string UserName { get; set; }
    [JsonInclude]
    private List<GameParticpation> _games = [];
    [JsonIgnore]
    public IReadOnlyList<GameParticpation> Games => _games.AsReadOnly();
    public List<string> Friends { get; set; } = [];
    [JsonConstructor] public Player() { }
    [SetsRequiredMembers] public Player(string userName) : this()
    {
        UserName = userName;
    }

}
public partial class GameParticpation
{
    public required string GameName {get;set;}
    public bool IsGamemaster {get;set;}
    public bool IsCreator {get;set;}
    public List<int> NationCodes {get;set;} = [];
    [JsonConstructor] public GameParticpation() {}
    [SetsRequiredMembers] public GameParticpation(string gameName) {GameName = gameName;}
}







