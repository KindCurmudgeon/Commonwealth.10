using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Data;

public partial class Player
{
     public void AddAsCreator(string gameName)
     {
          _games.Add(new GameParticpation(gameName) { IsCreator = true });
     }
     public void AddAsNation(string gameName, int nationCode)
     {
          GameParticpation? match = _games.Find(g => g.GameName == gameName);
          if (match is null)
          {
               match = new GameParticpation(gameName);
          }
          match.NationCodes.Add(nationCode);
     }
     public void AddAsGamemaster(string gameName)
     {
          GameParticpation? match = _games.Find(g => g.GameName == gameName);
          if (match is null)
          {
               match = new GameParticpation(gameName);
          }
          match.IsGamemaster = true;
     }
     public void RemoveAsNation(NationIdentity identity)
     {
          GameParticpation? match = _games.Find(g => g.GameName == identity.GameName);
          if (match is null) return;
          match.NationCodes.Remove(identity.NationCode);
          RemoveIfNoLongerParticipating(match);
     }
     public void RemoveAsGamemaster(string gameName)
     {
          GameParticpation? match = _games.Find(g => g.GameName == gameName);
          if (match is null) return;
          match.IsGamemaster = false;
          RemoveIfNoLongerParticipating(match);
     }
     public void RemoveGameRegardless(string gameName)
     {
          _games.RemoveAll(g => g.GameName == gameName);
     }
     private void RemoveIfNoLongerParticipating(GameParticpation participation)
     {
          if (participation.IsCreator || participation.IsGamemaster) return;
          if (participation.NationCodes.Count > 0) return;
          _games.Remove(participation);
     }

}