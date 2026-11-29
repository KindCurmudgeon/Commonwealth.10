
using System.Resources;
using System.Runtime.InteropServices;
using Azure.Storage.Blobs.Models;
using Commonwealth.Server.Data;
using Commonwealth.Server.Endpoints;
using Commonwealth.Server.MgrFactory;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Server.SeasonServices;

public partial class SeasonService
{
    AccountingService AccountingService { get; set; } = default!;
    WorldSetup WorldSetup { get; set; } = default!;
    WorldStatus WorldStatus { get; set; } = default!;
    GameSetup GameSetup { get; set; } = default!;
    GameStatus GameStatus { get; set; } = default!;
    List<Nation> Nations { get; set; } = default!;
    Report WorldNews { get; set; } = default!;
    Report GameNews { get; set; } = default!;

    // public SeasonService(GameSetup gameSetup, GameStatus gameStatus, WorldSetup worldSetup, WorldStatus worldStatus, List<Nation> nations)
    // {
    //     WorldSetup = worldSetup;
    //     WorldStatus = worldStatus;
    //     GameSetup = gameSetup;
    //     GameStatus = gameStatus;
    //     Nations = nations;
    //     List<NationMgr> nationMgrs = NationMgrFactory.AssembleNationMgrs(nations);
    //     List<DistrictMgr> districtMgrs = DistrictMgrFactory.AssembleDistrictMgrs(worldStatus.Districts, worldSetup, nations);
    //     AccountingService = new AccountingService(nationMgrs, districtMgrs, new ServerEconMath(), gameSetup.EconParms);
    // }
    public static SeasonService Create(GameSetup gameSetup, GameStatus gameStatus, WorldSetup worldSetup, WorldStatus worldStatus, List<Nation> nations)
    {
        List<NationMgr> nationMgrs = AssembleNationMgrs();
        List<DistrictMgr> districtMgrs = AssembleDistrictMgrs();
        return new SeasonService()
        {
            AccountingService = new AccountingService()
            {
                AllNationMgrs = nationMgrs,
                AllDistrictMgrs = districtMgrs,
                EconParms = gameSetup.EconParms,
                EconMath = new ServerEconMath()
            },
            GameSetup = gameSetup,
            GameStatus = gameStatus,
            WorldSetup = worldSetup,
            WorldStatus = worldStatus,
        };

        List<NationMgr> AssembleNationMgrs()
        {
            List<NationMgr> mgrs = [];
            foreach (Nation nation in nations)
            {
                mgrs.Add(nation.CreateMgr());
            }
            return mgrs;
        }
        List<DistrictMgr> AssembleDistrictMgrs()
        {
            List<DistrictMgr> districtMgrs = [];
            foreach (DistrictStatus status in worldStatus.Districts)
            {
                string districtName = status.Name;
                DistrictSetup setup = worldSetup.GetDistrict(districtName);
                DistrictMgr mgr = status.CreateMgr(setup, nations);
                districtMgrs.Add(mgr);
            }
            return districtMgrs;
        }
    }


    public void ExecuteSeasonUpdate()
    {
        AccountingService.Execute();  // Also in Client
        HandleExpeditionResults(); // ( ) Add to SeasonService
        HandleImmigration();    // (X) Add to SeasonService
        UpdateWorldStatus();    // (X) Add to SeasonService
        UpdateGameStatus();     // (X) Add to SeasonService
        UpdateNations();        // (X) Add to SeasonService
        HandleLineupChanges();  // ( ) Add to SeasonService
    }








}