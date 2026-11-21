using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Parameters;

public partial class NamingOptions
{
    public required List<string> LeaderTitles { get; set; }
    public required List<NationNameOption> NationNames { get; set; }
    public required List<string> Governments { get; set; } 
    [JsonConstructor] public NamingOptions() { }

    [SetsRequiredMembers]
    public NamingOptions(NamingFile? file)
    {
        LeaderTitles = file?.LeaderTitles ?? Defaults.LeaderTitles;
        NationNames = file?.NationNames ?? Defaults.NationNames;
        Governments = file?.Governments ?? Defaults.Governments;
    }
    // public const string FileRootName = "Naming";

    public static async Task<NamingOptions> Load(string? baseFileName, BlobService blobService)
    {
        NamingFile? file = await NamingFile.RetrieveIfExistsAsync(baseFileName, blobService);
        return new NamingOptions(file);
    }
    private static class Defaults
    {
        public static List<string> LeaderTitles = new List<string>()
            {
                "Regent",
                "Sovereign",
                "Monarch",
                "Chancellor",
                "Herald",
                "Governor"
            };
        public static List<NationNameOption> NationNames = new List<NationNameOption>()
            {
                new NationNameOption("Alpha", "Alphanian"),
                new NationNameOption("Beta", "Betanian"),
                new NationNameOption("Gamma", "Gamanian"),
                new NationNameOption("Delta", "Deltanian"),
                new NationNameOption("Epsilon", "Epsilonian"),
                new NationNameOption("Zeta", "Zetian"),
                new NationNameOption("Eta", "Etian"),
                new NationNameOption("Theta", "Thetian"),
                new NationNameOption("Iota", "Iotian"),
                new NationNameOption("Kappa", "Kappian")
            };
        public static List<string> Governments = new List<string>()
        {
          "Republic",
          "Empire",
          "Kingdom",
          "Federation" 
        };
    };

}
public record NationNameOption(string Name, string Possessive);

public partial class NamingFile : IBlobObject
{
    public List<string>? LeaderTitles { get; set; }
    public List<NationNameOption>? NationNames { get; set; }
    public List<string>? Governments { get; set; }
}


