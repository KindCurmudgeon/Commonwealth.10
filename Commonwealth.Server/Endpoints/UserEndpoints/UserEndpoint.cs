

using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class UserEndpoints
{
    public static void UserEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            PlayerRequest request,
            BlobService blobService) =>
        {
            PlayerResponse response = new();
            try
            {
                Validate();
                PlayerProfile playerProfile = Authorization.ExtractPlayerProfilefromToken(request.Token);

                switch (request.RequestType)
                {
                    case PlayerRequestType.NewPlayer:
                        await CreateNewPlayerAsync(playerProfile, blobService, response);
                        break;
                    case PlayerRequestType.GetProfile:
                        response.PlayerProfile = playerProfile;
                        break;
                    case PlayerRequestType.GetPortfolio:
                        Player player = await Player.RetrieveAsync(playerProfile.UserName, blobService);
                        await player.GetPortfolioAsync(blobService, response);
                        break;
                }
            }
            catch (Exception ex) { response.HandleException(ex); }
            return Results.Ok(response);

            void Validate()
            {
                if (request.Token is null) throw new AppException(ExceptionType.Endpoint, EndpointFailType.MissingData, "Token");
            }
        });
    }
}
