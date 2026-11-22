using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.Endpoints;

public static partial class NationEndpoints
{
    public static void NationEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            NationRequest request,
            BlobService blobService) =>
        {
            NationResponse response = new();
            try
            {
                ValidateRequest();
                PlayerProfile profile = Authorization.ExtractPlayerProfilefromToken(request.Token);
                Nation nation = await Nation.RetrieveAsync(request.NationIdentity!, blobService);
                nation.ConfirmPlayerAllowed(profile);
                switch (request.RequestType)
                {
                    case NationRequestType.GetSummary:
                        await GetNationAsync(nation, blobService, response);
                        break;
                    case NationRequestType.Update:
                    case NationRequestType.AcceptReject:
                        await NationUpdateAsync(nation, request, blobService, response);
                        break;
                    case NationRequestType.Resign:
                        await NationResignAsync(nation.Identity, blobService, response);
                        throw new AppException(ExceptionType.Endpoint, EndpointFailType.NotImplemented, request.RequestType.ToString());
                }
            }
            catch (Exception ex) { response.HandleException(ex); }
            return Results.Ok(response);

            void ValidateRequest()
            {
                if (request.NationIdentity == null) throw new AppException(ExceptionType.Endpoint, EndpointFailType.MissingData, "Nation Identity");

                switch (request.RequestType)
                {
                    case NationRequestType.GetSummary:
                    case NationRequestType.Resign:
                    case NationRequestType.AcceptReject:
                        break;
                    case NationRequestType.Update:
                        if (request.NationSummary == null) throw new AppException(ExceptionType.Endpoint, EndpointFailType.MissingData, "Nation Summary");
                        break;

                }
            }
        });
    }
}