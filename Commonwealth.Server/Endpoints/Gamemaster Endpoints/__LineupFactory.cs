using Azure;
using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public class LineupService
{
    readonly string GameName;
    readonly List<LineupDTO> LineupDTOs = [];
    readonly List<Player> ModifiedPlayers = [];
    readonly List<Nation> ModifiedNations = [];
    readonly GameState GameState;
    readonly Report? GameNews;
    readonly BlobService BlobService;
    readonly ResponseBase Response;
    public LineupService(GameSetup gameSetup, List<LineupDTO> lineupDTOs, Report? gameNews, BlobService blobService, ResponseBase response)
    {
        GameName = gameSetup.GameName;
        GameState = gameSetup.GameState;
        LineupDTOs = lineupDTOs;
        GameNews = gameNews;
        BlobService = blobService;
        Response = response;
    }
    public async Task UpdateLineup(
        GameSetup gameSetup,
        GameStatus? gameStatus,
        List<LineupDTO> lineupDTOs,
        BlobService blobService,
        ResponseBase response)
    {
        await HandleAnyAdditionsAsync();
        await HandleAnyResignsAsync();
        await HandleAnyReplacementsAsync();
    }

    public async Task<bool> AddCreator(string creatorId)
    {
        Player? player = await TryGetPlayer(creatorId);
        if (player is null) return false;
        player.AddAsCreator(GameName);
        return true;
    }
    public async Task HandleAnyAdditionsAsync()
    {
        List<int> activeCodes = await GatherActiveCodes();

        List<LineupDTO> addedLineups = LineupDTOs.Where(l => l.LineupState == LineupState.Added).ToList();
        foreach (LineupDTO dto in addedLineups)
        {
            Player? player = await TryGetPlayer(dto.PlayerName);
            if (player is null) continue;
            int code = FindUnusedNationCode();
            Nation nation = Nation.Create(GameName, code, player.UserName);
            if (dto.HomeDistrict is not null) nation.UpdateHomeDistrict(dto.HomeDistrict);
            player.AddAsNation(GameName, nation.Identity.NationCode);
            ModifiedNations.Add(nation);
            GameNews?.AddTextEntry($"New Nation awaiting {player.UserName}");
        }

        async Task<List<int>> GatherActiveCodes()
        {
            List<int> codes = [];
            List<Nation> existingNations = await GameFactory.GatherNationsAsync(GameName, BlobService);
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

    public async Task HandleAnyReplacementsAsync()
    {
        List<LineupDTO> replacementLineups = LineupDTOs.Where(l => l.LineupState == LineupState.Replace).ToList();
        foreach (LineupDTO lineupDTO in replacementLineups)
        {
            if (lineupDTO.NewPlayer is null || lineupDTO.Identity is null) continue;
            try
            {
                Player? newPlayer = await TryGetPlayer(lineupDTO.NewPlayer);
                if (newPlayer is null) continue;
                Nation? nation = await TryGetNation(lineupDTO.Identity);
                if (nation is null) continue;
                Player? oldPlayer = await TryGetPlayer(nation.PlayerName);

                oldPlayer?.RemoveAsNation(lineupDTO.Identity);
                newPlayer.AddAsNation(GameName, lineupDTO.Identity.NationCode);
                nation.PlayerName = newPlayer.UserName;
                nation.LineupState = LineupState.Invited;
                nation.OrdersState = OrdersState.Resigned;
                GameNews?.AddTextEntry($"Player for '{nation.Naming}' changed from '{nation.PlayerName}' to '{newPlayer.UserName}'.");
            }
            catch { continue; }
        }
        // {
        //     if (lineupDTO.NewPlayer is null || lineupDTO.Identity is null) continue;
        //     try
        //     {
        //         Player? newPlayer = await TryGetPlayer(lineupDTO.NewPlayer);
        //         if (newPlayer is null) continue;
        //         Nation? nation = await TryGetNation(lineupDTO.Identity);
        //         if (nation is null) continue;
        //         Player? oldPlayer = await TryGetPlayer(nation.PlayerName);

        //         oldPlayer?.RemoveAsNation(lineupDTO.Identity);
        //         newPlayer.AddAsNation(GameName, lineupDTO.Identity.NationCode);
        //         nation.PlayerName = newPlayer.UserName;
        //         nation.LineupState = LineupState.Invited;
        //         GameNews?.AddTextEntry($"Player for '{nation.Naming}' changed from '{nation.PlayerName}' to '{newPlayer.UserName}'.");
        //     }
        //     catch { continue; }
        // }
    }

    public async Task HandleAnyResignsAsync()
    {
        List<LineupDTO> resigningDTOs = LineupDTOs.Where(l => l.LineupState == LineupState.Resign).ToList();
        foreach (LineupDTO lineupDTO in resigningDTOs)
        {
            await HandleNationResignAsync(lineupDTO.Identity);
        }
    }
    public async Task HandleNationResignAsync(NationIdentity? identity)
    {
        if (identity is null) return;
        Nation? nation = await TryGetNation(identity);
        if (nation is null) return;
        if (GameState == GameState.Created)
        {
            Player? player = await TryGetPlayer(nation.PlayerName);
            player?.RemoveAsNation(nation.Identity);
            nation.OrdersState = OrdersState.Remove;
        }
        if (GameState == GameState.Activated)
        {
            nation?.OrdersState = OrdersState.Resigned;
            Response.AddMessage($"Nation '{nation?.Naming.Name}' is in Anarchy!");
        }
    }

    private async Task<Player?> TryGetPlayer(string playerName)
    {
        Player? player = ModifiedPlayers.Find(p => p.UserName == playerName);
        if (player is null)
        {
            player = await Player.TryRetrieveAsync(playerName, BlobService);
            if (player is null) Response.AddMessage($"Player '{playerName}' not found.");
            else ModifiedPlayers.Add(player);
        }
        return player;
    }
    private async Task<Nation?> TryGetNation(NationIdentity identity)
    {
        Nation? nation = ModifiedNations.Find(n => n.Identity.NationCode == identity.NationCode);
        if (nation is null)
        {
            nation = await Nation.TryRetrieveAsync(identity, BlobService);
            if (nation is null) Response.AddMessage($"Nation '{identity.NationCode}' not found.");
            else ModifiedNations.Add(nation);
        }
        return nation;
    }
    public async Task<bool> SaveModifiedPlayersAndNations()
    {
        bool isSuccess = true;
        foreach (Player player in ModifiedPlayers)
        {
            try
            {
                await player.SaveAsync(BlobService);
            }
            catch
            {
                Response.AddMessage($"Failed to save player '{player.UserName}'");
                isSuccess = false;
            }
        }
        foreach (Nation nation in ModifiedNations)
        {
            if (nation.OrdersState == OrdersState.Remove)
            {
                await Nation.RemoveAsync(nation.Identity, BlobService);
                continue;
            }
            try
            {
                await nation.SaveAsync(BlobService);
            }
            catch
            {
                Response.AddMessage($"Failed to save Nation #{nation.Identity.NationCode} for '{nation.PlayerName}'");
                isSuccess = false;
            }
        }
        return isSuccess;
    }
}

