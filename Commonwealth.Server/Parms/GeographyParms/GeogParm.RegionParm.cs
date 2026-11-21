using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Commonwealth.Server.Parameters;

public class Region
{
    public required string PrimaryName { get; set; }
    public required string PossessiveName { get; set; }
    public string? Color { get; set; }
    [JsonConstructor] public Region() { }
    public static Region? Create(RegionFile regionFile)
    {
        if (regionFile.PrimaryName is null) return null;
        return new Region()
        {
            PrimaryName = regionFile.PrimaryName,
            PossessiveName = regionFile.PossessiveName ?? regionFile.PrimaryName,
            Color = regionFile.Color ?? "Black"
        };
    }
}
public class RegionFile
{
    public string? PrimaryName { get; set; }
    public string? PossessiveName { get; set; }
    public string? Color { get; set; }
    [JsonConstructor] public RegionFile() { }
}