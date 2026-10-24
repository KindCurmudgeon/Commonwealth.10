using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class GamemasterEndpoints
{
    public static void GetTemplateResponse(string creator, GamemasterResponse response)
    {
        response.GameDTO = new GameDTO()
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

    // public static GameDTO Create(string creator)
    //     {
    //         return new GameDTO()
    //         {
    //             GameName = Utilities.GetRandomGameName(),
    //             GameState = GameState.None,
    //             CreationDateTime = DateTime.UtcNow,
    //             Creator = creator,
    //             OrdersPeriodDays = 7,
    //             Gamemasters = []
    //         };
    //     }
    // }
    private static readonly List<string> WordList = new List<string>
    {
        "apple", "river", "mountain", "sky", "forest", "ocean", "sun", "moon",
        "cloud", "tree", "flower", "stone", "wind", "fire", "earth", "star",
        "light", "shadow", "rain", "snow"
    };
    public static string GetRandomGameName()
    {
        Random rnd = new Random();

        // Pick first word
        string firstWord = WordList[rnd.Next(WordList.Count)].TitleCase();

        // Pick second word ensuring it's different
        string secondWord;
        do
        {
            secondWord = WordList[rnd.Next(WordList.Count)].TitleCase();
        } while (secondWord == firstWord);

        return $"{firstWord}{secondWord}";


    }
}