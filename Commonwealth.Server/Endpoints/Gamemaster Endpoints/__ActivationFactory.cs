using System.ComponentModel;
using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints;
using Commonwealth.Server.Endpoints.ExceptionHandling;
using Commonwealth.Server.MgrFactory;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.SeasonServices;
using Commonwealth.Server.ServerEconomics;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

public static class ActivationFactory
{
    public static async Task ActivateAsync(GameSetup gameSetup, BlobService blobService, IConfiguration configuration)
    {
        WorldSetup worldSetup = await WorldSetup.RetrieveAsync(gameSetup.GameName, blobService);
        List<Nation> nations = await GameFactory.GatherNationsAsync(gameSetup.GameName, blobService);
        InitParms initParms = await InitParms.Load(gameSetup.InitFileInfo, blobService);
        await AssignNations(worldSetup, nations, configuration.GetValue<bool>("GameDevelopment:PrescribedNationAssignments"));
        await FinalizeNationNamingAsync(nations, blobService, configuration.GetValue<bool>("GameDevelopment:PrescribedNationNaming"));

        WorldStatus worldStatus = WorldStatus.Create(worldSetup, nations, initParms, gameSetup.EconParms);
        GameStatus gameStatus = GameStatus.Create(gameSetup, worldSetup, initParms);
        ActivateNations();

        SeasonService seasonService = SeasonService.Create(gameSetup, gameStatus, worldSetup, worldStatus, nations);
        seasonService.ExecuteSeasonUpdate();


        gameSetup.GameState = GameState.Activated;

        await gameSetup.SaveAsync(blobService);
        await gameStatus.SaveAsync(blobService);
        await worldStatus.SaveAsync(blobService);
        foreach (Nation nation in nations) await nation.SaveAsync(blobService);

        void ActivateNations()
        {
            foreach (Nation nation in nations)
            {
                District? home = worldStatus.Districts.Find(d=>d.Name == nation.HomeDistrict);
                nation.Activate(home?.Population ?? 0, initParms);
            }
        }
    }

    public static async Task AssignNations(WorldSetup worldSetup, List<Nation> nations, bool prescribedNations = false)
    {
        List<string> availableHomes = GameFactory.GatherUnclaimedDistricts(worldSetup, nations);

        if (prescribedNations is false) Util.Shuffle(availableHomes);
        foreach (Nation nation in nations)
        {
            if (nation.HomeDistrict is null)
            {
                nation.UpdateHomeDistrict(availableHomes[0]);
                availableHomes.RemoveAt(0);
            }
        }
    }
    public static async Task FinalizeNationNamingAsync(List<Nation> nations, BlobService blobService, bool prescribedNations = false)
    {
        NamingOptions options = await NamingOptions.Load("test.names", blobService);
        List<NationNameOption> names = options.NationNames;
        RemoveUsedNames();
        if (prescribedNations is false) Util.Shuffle(names);
        foreach (Nation nation in nations)
        {
            if (nation.Naming.IsNamed()) continue;
            if (names.Count <= 0) throw new AppException(ExceptionType.Endpoint, EndpointFailType.Invalid, "Too Many Nations");
            nation.UpdateNaming(new NationNaming()
            {
                NationCode = nation.Identity.NationCode,
                Name = names[0].Name,
                Possessive = names[0].Possessive,
                LeaderTitle = Util.PickRandomFromList(options.LeaderTitles),
                Government = Util.PickRandomFromList(options.Governments)
            });
            names.RemoveAt(0);
        }
        void RemoveUsedNames()
        {
            foreach (Nation nation in nations)
            {
                if (nation.Naming.Name is null) continue;
                names.RemoveAll(n => n.Name == nation.Naming.Name);
                names.RemoveAll(n => n.Possessive == nation.Naming.Possessive);
            }

        }
    }




}
