using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class GamemasterEndpoints
{
    public static void GamemasterEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            GamemasterRequest request, IConfiguration configuration,
            BlobService blobService) =>
        {
            GamemasterResponse response = new();
            try
            {
                ValidateRequest();
                PlayerProfile requestor = Authorization.ExtractPlayerProfilefromToken(request.Token);

                switch (request.RequestType)
                {
                    case GM_RequestType.Create:
                        await CreateGameAsync(request.GameDefn!, requestor, blobService, response);
                        break;
                    case GM_RequestType.Update:
                        await GameUpdaterAsync(request.GameDefn!, requestor, blobService, response);
                        break;
                    case GM_RequestType.Activate:
                        await ActivateGameAsync(request.GameName!, requestor, configuration, blobService, response);
                        break;
                    case GM_RequestType.SeasonUpdate:
                        await UpdateSeasonAsync(request.GameName!, requestor, request.UseHistory, blobService, response);
                        break;
                    case GM_RequestType.GetTemplate:
                        GetGameTemplate(requestor.UserName, response);
                        break;
                    case GM_RequestType.GetDefn:
                        await GetGameAsync(request.GameName!, requestor, blobService, response);
                        break;
                    case GM_RequestType.Remove:
                        await RemoveGameAsync(request.GameName!, requestor, blobService, response);
                        break;
                }
            }
            catch (Exception ex) { response.HandleException(ex); }
            return Results.Ok(response);

            void ValidateRequest()
            {
                switch (request.RequestType)
                {
                    case GM_RequestType.Create:
                        if (request.GameDefn is null) throw new AppException(ExceptionType.Endpoint, EndpointFailType.MissingData, "Game DTO is missing");
                        bool confirm = Util.IsLegalWindowsFilename(request.GameDefn?.GameName);
                        if (confirm is false) throw new AppException(ExceptionType.Endpoint, EndpointFailType.Invalid, "Illegal GameName");
                        break;
                    case GM_RequestType.GetTemplate:
                        break;
                    case GM_RequestType.Update:
                        if (request.GameDefn is null || request.GameDefn.GameName is null) throw new AppException(ExceptionType.Endpoint, EndpointFailType.MissingData, "Game DTO is missing");
                        break;
                    case GM_RequestType.Activate:
                    case GM_RequestType.SeasonUpdate:
                    case GM_RequestType.GetDefn:
                    case GM_RequestType.Remove:
                        if (request.GameName is null) throw new AppException(ExceptionType.Endpoint, EndpointFailType.MissingData, "Game Name is missing");
                        break;

                    default: throw new AppException(ExceptionType.Endpoint, EndpointFailType.MissingData, request.RequestType.ToString());
                }
            }
        });
    }
}
