
using System.Data.SqlTypes;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Parameters;

public partial class EconParmsFile : IBlobObject
{
    public const string ParmTypeIndicator = ".econ";
    private static string FullFileName(string rootName) { return rootName + BlobNaming.Json; }
    public string BlobPath() { return BlobService.CreateBlobPath(Folders.Parms, null, FullFileName("_Econ")); }
    public static string BlobPath(string baseFileName)
    {
        return BlobService.CreateBlobPath(Folders.Parms, null, FullFileName(baseFileName));
    }

    // private string BlobPath() { return BlobService.CreateBlobPath(Folders.Parms, null, ParmFileInfo.FileName()); }
    // private static string BlobPath(string rootName) { return BlobService.CreateBlobPath(Folders.Parms, null, ParmFileInfo.FileName(rootName, ParmFileType.Econ)); }
    public BlobDescriptor BlobDescriptor() { return new BlobDescriptor(BlobPath(), this); }
    public void Validate()
    {

    }
    public Task SaveAsync(BlobService blobService)
    {
        BlobDescriptor descriptor = new(BlobPath(), this);
        return blobService.SaveAsync(descriptor);
    }
    public static async Task<EconParmsFile> RetrieveAsync(string baseFileName, BlobService blobService)
    {
        return await blobService.RetrieveAsync<EconParmsFile>(BlobPath(baseFileName));
    }
    public static async Task<EconParmsFile?> RetrieveIfExistsAsync(string? baseFileName, BlobService blobService)
    {
        if (baseFileName is null) return null;
        try
        {
            return await RetrieveAsync(baseFileName, blobService);
        }
        catch { return null; }
    }
}