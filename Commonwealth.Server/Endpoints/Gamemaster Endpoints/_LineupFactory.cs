using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static class LineupFactory
{

    public static async Task HandlePlayerChanges(
        GameSetup setup,
        GameStatus? status,
        List<LineupDTO>? lineupDTOs,
        List<BlobDescriptor> descriptors,
        BlobService blobService)
    {
        if (lineupDTOs is null) return;
        foreach (LineupDTO dto in lineupDTOs.Where(r => r.OrdersState == OrdersState.Replaced))
        {
            if (dto.NewPlayer is null || dto.Identity is null) continue;
            // try
            // {
            //     Player newUser = await descriptors.RetrieveIfNotFoundAsync<Data.UserIdentity>(Data.UserIdentity.BlobPath(dto.NewUser), blobService);
            //     Nation nation = await descriptors.RetrieveIfNotFoundAsync<Nation>(Nation.BlobPath(dto.Identity!), blobService);  //new NationIdentity { GameName = dto.Identity!.GameName, NationCode = nationCode }, blobService);
            //     Data.UserIdentity oldUser = await descriptors.RetrieveIfNotFoundAsync<Data.UserIdentity>(Data.UserIdentity.BlobPath(nation.UserName), blobService);

            //     // GameRole gameRole = new GameRole(dto.Identity!.GameName, GameRoleType.Nation, dto.Identity.NationCode);
            //     oldUser.NationIdentities.RemoveAll(i => i.IsSameAs(dto.Identity));
            //     newUser.NationIdentities.Add(dto.Identity);
            //     nation.UserName = newUser.UserName;
            //     nation.LineupState = LineupState.Invited;
            //     game.GameNews?.AddTextEntry($"Player for '{nation.Naming}' changed from '{oldUser.UserName}' to '{newUser.UserName}'.");
            // }
            // catch { continue; }
            // LineupItem? item = roster.Lineup.Find(l => l.NationIdentity == dto.NationIdentity);
            // if (item is null) continue;
            // item.PlayerId = (Guid)dto.PlayerIdentity?.Id!;
            // fileUpdates.Roster = roster;
            // hasChanges = true;
        }
    }

    public static async Task HandleAnyAddedNationsAsync(
        GameSetup gameSetup,
        GameStatus? gameStatus,
        List<LineupDTO>? lineupDTOs,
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
        }

        foreach (LineupDTO dto in lineupDTOs?.Where(l => l.LineupState == LineupState.Added) ?? [])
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
            if (dto.HomeDistrict is not null) nation.HomeDistrict = dto.HomeDistrict;
            await nation.SaveAsync(blobService);
            player.AddAsNation(gameSetup.GameName);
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
    public static async Task HandleAnyRemovedNationsAsync(GameSetup gameSetup, List<LineupDTO>? lineupDTOs, List<BlobDescriptor> descriptors, BlobService blobService, ResponseBase response)
    {
        List<LineupDTO> removals = lineupDTOs!.Where(r => r.OrdersState == OrdersState.Remove).ToList();
        if (removals.Count == 0) return;
        List<Nation> nations = await GameFactory.GatherNationsAsync(gameSetup.GameName, blobService);
        foreach (LineupDTO lineupDTO in removals)
        {
            if (lineupDTO.Identity is null) continue;
            NationIdentity identity = lineupDTO.Identity;
            //    GameRole gameRole = new GameRole(game.Name, GameRoleType.Nation, identity.NationCode);
            if (gameSetup.GameState == GameState.Created)
            {
                Player user = await descriptors.AddIfNotDuplicateAsync<Player>(Player.BlobPath(lineupDTO.PlayerName), blobService);
                user?.RemoveAsNation(gameSetup, nations);
                nations.RemoveAll(n => n.Identity.NationCode == identity.NationCode);
                descriptors.Add(Nation.BlobDescriptorRemove(identity));
                response.AddMessage($"Nation '{identity.GameName}:{identity.NationCode}' removed.");
                return;
            }
            if (gameSetup.GameState == GameState.Activated)
            {
                Nation nation = await descriptors.AddIfNotDuplicateAsync<Nation>(Nation.BlobPath(identity), blobService);
                //   nation.LineupState = LineupState.ToBeRemoved;
                nation.OrdersState = OrdersState.Remove;
                response.AddMessage($"Nation '{nation.Naming.Name}' marked for removal.");
            }
        }
    }
}

