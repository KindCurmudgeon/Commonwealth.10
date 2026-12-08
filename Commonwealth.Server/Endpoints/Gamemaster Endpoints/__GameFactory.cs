using System.Diagnostics;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.MgrFactory;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.ServerEconomics;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

public static class GameFactory
{
    public static async Task CreateAsync(GameDefn gameDTO, PlayerProfile creator, BlobService blobService, ResponseBase response)
    {
        InitParms initParms = await InitParms.Load(gameDTO.InitFileName, blobService);
        EconParms econParms = await EconParmsFactory.Load(gameDTO.EconFileName, blobService);
        Geography geog = await Geography.Load(gameDTO.GeogFileName, blobService);


        gameDTO.GameName = Util.TitleCase(gameDTO.GameName);
        string gameName = gameDTO.GameName;
        GameSetup gameSetup = GameSetup.Create(gameDTO, creator, econParms);
        await gameSetup.SaveAsync(blobService);
        WorldSetup worldSetup = WorldSetup.Create(gameName, geog, initParms, econParms);
        await worldSetup.SaveAsync(blobService);
        response.AddMessage($"Game '{gameName}' created!");

        LineupService lineupService = new(gameSetup, gameDTO.LineupDTOs, null, blobService, response);
        bool creatorFound = await lineupService.AddCreator(gameDTO.Creator);
        if (creatorFound is false) throw new AppException(ExceptionType.Blob, BlobFailType.NotFound, gameDTO.Creator);
        await lineupService.HandleAnyAdditionsAsync();
        await lineupService.SaveModifiedPlayersAndNations();
    }
    public static async Task UpdateAsync(GameDefn gameDTO, GameSetup gameSetup, BlobService blobService, ResponseBase response)
    {
        bool hasChanges = await UpdateGameSetup(gameDTO, gameSetup, blobService);
        GameStatus? gameStatus = await GameStatus.TryRetrieveAsync(gameSetup.GameName, blobService);
        LineupService lineupService = new(gameSetup, gameDTO.LineupDTOs, gameStatus?.GameNews, blobService, response);
        await lineupService.UpdateLineup(gameSetup, gameStatus, gameDTO.LineupDTOs, blobService, response);
        response.AddMessage($"Game '{gameSetup.GameName}' updated");
    }
    private static async Task<bool> UpdateGameSetup(GameDefn gameDTO, GameSetup gameSetup, BlobService blobService)
    {
        bool result = false;
        if (gameSetup.GameState != GameState.None || gameSetup.GameState != GameState.Completed)
        {
            if (gameDTO.OrdersPeriodDays != gameSetup.OrdersPeriodDays)
            {
                gameSetup.OrdersPeriodDays = gameDTO.OrdersPeriodDays!;
                result = true;
            }
        }

        if (result) await gameSetup.SaveAsync(blobService);
        return result;
    }
    public static async Task Remove(GameSetup gameSetup, BlobService blobService)
    {
        await GameFactory.RemoveGameFromAllParticipants(gameSetup, blobService);
        await blobService.RemoveWithPrefix(Folders.Games, gameSetup.GameName, gameSetup.GameName);
    }
    public static async Task RemoveGameFromAllParticipants(GameSetup gameSetup, BlobService blobService)
    {
        List<Nation> nations = await GatherNationsAsync(gameSetup.GameName, blobService);
        List<string> playerNames = new() { gameSetup.Creator };
        foreach (Nation nation in nations) playerNames.AddIfNotDuplicate(nation.PlayerName);
        foreach (string gm in gameSetup.Gamemasters) playerNames.AddIfNotDuplicate(gm);

        foreach (string playerName in playerNames)
        {
            Player player = await Player.RetrieveAsync(playerName, blobService);
            player.RemoveGameRegardless(gameSetup.GameName);
            await player.SaveAsync(blobService);
        }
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
    public static async Task<List<string>> GatherUnclaimedDistictsAsync(string gameName, BlobService blobService)
    {
        WorldSetup worldSetup = await WorldSetup.RetrieveAsync(gameName, blobService);
        List<Nation> nations = await GameFactory.GatherNationsAsync(gameName, blobService);
        return GatherUnclaimedDistricts(worldSetup, nations);
    }
    public static List<string> GatherUnclaimedDistricts(WorldSetup worldSetup, List<Nation> nations)
    {
           List<string> districtNames = worldSetup.GatherDistrictNames(); 
                   foreach (Nation nation in nations)
        {
            if (nation.HomeDistrict is not null) districtNames.Remove(nation.HomeDistrict);
        }
        return districtNames;   
    }

    public static List<NationNaming> AssembleNationNamings(this List<Nation> nations)
    {
         return nations.Select(n => n.Naming).ToList();
    }


}