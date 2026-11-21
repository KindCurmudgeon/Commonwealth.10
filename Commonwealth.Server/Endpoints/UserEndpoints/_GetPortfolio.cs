using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class UserEndpoints
{
    public static async Task GetPortfolioAsync(this Player player, BlobService blobService, PlayerResponse response)
    {
        response.GameSummaries = await player.GatherGameSummaries(blobService, response);
    }

}
