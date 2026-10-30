using Azure.Storage.Blobs.Models;
using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

public static class NationFactory
{
    public static async Task PopulateNationResponse(Nation nation, BlobService blobService, NationResponse response)
    {
        string gameName = nation.Identity.GameName;
        GameSetup gameSetup = await GameSetup.RetrieveAsync(gameName, blobService);
        response.Identity = new NationIdentity(gameName, nation.Identity.NationCode);
        response.Naming = nation.Naming;
        response.HomeDistrict = nation.HomeDistrict;
        response.HomeChangeLocked = gameSetup.GameState >= GameState.Activated;
        response.AvailableHomes = (response.HomeChangeLocked == true) ? null : await GatherDistrictOptions(nation, blobService);
    }
    public static async Task<List<string>> GatherDistrictOptions(Nation nation, BlobService blobService)
    {
        List<string> availHomes = [];
        if (nation.HomeDistrict is not null) availHomes.Add(nation.HomeDistrict);
        availHomes.AddRange(await GameFactory.GatherUnclaimedDistictsAsync(nation.Identity.GameName, blobService));
        return availHomes;
    }
    public static async Task UpdateNationAsync(Nation nation, NationRequest request, BlobService blobService, NationResponse response)
    {
        if (request.IsAccepted is not null) { 
            bool isChanged = nation.UpdateAcceptance((bool)request.IsAccepted!); 
            if (isChanged) await nation.SaveAsync(blobService);
            return; 
        }
        bool isUpdated = false;
        GameSetup gameSetup = await GameSetup.RetrieveAsync(nation.Identity!.GameName, blobService);
        if (gameSetup.GameState == GameState.Created) 
        {
            if (nation.UpdateHomeDistrict(request.HomeDistrict)) isUpdated = true;
        }
        if (nation.UpdateNaming(request.Naming)) isUpdated = true;
        if (isUpdated)
        {
            await nation.SaveAsync(blobService);
            response.AddMessage($"Nation '{nation.Naming.Name} has been udpated!");
        }
        else response.AddMessage("No Updates");
    }
}