using Commonwealth.Server.Data;
using Commonwealth.Server.MgrFactory;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class OrdersEndpoints
{
    public static async Task GetOrdersAsync(Nation nation, BlobService blobService, OrdersResponse response)
    {
        string gameName = nation.Identity.GameName;
        int nationCode = nation.Identity.NationCode;

        GameStatus gameStatus = await GameStatus.RetrieveAsync(gameName, blobService);
        gameStatus.ConfirmSameSeason(nation);

        GameSetup gameSetup = await GameSetup.RetrieveAsync(gameName, blobService);
        List<Nation> nations = await GameFactory.GatherNationsAsync(gameName, blobService);
        List<Village> villages = nations.GatherVillages();
        WorldSetup worldSetup = await WorldSetup.RetrieveAsync(gameName, blobService);
        WorldStatus worldStatus = await WorldStatus.RetrieveAsync(gameName, blobService);
        List<DistrictStatus> ownedDistricts = worldStatus.GetOwnedDistricts(nationCode);

        response.MgrPackage = MgrPackageFactory.Create(nation, ownedDistricts, villages, worldSetup);
        response.InfoPackage = InfoPackageFactory.Create(gameSetup, gameStatus, ownedDistricts, worldSetup, nations, nationCode, response.MgrPackage);
    }

}

