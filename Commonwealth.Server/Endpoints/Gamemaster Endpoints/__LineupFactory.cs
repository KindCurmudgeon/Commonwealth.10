using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static class LineupFactory
{

    public static async Task UpdateLineup(
        GameSetup gameSetup,
        GameStatus? gameStatus,
        List<LineupDTO> lineupDTOs,
        BlobService blobService,
        ResponseBase response)
    {
        await HandleAnyAddedNationsAsync(gameSetup, gameStatus, lineupDTOs, blobService, response);
        await HandleAnyRemovedNationsAsync(lineupDTOs, gameSetup.GameState, blobService, response);
        await HandlePlayerChanges(gameSetup, gameStatus, lineupDTOs, blobService);
    }

    public static async Task HandlePlayerChanges(
        GameSetup setup,
        GameStatus? status,
        List<LineupDTO> lineupDTOs,
        BlobService blobService)
    {
        if (lineupDTOs is null) return;
        foreach (LineupDTO dto in lineupDTOs.Where(r => r.OrdersState == OrdersState.Replaced))
        {
            if (dto.NewPlayer is null || dto.Identity is null) continue;
            try
            {
                Player newPlayer = await Player.RetrieveAsync(dto.NewPlayer, blobService);
                Nation nation = await Nation.RetrieveAsync(dto.Identity, blobService);
                Player oldPlayer = await Player.RetrieveAsync(nation.PlayerName, blobService);

                // GameRole gameRole = new GameRole(dto.Identity!.GameName, GameRoleType.Nation, dto.Identity.NationCode);
                oldPlayer.RemoveAsNation(dto.Identity);
                newPlayer.AddAsNation(setup.GameName, dto.Identity.NationCode);
                nation.PlayerName = newPlayer.UserName;
                nation.LineupState = LineupState.Invited;
                status?.GameNews?.AddTextEntry($"Player for '{nation.Naming}' changed from '{oldPlayer.UserName}' to '{newPlayer.UserName}'.");
            }
            catch { continue; }
        }
    }

    public static async Task HandleAnyAddedNationsAsync(
        GameSetup gameSetup,
        GameStatus? gameStatus,
        List<LineupDTO> lineupDTOs,
        BlobService blobService,
        ResponseBase response,
        bool addCreator = false)
    {
        List<int> activeCodes = await GatherActiveCodes();
        List<Player> players = [];
        if (addCreator is true)
        {
            Player creator = await Player.RetrieveAsync(gameSetup.Creator, blobService);
            creator.AddAsCreator(gameSetup.GameName);
            players.Add(creator);
        }

        foreach (LineupDTO dto in lineupDTOs.Where(l => l.LineupState == LineupState.Added))
        {
            Player? player = players.Find(p => p.UserName == dto.PlayerName);
            if (player is null)
            {
                player = await Player.TryRetrieveAsync(dto.PlayerName, blobService);
                if (player is null)
                {
                    response.AddMessage($"{dto.PlayerName} not found.");
                    return;
                }
                players.Add(player);
            }
            int code = FindUnusedNationCode();
            Nation nation = new Nation(gameSetup.GameName, code, player.UserName);
            if (dto.HomeDistrict is not null) nation.UpdateHomeDistrict(dto.HomeDistrict);
            await nation.SaveAsync(blobService);
            player.AddAsNation(gameSetup.GameName, nation.Identity.NationCode);
            activeCodes.Add(code);
            string message = $"New Nation Added for {player.UserName}";
            response.AddMessage(message);
            gameStatus?.GameNews?.AddTextEntry(message);
        }
        foreach (Player player in players)
        {
            await player.SaveAsync(blobService);
        }

        async Task<List<int>> GatherActiveCodes()
        {
            List<int> codes = [];
            List<Nation> existingNations = await GameFactory.GatherNationsAsync(gameSetup.GameName, blobService);
            foreach (Nation nation in existingNations) codes.Add(nation.Identity.NationCode);
            return codes;
        }

        int FindUnusedNationCode()
        {
            int index = 0;
            int found = -1;
            do
            {
                index += 10;
                found = activeCodes.FindIndex(c => c == index);
            } while (found >= 0);
            activeCodes.Add(index);
            return index;
        }
    }
    // public static async Task HandleAnyRemovedNationsAsync(GameSetup gameSetup, List<LineupDTO> lineupDTOs, BlobService blobService, ResponseBase response)
    // {
    //     List<LineupDTO> removals = lineupDTOs.Where(r => r.OrdersState == OrdersState.Remove).ToList();
    //     if (removals.Count == 0) return;
    //     List<Nation> nations = await GameFactory.GatherNationsAsync(gameSetup.GameName, blobService);
    //     foreach (LineupDTO lineupDTO in removals)
    //     {
    //         if (lineupDTO.Identity is null) continue;
    //         Nation? nation = nations.Find(n => n.Identity.NationCode == lineupDTO.Identity.NationCode);
    //         if (nation is null) continue;
    //         if (gameSetup.GameState == GameState.Created)
    //         {
    //             Player? player = await Player.RetrieveAsync(lineupDTO.PlayerName, blobService);
    //             await blobService.RemoveJsonAsync(player.BlobPath());
    //             player.RemoveAsNation(gameSetup.GameName, lineupDTO.Identity.NationCode);
    //             await player.SaveAsync(blobService);
    //         }
    //         if (gameSetup.GameState == GameState.Activated)
    //         {
    //             nation.OrdersState = OrdersState.Remove;
    //             await nation.SaveAsync(blobService);
    //         }
    //         response.AddMessage($"Nation '{nation.Naming.Name}' marked for removal.");
    //     }
    // }

    public static async Task HandleAnyRemovedNationsAsync(List<LineupDTO> lineupDTOs, GameState gameState, BlobService blobService, ResponseBase response)
    {
        //      List<Nation> nations = await GameFactory.GatherNationsAsync(gameSetup.GameName, blobService);
        foreach (LineupDTO lineupDTO in lineupDTOs)
        {
            if (lineupDTO.Identity is null) continue;
            await HandleRemoveNation(lineupDTO.Identity, gameState, blobService, response);
        }
    }
    public static async Task HandleRemoveNation(NationIdentity identity, GameState gameState, BlobService blobService, ResponseBase response)
    {
        Nation? nation = await Nation.RetrieveAsync(identity, blobService);
        if (gameState == GameState.Created)
        {
            await RemoveNationAsync(nation, blobService, response);
        }
        if (gameState == GameState.Activated)
        {
            nation.OrdersState = OrdersState.Remove;
            await nation.SaveAsync(blobService);
            response.AddMessage($"Nation '{nation.Naming.Name}' marked for removal.");
        }
    }
    public static async Task RemoveNationAsync(Nation nation, BlobService blobService, ResponseBase response)
    {

        Player? player = await Player.RetrieveAsync(nation.PlayerName, blobService);
        await blobService.RemoveJsonAsync(nation.BlobPath());
        await player.SaveAsync(blobService);
        player.RemoveAsNation(nation.Identity);
        response.AddMessage($"Nation {nation.Naming.Name} removed from {nation.Identity.GameName} & {player.UserName}");
    }
}

