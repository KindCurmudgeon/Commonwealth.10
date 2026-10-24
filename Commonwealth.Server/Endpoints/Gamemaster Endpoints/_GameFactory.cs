using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EndpointDTOs;

public static class GameFactory
{
    public static async Task CreateAsync(GameDTO gameDTO, PlayerProfile creator, BlobService blobService, ResponseBase response)
    {
        InitParms initParms = await InitParms.Load(gameDTO.InitFileName, blobService);
        EconParms econParms = await EconParmsFactory.Load(gameDTO.EconFileName, blobService);
        Geography geog = await Geography.Load(gameDTO.GeogFileName, blobService);

        List<BlobDescriptor> descriptors = [];
        gameDTO.GameName = Util.TitleCase(gameDTO.GameName);
        string gameName =gameDTO.GameName;
        GameSetup gameSetup = GameSetup.Create(gameDTO, creator, econParms);
        await gameSetup.SaveAsync(blobService);
        WorldSetup worldSetup = WorldSetup.Create(gameName, geog, initParms, econParms);
        await gameSetup.SaveAsync(blobService);
        response.AddMessage($"Game '{gameName}' created!");

        await LineupFactory.HandleAnyAddedNationsAsync(gameSetup, null, gameDTO.LineupDTOs, blobService, response, addCreator:true);
    }

   public static async Task Remove(GameSetup gameSetup, BlobService blobService)
    {
        await GameFactory.RemoveGameFromAllParticipants(gameSetup, blobService);
        await blobService.RemoveWithPrefix(Folders.Games, gameSetup.GameName, gameSetup.GameName);
    }
    public static async Task RemoveGameFromAllParticipants(GameSetup gameSetup, BlobService blobService)
    {
        List<BlobDescriptor> descriptors = [];

        List<Nation> nations = await GatherNationsAsync(gameSetup.GameName, blobService);
        List<string> playerNames = nations.Select(n => n.PlayerName).ToList();
        playerNames.AddIfNotDuplicate(gameSetup.Creator);
        foreach (string gm in gameSetup.Gamemasters) playerNames.AddIfNotDuplicate(gm);
        foreach (string playerName in playerNames)
        {
            Player player = await Player.RetrieveAsync(playerName, blobService);
            player.RemoveGame(gameSetup.GameName);
            descriptors.Add(player.BlobDescriptor());
        }
        await blobService.SaveGroupAsync(descriptors);
    }

    public static async Task<List<Nation>> GatherNationsAsync(string gameName, BlobService blobService)
    {
        List<string> fileNames = await blobService.GetFileNamesWithPrefix(Nation.BlobPrefix(gameName));
        List<string> fileErrors = [];
        List<Nation> nations = [];
        foreach (string fileName in fileNames)
        {
            try
            {
                Nation nation = await blobService.RetrieveAsync<Nation>(fileName);
                nations.Add(nation);
            }
            catch { fileErrors.Add($"Error retrieving {fileName}."); }
        }
        if (fileErrors.Count > 0)
        {
            string message = $"Errors found in nation files for game '{gameName}': {string.Join("; ", fileErrors)}";
            throw new AppException(ExceptionType.Blob, BlobFailType.FileContent, message);
        }
        return nations;
    }

}