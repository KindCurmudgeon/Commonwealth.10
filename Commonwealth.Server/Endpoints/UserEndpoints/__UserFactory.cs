using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

public static class UserFactory
{
    public static async Task<List<GameNationSummary>> GatherGameSummaries(this Player player, BlobService blobService, ResponseBase response)
    {
        List<GameNationSummary> summaries = [];
        foreach (GameParticpation participation in player.Games)
        {
            summaries.AddRange(await GatherGameSummariesForGame(player.UserName, participation, blobService, response));
        }
        return summaries;
    }

    public static async Task<List<GameNationSummary>> GatherGameSummariesForGame(string userName, GameParticpation participation, BlobService blobService, ResponseBase response)
    {
        List<GameNationSummary> summaries = [];
        GameSetup? setup = await GameSetup.TryRetrieveAsync(participation.GameName, blobService);
        GameStatus? status = await GameStatus.TryRetrieveAsync(participation.GameName, blobService);
        if (setup is null || (setup.GameState > GameState.Created && status is null))
        {
            response.AddWarning($"Trouble retrieving game data for '{participation.GameName}'.");
            summaries.Add(GetErrorSummary(setup, participation.GameName, userName));
            return summaries;
        }
        List<Nation> nations = await GameFactory.GatherNationsAsync(participation.GameName, blobService);

        if (participation.NationCodes.Count == 0)
        {
            summaries.Add(CreateGameSummary(setup, status, userName, null, nations));
        }
        foreach (int nationCode in participation.NationCodes)
        {
            Nation? nation = nations.Find(n => n.Identity.NationCode == nationCode);
            summaries.Add(CreateGameSummary(setup, status, userName, nation, nations));
        }
        return summaries;
    }
    public static GameNationSummary CreateGameSummary(GameSetup setup, GameStatus? status, string userName, Nation? nation, List<Nation> nations)
    {
        int readyCount = GetReadyCount();
        GameNationSummary summary = new()
        {
            GameName = setup.GameName,
            IsCreator = setup.Creator == userName,
            IsGamemaster = setup.Gamemasters.Contains(userName),
            GameState = setup.GameState,
            NationsReadyCount = readyCount,
            NationsCount = nations.Count,
            IsReadyToAdvance = readyCount == nations.Count,
            GameDate = status?.GameDate?.ToString(),
            TimedOut = status?.OrdersDueDate < DateTime.UtcNow,
            NationSummary = CreateNationSummary(nation)
        };
        return summary;

        int GetReadyCount()
        {
            int count = 0;
            foreach (Nation nation in nations)
            {
                switch (setup.GameState)
                {
                    case GameState.Created:
                        if (nation.LineupState == LineupState.Accepted) count++;
                        break;
                    case GameState.Activated:
                        if (nation.OrdersState == OrdersState.OrdersSubmitted) count++;
                        if (nation.OrdersState == OrdersState.Resigned) count++;
                        break;
                }
            }
            return count;
        }
    }
    public static NationSummary? CreateNationSummary(Nation? nation)
    {
        if (nation is null) return null;
        return new NationSummary()
        {
            Identity = nation.Identity,
            PlayerName = nation.PlayerName,
            EntryState = nation.LineupState,
            Naming = nation.Naming,
            HomeDistrict = nation.HomeDistrict,
            OrdersState = nation.OrdersState,
        };
    }

    private static string GetStatusMsg(this List<Nation> nations, GameState gameState)
    {
        if (nations.Count == 0) return "No Player/Nations";
        int count = 0;
        foreach (Nation nation in nations)
        {
            switch (gameState)
            {
                case GameState.Created:
                    if (nation.LineupState == LineupState.Accepted) count++;
                    break;
                case GameState.Activated:
                    if (nation.OrdersState == OrdersState.OrdersSubmitted) count++;
                    break;
            }
        }

        return gameState switch
        {
            GameState.Created => $"{count} of {nations.Count} Player/Nations have accepted",
            GameState.Activated => $"{count} of {nations.Count} Player/Nations have submitted Orders",
            GameState.Archived => $"[Archived]",
            GameState.Completed => $"[Completed]",
            _ => "Unknown State"
        };
    }
    public static GameNationSummary GetErrorSummary(GameSetup? setup, string gameName, string userName)
    {
        return new GameNationSummary()
        {
            GameName = gameName,
            IsCreator = setup?.Creator == userName,
            IsGamemaster = setup?.Gamemasters.Contains(userName) ?? false,
            GameState = GameState.Error,
            NationsReadyCount = 0,
            NationsCount = 0,
            GameDate = null,
            TimedOut = null,
            NationSummary = null
        };
    }
}