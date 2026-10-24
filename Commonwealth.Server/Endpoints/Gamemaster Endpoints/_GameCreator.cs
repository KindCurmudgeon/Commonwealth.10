using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EndpointDTOs;
using Identity.Client.Service;

namespace Commonwealth.Server.Endpoints;

public static partial class GamemasterEndpoints
{
    public static async Task CreateGameResponseAsync(GameDTO gameDTO, PlayerProfile creator,
                            BlobService blobService, ResponseBase response)
    {
        gameDTO.GameName = Util.TitleCase(gameDTO.GameName);
        if (await GameSetup.GameExists(gameDTO.GameName, blobService) is true)
        {
            gameDTO.GameName = await FindUnique(gameDTO.GameName, blobService);
        }
        await GameFactory.CreateAsync(gameDTO, creator, blobService, response);
    }

    public static async Task<string> FindUnique(string name, BlobService blobService, int? attempt = 0)
    {
        if (++attempt > 6)
        {
            throw new AppException(ExceptionType.Endpoint, EndpointFailType.NameExists, name);
        }
        string? newName = AppendRandomNumber(name);
        if (await GameSetup.GameExists(newName, blobService) is true)
            return await FindUnique(name, blobService, attempt);
        else return newName;

        static string AppendRandomNumber(string source)
        {
            int n = Util.GetRandomInclusive(0, 9999);
            return $"{source}{n}";
        }
    }
}
