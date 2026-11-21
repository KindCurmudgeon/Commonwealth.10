namespace Commonwealth.Shared.EndpointDTOs;

public class AdminRequest : RequestBase
{
    public Actions Action { get; set; }
    public string? TargetName {get;set;}
    // public string? Arg1 { get; set; }
    // public string? Arg2 { get; set; }
}

public class AdminResponse : ResponseBase
{
    public Actions Action { get; set; }
    public GameNationSummary? GameNationSummary {get;set;}
    public List<NationSummary>? NationSummaries {get;set;}
    public List<string>? PlayerGameNames {get;set;}
}

public class ParmUploadRequest
{
    public string RootFileName { get; set; } = "";
    public string Type { get; set; } = "";
    public string Payload { get; set; } = "";
}
public class ParmUploadResponse : ResponseBase
{

}
public enum Actions
{
    NONE = 0,
    ListGamesOfPlayer = 10, // Arg=UserName
    GetGameNationSummary = 100, // Arg = GameName

    // GetPlayersInGame = 100, // Arg = GameName
    // GetGamesOfPlayer = 200, // Arg = UserName
    // RemoveGame = 500, // Arg = GameName
    // MakeGamemaster = 1000, // Arg = GameName, UserName
    // RemoveGameaster = 1100 // Arg = GameName, UserName
}
//                     case Actions.GetList: await GetList(request.Arg1); break;
//                     // case Actions.RemoveFile: await RemoveFile(request.Arg1); break;
//                     // case Actions.ViewFile: await ViewFile(request.Arg1); break;
//                     case Actions.GetPlayerGames: await GetUserGames(request.Arg1); break;
//                     case Actions.GetGamePlayers: await GetGameUsers(request.Arg1); break;
//                     case Actions.RemoveGameFromPlayer: await RemoveGameFromUser(request.Arg1); break;
//                     // case Actions.MakeAdmin: await MakeAdmin(request.Arg1); break;
//                     // case Actions.MakeDev: await MakeDev(request.Arg1); break;
//                     case Actions.GetGames: await GetGames(); break;
//                     case Actions.RemoveGame: await RemoveGame(request.Arg1); break;
// }
// public static class Actions
// {
//     public const string UpdateParms = "updateParms";

//     public const string GetList = "getList";
//     public const string ViewFile = "viewFile";
//     public const string RemoveFile = "removeFile";
//     public const string MakeAdmin = "makeAdmin";
//     public const string MakeDev = "makeDev";
//     public const string GetGames = "getGames";

//     public const string GetPlayerGames = "playerGames";
//     public const string GetGamePlayers = "GamePlayers";
//     public const string RemoveGame = "removeGame";
//     public const string RemoveGameFromPlayer = "removeGamePlayer";


// }
public static class FileTypes
{
    public const string Game = "Game";
    public const string Player = "Player";
    public const string Parm = "Parm";
    public const string AllFiles = "AllFiles";
}
public static class ParmFileType
{
    public const string Econ = "econ";
    public const string Season = "season";
    public const string Init = "init";
    public const string Geog = "geog";
    public const string Naming = "names";
}
public static class ParmFileTypes
{
    public static List<string> AcceptableTypes = new() { ParmFileType.Econ, ParmFileType.Geog, ParmFileType.Init, ParmFileType.Naming };
}