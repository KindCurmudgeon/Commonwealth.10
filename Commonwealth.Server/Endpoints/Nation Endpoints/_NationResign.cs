using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class NationEndpoints
{
    public static async Task NationResignAsync(NationIdentity identity, BlobService blobService, NationResponse response)
    {
        GameSetup gameSetup = await GameSetup.RetrieveAsync(identity.GameName, blobService);
        await LineupFactory.HandleRemoveNation(identity,gameSetup.GameState, blobService, response);
    }
}