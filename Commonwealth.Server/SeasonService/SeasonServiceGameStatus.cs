namespace Commonwealth.Server.SeasonServices;

public partial class SeasonService
{
    public void UpdateGameStatus()
    {
        GameStatus.SeasonUpdate(GameSetup, WorldNews, GameNews);
    }
}