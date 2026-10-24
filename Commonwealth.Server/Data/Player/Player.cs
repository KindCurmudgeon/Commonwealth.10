using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Commonwealth.Server.Data;

public partial class Player
{
    public required string UserName { get; set; }
    [JsonInclude]
    private List<string> _games = [];
    [JsonIgnore]
    public IReadOnlyList<string> Games => _games.AsReadOnly();
    public List<string> Friends { get; set; } = [];
    [JsonConstructor] public Player() { }
    [SetsRequiredMembers] public Player(string userName) : this()
    {
        UserName = userName;
    }

}







