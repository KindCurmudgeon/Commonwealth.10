using Commonwealth.Server.Data;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class GamemasterEndpoints
{
    public static async Task GetGameResponseAsync(string gameName, PlayerProfile requestor,
            BlobService blobService, GamemasterResponse response)
    {
        GameSetup gameSetup = await GameSetup.RetrieveAsync(gameName, blobService);
        List<Nation> nations = await GameFactory.GatherNationsAsync(gameName, blobService);
        gameSetup.ConfirmGameVisibilityAuthority(requestor, nations);
        response.GameDTO = GameDTOFactory.Create(requestor, gameSetup, nations);
    }
}

public static class GameDTOFactory
{
    public static GameDTO Create(PlayerProfile requestor, GameSetup gameSetup, List<Nation> nations)
    {
        return new GameDTO()
        {
            GameName = gameSetup.GameName,
            GameState = gameSetup.GameState,
            Creator = gameSetup.Creator,
            Gamemasters = gameSetup.Gamemasters,
            OrdersPeriodDays = gameSetup.OrdersPeriodDays,
            CreationDateTime = gameSetup.CreationDate,
            HasGamemasterAuthority = gameSetup.HasGamemasterAuthority(requestor),
            GeogFileName = gameSetup.GeogFileInfo,
            EconFileName = gameSetup.EconFileInfo,
            InitFileName = gameSetup.InitFileInfo,
            LineupDTOs = GetLineupDTOs(nations)
        };

        List<LineupDTO> GetLineupDTOs(List<Nation> nations)
        {
            List<LineupDTO> dtos = [];
            foreach (Nation nation in nations)
            {
                LineupDTO dto = CreateLineupDTO(nation);
                dtos.Add(dto);
            }
            return dtos;
        }

        LineupDTO CreateLineupDTO(Nation nation)
        {
            return new LineupDTO()
            {
                Identity = nation.Identity,
                PlayerName = nation.PlayerName,
                NationName = nation.Naming?.Name,
                HomeDistrict = nation.HomeDistrict,
                LineupState = nation.LineupState,
                OrdersState = nation.OrdersState
            };
        }
    }
}

