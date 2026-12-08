
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Commonwealth.Server.Data;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.Utilities;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;
using Commonwealth.Server.ClaimServices;

namespace Commonwealth.Server.SeasonServices;

public partial class SeasonService
{
    List<ExpeditionMgr> AllExpeditionMgrs {get;set;} = [];
    ClaimService? ClaimService {get;set;}
    public void DetermineExpeditionResults()
    {
        AllExpeditionMgrs = AccountingService.AllDistrictMgrs.SelectMany(d => d.ExpeditionMgrs).ToList();
        ClaimService = new ClaimService();
        ClaimService.GatherClaims(AllExpeditionMgrs);
        ClaimService.AddSupport(AllExpeditionMgrs);
        ClaimService.DetermineClaimSuccesses(AccountingService.AllDistrictMgrs);
        ClaimService.DetermineMaintainSuccesses(AccountingService.AllDistrictMgrs);
    }

    public void HandleExpeditionResults()
    {
        foreach (ExpeditionMgr mgr in AllExpeditionMgrs)
        {
            switch (mgr.Order.ExpeditionAction)
            {
                case ExpeditionAction.CLAIM:
                    if (mgr.Result == ExpeditionResult.SUCCESS) MoveMgr(mgr);
                    else CheckForSafeReturn(mgr);
                    break;
                case ExpeditionAction.SUPPORT:
                    if (mgr.Result == ExpeditionResult.FAILURE) CheckForSafeReturn(mgr);
                    break;
                case ExpeditionAction.MAINTAIN:
                    if (mgr.Result == ExpeditionResult.FAILURE) DisbandMgr(mgr);
                    break;
            }

            void MoveMgr(ExpeditionMgr expeditionMgr)
            {
                
                DistrictMgr? toDistrictMgr = AccountingService.AllDistrictMgrs.Find(dm=>dm.Name == expeditionMgr.Order.Target);
                DistrictMgr? fromDistrictMgr = AccountingService.AllDistrictMgrs.Find(dm=>dm.Name == expeditionMgr.Order.Target);
                fromDistrictMgr?.ExpeditionMgrs.RemoveAll(em=>em.Id == expeditionMgr.Id);
                toDistrictMgr?.ExpeditionMgrs.Add(expeditionMgr);
            }

            void CheckForSafeReturn(ExpeditionMgr expeditionMgr)
            {
                DistrictMgr? host = AccountingService.AllDistrictMgrs.Find(dm=>dm.Name == expeditionMgr.Host);
                if (host is null) return;
                bool isOwnerChanged = ClaimService?.IsOwnerChanged(host) ?? false;
                if (isOwnerChanged) DisbandMgr(expeditionMgr);
            }

            void DisbandMgr(ExpeditionMgr expeditionMgr)
            {
                DistrictMgr? host = AccountingService.AllDistrictMgrs.Find(dm=>dm.Name == expeditionMgr.Host);
                host?.ExpeditionMgrs.RemoveAll(em=>em.Id == expeditionMgr.Id);
            }
        }
    }
}


