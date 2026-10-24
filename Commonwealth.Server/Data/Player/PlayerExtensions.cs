using Commonwealth.Server.Utilities;

namespace Commonwealth.Server.Data;

public partial class Player
{
//     public static async Task<Player> GetOrCreatePlayer(string userName, BlobService blobService, PlayerResponse response)
//     {
//         Player? player = await Player.TryRetrieveAsync(userName, blobService);
//         if (player is null)
//           {
//                player = new Player(userName);
//               await player.SaveAsync(blobService);
//                response.AddMessage($"We bid you a fine welcome, {userName}!!");
//           }
//         return player;
//     }

     public void AddAsCreator(string gameName)
     {
          _games.Add(gameName);
     }
     public void RemoveAsNation(GameSetup setup, List<Nation> nations)
     {
          // Remove if not creator, gamemaster or playing only one nation
          if (setup.Creator == setup.GameName) return;
          if (setup.Gamemasters.Contains(setup.GameName)) return;
          int nationCount = nations.Select(n => n.PlayerName == UserName).Count();
          if (nationCount > 1) return;
          _games.Remove(setup.GameName);
     }
     public void RemoveAsGamemaster(string gameName, List<Nation> nations)
     {
          // Remove if not a nation;
          int nationCount = nations.Select(n => n.PlayerName == UserName).Count();
          if (nationCount > 0) return;
          _games.Remove(gameName);
     }
     public void RemoveGame(string gameName)
     {
          _games.Remove(gameName);
     }
     public void AddAsNation(string gameName)
     {
          _games.AddIfNotDuplicate(gameName);
     }
     public void AddAsGamemaster(string gameName)
     {
          _games.AddIfNotDuplicate(gameName);
     }
}