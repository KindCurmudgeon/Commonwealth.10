using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Parameters;

public partial class InitParmsFile 
{
    // public const string ParmTypeIndicator = ".geog";
    private static string FullFileName(string rootName) { return rootName + BlobNaming.Json; }
    public string BlobPath() { 
        return BlobService.CreateBlobPath(Folders.Parms, null, FullFileName("_Init"));
        }
    public static string BlobPath(string filebaseName) 
    {
        return BlobService.CreateBlobPath(Folders.Parms, null, filebaseName+BlobNaming.Json);
    }
    public BlobDescriptor BlobDescriptor() { return new BlobDescriptor(BlobPath(), this); }
    public void Validate()
    {

    }
    public Task SaveAsync(BlobService blobService)
    {
        BlobDescriptor descriptor = new(BlobPath(), this);
        return blobService.SaveAsync(descriptor);
    }
    public static async Task<InitParmsFile> RetrieveAsync(string filebaseName, BlobService blobService)
    {
        return await blobService.RetrieveAsync<InitParmsFile>(BlobPath(filebaseName));
    }
    public static async Task<InitParmsFile?> RetrieveIfExistsAsync(string? filebaseName, BlobService blobService)
    {
        if (filebaseName is null) return null;
        try
        {
            return await RetrieveAsync(filebaseName, blobService);
        }
        catch {return null;}
        
    }
}