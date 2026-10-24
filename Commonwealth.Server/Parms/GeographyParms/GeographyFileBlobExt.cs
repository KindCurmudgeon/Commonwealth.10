
using System.Reflection.Metadata;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Parameters;

public partial class GeographyFile : IBlobObject
{
    // public const string ParmTypeIndicator = ".geog";
    private static string FullFileName(string rootName) { return rootName + BlobNaming.Json; }
    private string BlobPath() { return BlobService.CreateBlobPath(Folders.Parms, null, FullFileName("_Geog")); }
    private static string BlobPath(string baseFileName) { return BlobService.CreateBlobPath(Folders.Parms, null, FullFileName(baseFileName)); }
    public BlobDescriptor BlobDescriptor() { return new BlobDescriptor(BlobPath(), this); }
    public void Validate()
    {

    }
    public Task SaveAsync(BlobService blobService)
    {
        BlobDescriptor descriptor = new(BlobPath(), this);
        return blobService.SaveAsync(descriptor);
    }
    public static async Task<GeographyFile> RetrieveAsync(string baseFileName, BlobService blobService)
    {
        GeographyFile file = await blobService.RetrieveAsync<GeographyFile>(BlobPath(baseFileName));
        return file;
    }
    public static async Task<GeographyFile?> RetrieveIfExistsAsync(string? baseFileName, BlobService blobService)
    {
        if (baseFileName is null) return null;
        try
        {
            return await RetrieveAsync(baseFileName,blobService);
        }
        catch {return null;}
    }
}