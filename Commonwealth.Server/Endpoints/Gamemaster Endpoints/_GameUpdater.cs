using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class GamemasterEndpoints
{
    public static async Task UpdateAsync(GameDTO gameDTO, PlayerProfile requestor, BlobService blobService,
        ResponseBase response)
    {
        string gameName = gameDTO.GameName;
        List<BlobDescriptor> descriptors = [];
        if (gameDTO.GameState == GameState.ToBeRemoved)
        {
            return;
        }
        GameSetup gameSetup = await GameSetup.RetrieveAsync(gameName, blobService);
        gameSetup.ConfirmGamemasterAuthority(requestor);
        if (ProcessGameUpdates() is true) await gameSetup.SaveAsync(blobService);

        GameStatus? gameStatus = await GameStatus.RetrieveIfExistsAsync(gameName, blobService);
        if (gameStatus is not null) descriptors.Add(gameStatus.BlobDescriptor());

        List<LineupDTO> lineupDTOs = gameDTO.LineupDTOs ?? [];
        await LineupFactory.HandleAnyAddedNationsAsync(gameSetup, gameStatus, lineupDTOs, blobService, response);
        await LineupFactory.HandleAnyRemovedNationsAsync(gameSetup, lineupDTOs, descriptors, blobService, response);
        await LineupFactory.HandlePlayerChanges(gameSetup, gameStatus, lineupDTOs, descriptors, blobService);
        bool result = await blobService.SaveGroupAsync(descriptors);
        if (result is true)
        {
            string message = (gameDTO.GameState != GameState.None) ? "updated" : "created";
            response.AddMessage($"Game '{gameName}' {message}'!");
        }
        else response.AddError($"Trouble saving {gameName}!");

        bool ProcessGameUpdates()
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
            return result;
        }

        // async Task<GameSetup> CreateGameAsync()
        // {
        //     string gameName = Util.TitleCase(gameDTO.GameName);
        //     if (await GameSetup.GameExists(gameName, blobService)) gameName = await FindUniqueGameName(gameName, blobService);

        //     InitParms initParms = await InitParms.Load(gameDTO.InitFileName, blobService);
        //     EconParms econParms = await EconParmsFactory.Load(gameDTO.EconFileName, blobService);
        //     GeographyFile geogParmsFile = await GeographyFile.Load(gameDTO.GeogFileName, blobService);

        //     GameSetup gameSetup = GameSetup.Create(gameDTO, requestor, econParms, geogParmsFile, initParms);
        //     WorldSetup worldSetup = WorldSetup.Create(gameName, geogParmsFile, initParms, econParms);
        //     Player creatorPlayer = await Player.RetrieveAsync(requestor.UserName, blobService);
        //     creatorPlayer.AddAsCreator(gameName);
        //     descriptors.Add(worldSetup.BlobDescriptor());
        //     descriptors.Add(creatorPlayer.BlobDescriptor());
        //     return gameSetup;

        //     async Task<string> FindUniqueGameName(string name, BlobService blobService)
        //     {
        //         bool foundUnique = false;
        //         int attempt = 0;
        //         while (!foundUnique && attempt < 99)
        //         {
        //             string newName = name + attempt.ToString();
        //             if (await GameSetup.GameExists(newName, blobService) is false) return newName;
        //             attempt++;
        //         }
        //         throw new AppException(ExceptionType.Endpoint, EndpointFailType.NameExists, name);
        //     }
        // }
    }
}