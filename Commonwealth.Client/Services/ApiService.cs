
using Commonwealth.Shared.EndpointDTOs;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Commonwealth.Client.Services;

public class ApiService
{
    private readonly HttpClient Client;
   private SharedDataService DataService { get; set; }
    private readonly NotificationService NotificationService;
    public ApiService(HttpClient client, NotificationService notificationService, SharedDataService dataService)
    {
        Client = client;
        NotificationService = notificationService;
        DataService = dataService;
    }
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase // Matching your API standard
    };

    // public void SetDataService(SharedDataService dataService)
    // {
    //     DataService = dataService;
    // }

    public async Task<Res?> SendRequest<Req, Res>(string endpoint, Req request)
    {
        //       Console.WriteLine($"{endpoint}:");
        try
        {
            endpoint = endpoint.Replace("/", "");
            var X = await Client.PostAsJsonAsync(endpoint, request, options);
            Res? response = await X.Content.ReadFromJsonAsync<Res>();
            if (response is null) Console.WriteLine($"-- {endpoint} response: null");
            NotificationService?.ShowResponseAlert(response as ResponseBase);
            return response;
        }
        catch (Exception ex)
        {
            NotificationService?.ShowMessage($"Unknown API Service Error.", "Error");
            Console.WriteLine($"API Service Error: {ex.Message}");
            return default;
        }
    }
    public bool IsBadResponse(ResponseBase? response)
    {
        if (response is null) return true;
        return !response.MetaData.Status;
    }
    public async Task<NationResponse?> NationAcceptReject(NationIdentity identity, bool isAccepted)
    {
        NationRequest request = new()
        {
            RequestType = NationRequestType.AcceptReject,
            NationIdentity = identity,
            IsAccepted = isAccepted,
            Token = DataService.Token
        };
        NationResponse? response = await SendRequest<NationRequest, NationResponse>(Endpoints.Nation, request);
        return response;
    }

    // public async Task<GamemasterResponse?> SendGmRequest(GamemasterRequest request)
    // {
    //     if (DataService?.Token is null) return null;
    //     request.Token = DataService.Token;
    //     GamemasterResponse? response =
    //         await SendRequest<GamemasterRequest, GamemasterResponse>(Endpoints.Gamemaster, request);
    //  //   if (response?.Response.Status is false) return null;
    //  response?.Response.Messages.Add("GOT HERE");
    //     return response;
    // }
    // public async Task<GamemasterResponse?> GetGameDTO(string? gameName, string token)
    // {
    //     GamemasterRequest request = new()
    //     {
    //         RequestType = GM_RequestType.Get,
    //         GameName = gameName,
    //         Token = token
    //     };
    //     GamemasterResponse? response = await
    //         SendRequest<GamemasterRequest, GamemasterResponse>(Endpoints.Gamemaster, request);
    //     if (response?.Response.Status is false) return null;
    //     return response;
    // }
    // public async Task<bool> SaveGame(GameDTO dto, string token)
    // {
    //     GamemasterRequest request = new()
    //     {
    //         RequestType = GM_RequestType.Update,
    //         GameDTO = dto,
    //         Token = token
    //     };
    //     GamemasterResponse? response =
    //         await SendRequest<GamemasterRequest, GamemasterResponse>(Endpoints.Gamemaster, request);
    //     return response?.Response.Status ?? false;
    // }
}



