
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

    public static SeasonService Create(GameSetup gameSetup, GameStatus gameStatus, WorldSetup worldSetup, WorldStatus worldStatus, List<Nation> nations)
    {
        List<NationMgr> nationMgrs = nations.Select(n=>n.CreateMgr()).ToList();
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
            Nations = nations,
            WorldNews = new Report($"World News for {gameStatus.GameDate.ToString()}"),
            GameNews = new Report($"Game Updates for {gameStatus.GameDate.ToString()}"),
        };

        List<DistrictMgr> AssembleDistrictMgrs()
        {
            List<DistrictMgr> districtMgrs = [];
            foreach (District status in worldStatus.Districts)
            {
                string districtName = status.Name;
                DistrictSetup setup = worldSetup.GetDistrict(districtName);
                DistrictMgr mgr = status.CreateMgr(setup, worldStatus.Districts);
                districtMgrs.Add(mgr);
            }
            return districtMgrs;
        }
    }


    public void ExecuteSeasonUpdate()
    {
        AccountingService.Execute();  // Also in Client
        DetermineExpeditionResults(); // ( ) Add to SeasonService
        HandleExpeditionResults();
        HandleImmigration();    // (X) Add to SeasonService
        UpdateWorldStatus();    // (X) Add to SeasonService
        UpdateGameStatus();     // (X) Add to SeasonService
        UpdateNations();        // (X) Add to SeasonService
        HandleLineupChanges();  // ( ) Add to SeasonService
    }








}