using System.Globalization;
using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class NationEndpoints
{
    public static async Task NationResignAsync(NationIdentity identity, BlobService blobService, NationResponse response)
    {
        GameSetup gameSetup = await GameSetup.RetrieveAsync(identity.GameName, blobService);
        GameStatus gameStatus = await GameStatus.RetrieveAsync(identity.GameName, blobService);
        LineupService lineupService = new(gameSetup, [], gameStatus.GameNews, blobService, response);
        await lineupService.HandleNationResignAsync(identity);
        await lineupService.SaveModifiedPlayersAndNations();
    }
}