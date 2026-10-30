using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Shared.EndpointDTOs;

public class GameAuthority
{
     public List<string> Gamemasters { get; set; } = [];
     public required string Creator { get; set; }

     public bool HasGamemasterAuthority(PlayerProfile profile)
     {
          if (Creator == profile.UserName) return true;
          if (Gamemasters.Exists(g => g == profile.UserName)) return true;
          if (profile.AuthorityLevel >= RoleLevel.Admin) return true;
          return false;
     }
     public void ConfirmGamemasterAuthority(PlayerProfile profile)
     {
          if (HasGamemasterAuthority(profile) is false)
               throw new AppException(ExceptionType.Auth, AuthFailType.UserNotAuthorized, profile.UserName);
     }
     public bool HasRemovalAuthority(PlayerProfile profile)
     {
          if (Creator == profile.UserName) return true;
          if (profile.AuthorityLevel >= RoleLevel.Admin) return true;
          return false;
     }
     public void ConfirmRemovalAuthority(PlayerProfile profile)
     {
          if (HasRemovalAuthority(profile) is false)
               throw new AppException(ExceptionType.Auth, AuthFailType.UserNotAuthorized, profile.UserName);
     }
     public void ConfirmGameVisibilityAuthority(PlayerProfile profile, List<Nation> nations)
     {
          foreach (Nation nation in nations)
          {
               if (nation.PlayerName == profile.UserName) return;
          }
          ConfirmGamemasterAuthority(profile);
     }

}