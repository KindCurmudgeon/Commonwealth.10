namespace Commonwealth.Shared.EndpointDTOs;

public class GamemasterRequest : RequestBase
{
    public required GM_RequestType RequestType { get; set; }
    public string? GameName { get; set; }
    public GameDefn? GameDefn { get; set; }
    public bool? UseHistory { get; set; }

}
public enum LineupAction { NONE = 0, Added = 10, ChangePlayer = 99, ToBeRemoved = -99 }

public enum GM_RequestType { NONE = 0, Create= 5, GetTemplate=10, GetDefn = 20, Update = 30, Activate = 40, SeasonUpdate = 50, Remove = 99 }
public class GamemasterResponse : ResponseBase
{
    public GameDefn? GameDefn { get; set; }
 //   public List<LineupDTO>? LineupDTOs { get; set; }
 //   public bool? IsGamemaster { get; set; }
 //   public List<string>? Friends { get; set; }
}

public class GameDefn
{
    public required string GameName { get; set; }
    public int OrdersPeriodDays { get; set; }
    public GameState GameState { get; set; }
    public required string Creator { get; set; }
    public string? GeogFileName { get; set; }
    public string? EconFileName { get; set; }
    public string? InitFileName { get; set; }
    public DateTime? CreationDateTime { get; set; }
    public List<string> Gamemasters { get; set; } = [];
    public bool HasGamemasterAuthority {get;set;}
    public List<LineupDTO> LineupDTOs { get; set; } = [];
    public string? GameStateString()
    {
        switch (GameState)
        {
            case GameState.None: return "None";
            case GameState.Created: return "Created";
            case GameState.Activated: return "Active";
            case GameState.Completed: return "Completed";
            case GameState.Archived: return "Archived";
            default: return null;
        }
    }
    public GameDefn DeepCopy()
    {
        return new GameDefn()
        {
            GameName = GameName,
            GameState = GameState,
            OrdersPeriodDays = OrdersPeriodDays,
            Creator = Creator,
            GeogFileName = GeogFileName,
            EconFileName = EconFileName,
            InitFileName = InitFileName,
            CreationDateTime = CreationDateTime,
            Gamemasters = Gamemasters,
            LineupDTOs = LineupDTOs.Select(l => new LineupDTO()
            {
                LineupId = l.LineupId,
                PlayerName = l.PlayerName,
                Identity = l.Identity,
                LineupState = l.LineupState,
                OrdersState = l.OrdersState,
                HomeDistrict = l.HomeDistrict,
                NationName = l.NationName,
                NewPlayer = l.NewPlayer
            }).ToList()
        };
    }
}

public class LineupDTO
{
    public Guid LineupId { get; set; }
    public required string PlayerName { get; set; }
    public NationIdentity? Identity { get; set; }
    public LineupState LineupState { get; set; }
    public OrdersState OrdersState { get; set; }
    public string? HomeDistrict { get; set; }
    public string? NationName { get; set; }
    public string? NewPlayer { get; set; }

    public string? StateString()
    {
        if (OrdersState == OrdersState.None)
        {
            switch (LineupState)
            {
                case LineupState.Added: return "Added";
                case LineupState.Invited: return "Invited";
                case LineupState.Accepted: return "Accepted";
                case LineupState.Regrets: return "Regrets";
                default: return null;
            }
        }
        switch (OrdersState)
        {
            case OrdersState.AwaitOrders: return "Awaiting Orders Submission";
            case OrdersState.OrdersSubmitted: return "Orders Submitted";
            case OrdersState.Remove: return "Marked for Removal";
            case OrdersState.Replaced: return "Marked for Replacement";
            default: return null;
        }
    }
}

public enum GameState
{
    None = 0, Created = 10, Activated = 100, Completed = 500, Archived = 600, Error=900, ToBeRemoved = -999
}
public enum LineupState
{
    NotFound = 0, Added = 10, Invited = 30, Accepted = 40, Regrets = -10
}