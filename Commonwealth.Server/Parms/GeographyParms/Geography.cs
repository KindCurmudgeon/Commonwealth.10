using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;

public class Geography
{
    public List<Region> Regions { get; set; } = [];
    public List<DistrictParm> Districts { get; set; } =[];
    public List<DistrictParm> Seas { get; set; } =[];

    [JsonConstructor] public Geography() { }
    public static async Task<Geography> Load(string? baseFileName, BlobService blobService)
    {
        GeographyFile? file = await GeographyFile.RetrieveIfExistsAsync(baseFileName, blobService);
        // Change this below when/if a Geography Default is developed.  ()
        if (file is null) throw new AppException(ExceptionType.Blob, BlobFailType.NotFound, baseFileName);

        Geography geography = new ();
        foreach (RegionFile regionFile in file?.Regions ?? [])
        {
            geography.Regions.AddIfNotNull(Region.Create(regionFile));
        }
        foreach (DistrictParmFile districtFile in file?.Districts ?? [])
        {
            geography.Districts.AddIfNotNull(DistrictParm.Create(districtFile));
        }
        foreach (DistrictParmFile seaFile in file?.Seas ?? [])
        {
            geography.Seas.AddIfNotNull(DistrictParm.Create(seaFile));
        }

        return geography;
    }
}