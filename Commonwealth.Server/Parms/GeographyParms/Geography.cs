using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;

public class Geography
{
    public required List<RegionFile> Regions { get; set; }
    public required List<DistrictParm> Districts { get; set; }
    public required List<DistrictParm> Seas { get; set; }

    [JsonConstructor] public Geography() { }
    public static async Task<Geography> Load(string? baseFileName, BlobService blobService)
    {
        GeographyFile? file = await GeographyFile.RetrieveIfExistsAsync(baseFileName, blobService);

        // Change this below when/if a Geography Default is developed.  ()
        if (file is null) throw new AppException(ExceptionType.Blob, BlobFailType.NotFound, baseFileName);

        return new Geography(file);
    }

    [SetsRequiredMembers]
    public Geography(GeographyFile? file)
    {
        Regions = file?.Regions ?? [];
        Districts = file?.Districts ?? [];
        Seas = file?.Seas ?? [];
    }
}