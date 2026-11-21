using Commonwealth.Server.Data;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static class DTOFactory
{
    public static GameDefn CreateGameDTO(PlayerProfile requestor, GameSetup gameSetup, List<Nation> nations)
    {
        return new GameDefn()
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
    public static GameDefn GetGameDTOTemplate(string creator)
    {
        return new GameDefn()
        {
            GameName = GetRandomGameName(),
            Creator = creator,
            GameState = GameState.None,
            OrdersPeriodDays = 7,
            GeogFileName = GeographyFile.DefaultFileName,
            EconFileName = null,
            InitFileName = null,
            LineupDTOs = new List<LineupDTO>()
            {
                new LineupDTO() {
                    LineupId = Guid.NewGuid(),
                    PlayerName = creator,
                    LineupState = LineupState.Added
                    }
            }
        };
    }

    private static readonly List<string> WordList = new List<string>
    {
        "apple", "river", "mountain", "sky", "forest", "ocean", "sun", "moon",
        "cloud", "tree", "flower", "stone", "wind", "fire", "earth", "star",
        "light", "shadow", "rain", "snow"
    };
    public static string GetRandomGameName()
    {
        Random rnd = new Random();

        string firstWord = WordList[rnd.Next(WordList.Count)].TitleCase();
        string secondWord;
        do
        {
            secondWord = WordList[rnd.Next(WordList.Count)].TitleCase();
        } while (secondWord == firstWord);

        return $"{firstWord}{secondWord}";
    }
}