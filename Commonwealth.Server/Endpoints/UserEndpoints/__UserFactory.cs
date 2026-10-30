using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

public static class UserFactory
{
    public static async Task<List<GameSummary>> GatherGameSummaries(this Player player, BlobService blobService)
    {
        List<GameSummary> summaries = [];
        foreach (GameParticpation participation in player.Games)
        {
            summaries.AddRange(await GatherGameSummariesForGame(player.UserName, participation, blobService));
        }
        return summaries;
    }

    public static async Task<List<GameSummary>> GatherGameSummariesForGame(string userName, GameParticpation participation, BlobService blobService)
    {
        List<GameSummary> summaries = [];
        GameSetup setup = await GameSetup.RetrieveAsync(participation.GameName, blobService);
        GameStatus? status = await GameStatus.RetrieveIfExistsAsync(participation.GameName, blobService);
        List<Nation>? nations = await GameFactory.GatherNationsAsync(participation.GameName, blobService);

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
    private static GameSummary CreateGameSummary(GameSetup setup, GameStatus? status, string userName, Nation? nation, List<Nation> nations)
    {
        int readyCount = GetAwaitingCount();
        GameSummary dto = new()
        {
            GameName = setup.GameName,
            IsCreator = setup.Creator == userName,
            IsGamemaster = setup.Gamemasters.Contains(userName),
            GameState = setup.GameState,
            NationsReadyCount = readyCount,
            NationsCount = nations.Count,
            StatusMsg = GetStatusString(),
            GameDate = status?.GameDate?.ToString(),
            TimedOut = status?.OrdersDueDate < DateTime.UtcNow,
            NationSummary = GetNationSummary()
        };
        return dto;

        int GetAwaitingCount()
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
                        break;
                }
            }
            return count;
        }
        string GetStatusString()
        {
            if (nations.Count == 0) return "No Player/Nations";
            return setup.GameState switch
            {
                GameState.Created => $"{readyCount} of {nations.Count} Player/Nations have accepted",
                GameState.Activated => $"{readyCount} of {nations.Count} Player/Nations have submitted Orders",
                GameState.Archived => $"[Archived]",
                GameState.Completed => $"[Completed]",
                _ => "Unknown State"
            };
        }
        NationSummaryDTO? GetNationSummary()
        {
            if (nation is null) return null;
            return new NationSummaryDTO()
            {
                Identity = nation.Identity,
                EntryState = nation.LineupState,
                Naming = nation.Naming,
                HomeDistrict = nation.HomeDistrict,
                OrdersState = nation.OrdersState
            };
        }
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
}