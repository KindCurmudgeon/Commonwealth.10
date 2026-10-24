using Commonwealth.Shared.EndpointDTOs;

public static class LineupDTOFactory
{
     public static LineupDTO Create(string playerName)
     {
          return new LineupDTO()
          {
               LineupId = Guid.NewGuid(),
               PlayerName = playerName,
               LineupState = LineupState.Added
          };
     }
     public static List<LineupDTO> DeepCopy(this List<LineupDTO> source)
     {
          List<LineupDTO> copy = new List<LineupDTO>();
          foreach (var lineup in source)
          {
               copy.Add(lineup.DeepCopy());
          }
          return copy;
     }
     public static LineupDTO DeepCopy(this LineupDTO source)
     {
          return new LineupDTO()
          {
               LineupId = source.LineupId,
               PlayerName = source.PlayerName,
               Identity = source.Identity,
               LineupState = source.LineupState,
               OrdersState = source.OrdersState,
               HomeDistrict = source.HomeDistrict,
               NationName = source.NationName,
               NewPlayer = source.NewPlayer
          };
     }
}