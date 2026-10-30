
using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class NationEndpoints
{
    public static async Task GetNationAsync(Nation nation, BlobService blobService, NationResponse response)
    {
        await NationFactory.PopulateNationResponse(nation, blobService, response);
    }
}

