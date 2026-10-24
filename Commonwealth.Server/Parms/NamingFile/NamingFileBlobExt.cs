

using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Parameters;

public partial class NamingFile : IBlobObject
{
    // public const string ParmTypeIndicator = ".naming";
    private static string FullFileName(string rootName) { return rootName + BlobNaming.Json; }
    private string BlobPath() { return BlobService.CreateBlobPath(Folders.Parms, null, FullFileName("_Naming")); }
    private static string BlobPath(string rootName) { return BlobService.CreateBlobPath(Folders.Parms, null, FullFileName(rootName)); }
    public BlobDescriptor BlobDescriptor() { return new BlobDescriptor(BlobPath(), this); }
    public void Validate() {}
    public Task SaveAsync(BlobService blobService)
    {
        BlobDescriptor descriptor = new(BlobPath(), this);
        return blobService.SaveAsync(descriptor);
    }
    public static async Task<NamingFile?> RetrieveIfExistsAsync(string? baseFileName, BlobService blobService)
    {
        if (baseFileName is null) return null;
        try
        {
            return await blobService.RetrieveAsync<NamingFile>(BlobPath(baseFileName));
        }
        catch { return null;}
    }

}