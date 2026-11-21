using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class GamemasterEndpoints
{
    public static async Task GetGameAsync(string gameName, PlayerProfile requestor,
            BlobService blobService, GamemasterResponse response)
    {
        GameSetup gameSetup = await GameSetup.RetrieveAsync(gameName, blobService);
        List<Nation> nations = await GameFactory.GatherNationsAsync(gameName, blobService);
        gameSetup.ConfirmGameVisibilityAuthority(requestor, nations);
        response.GameDefn = DTOFactory.CreateGameDTO(requestor, gameSetup, nations);
    }
}



