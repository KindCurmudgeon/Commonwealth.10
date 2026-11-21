using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class GamemasterEndpoints
{
    public static void GetGameTemplate(string creator, GamemasterResponse response)
    {
        response.GameDefn = DTOFactory.GetGameDTOTemplate(creator);
    }
}