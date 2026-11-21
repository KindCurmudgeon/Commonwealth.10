using System.Text.Json.Serialization;

namespace Commonwealth.Server.Parameters;

public partial class DistrictParm
{
    public required string Name { get; set; }
    public string? Region { get; set; }
    public List<string> LandConnections { get; set; } = [];
    public List<string>  SeaConnections { get; set; } = [];
    public List<string>  Features { get; set; } = [];

    [JsonConstructor] public DistrictParm() { }

    public static DistrictParm? Create(DistrictParmFile file)
    {
      if (file.Name is null) return null;
        return new DistrictParm()
        {
            Name = file.Name,
            Region = file.Region ?? "NonAllied",
            LandConnections = file.LandConnections ?? [],
            SeaConnections = file.SeaConnections ?? [],
            Features = file.Features ?? []
        };
    }
}

public class DistrictParmFile
{
    public string? Name { get; set; }
    public string? Region { get; set; }
    public List<string>? LandConnections { get; set; }
    public List<string>?  SeaConnections { get; set; }
    public List<string>? Features { get; set; }
}
