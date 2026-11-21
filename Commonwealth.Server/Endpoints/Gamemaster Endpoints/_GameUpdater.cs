using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class GamemasterEndpoints
{
    public static async Task GameUpdaterAsync(GameDefn gameDTO, PlayerProfile requestor, BlobService blobService,
        ResponseBase response)
    {
        string gameName = gameDTO.GameName;
        GameSetup gameSetup = await GameSetup.RetrieveAsync(gameName, blobService);
        gameSetup.ConfirmGamemasterAuthority(requestor);
        if (gameDTO.GameState == GameState.ToBeRemoved)
        {
            gameSetup.ConfirmRemovalAuthority(requestor);
            await GameFactory.Remove(gameSetup, blobService);
            return;
        }

        await GameFactory.UpdateAsync(gameDTO, gameSetup, blobService, response);
    }
}