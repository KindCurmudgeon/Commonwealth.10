using Commonwealth.Shared.EconomicMgrs;
using Microsoft.Identity.Client;

namespace Commonwealth.Server.ClaimServices;

public class ClaimService()
{
    public List<Claim> Claims { get; set; } = [];

    public void GatherClaims(List<ExpeditionMgr> allExpeditionMgrs)
    {
        List<ExpeditionMgr> claiments = allExpeditionMgrs.Where(em => em.Order.ExpeditionAction == ExpeditionAction.CLAIM).ToList();
        foreach (ExpeditionMgr mgr in claiments)
        {
            Claim? match = Claims.Find(c => c.Target == mgr.Order.Target && c.NationCode == mgr.OwnerId);
            if (match is null) Claims.Add(Claim.Create(mgr));
            else match.ExpeditionMgrs.Add(mgr);
        }
    }
    public void AddSupport(List<ExpeditionMgr> allExpeditionMgrs)
    {
        List<ExpeditionMgr> supports = allExpeditionMgrs.Where(em => em.Order.ExpeditionAction == ExpeditionAction.SUPPORT).ToList();
        foreach (ExpeditionMgr mgr in supports)
        {
            Claim? match = Claims.Find(c => c.Target == mgr.Order.Target && c.NationCode == mgr.Order.SupportedNationCode);
            if (match is null) mgr.Order.ExpeditionAction = ExpeditionAction.MAINTAIN;
            else
            {
                bool isCutting = Claims.Any(c => c.Target == mgr.Host);
                if (isCutting is false) mgr.Order.ExpeditionAction = ExpeditionAction.MAINTAIN;
                else match.ExpeditionMgrs.Add(mgr);
            }
        }
    }
    public void DetermineClaimSuccesses(List<DistrictMgr> districtMgrs)
    {
        foreach (Claim claim in Claims)
        {
            DistrictMgr? districtMgr = districtMgrs.Find(dm => dm.Name == claim.Target);
            if (districtMgr is null) continue;
            claim.DetermineSuccess(districtMgr);
        }
    }
    public void DetermineMaintainSuccesses(List<DistrictMgr> districtMgrs)
    {
        foreach (DistrictMgr districtMgr in districtMgrs)
        {
            List<Claim> claimsHere = Claims.Where(c => c.Target == districtMgr.Name).ToList();
            bool anyClaimsSuccessful = claimsHere.Any(c => c.isSuccessful == true);

            districtMgr.ExpeditionMgrs.Where(em => em.Order.ExpeditionAction == ExpeditionAction.MAINTAIN)
                .Select(em => em.Result = (anyClaimsSuccessful) ? ExpeditionResult.SUCCESS : ExpeditionResult.FAILURE);
        }
    }
    public bool IsOwnerChanged(DistrictMgr districtMgr)
    {
        List<Claim> successfulClaimsHere = Claims.Where(c => c.Target == districtMgr.Name).Where(c=>c.isSuccessful == true).ToList();
        bool isOwnerChanged = successfulClaimsHere.Select(c=>c.NationCode != districtMgr.Owner).Any();
        return isOwnerChanged;
    }
}
public class Claim
{
    public required string Target { get; set; }
    public required int NationCode { get; set; }
    public bool isSuccessful { get; set; } = false;
    public List<ExpeditionMgr> ExpeditionMgrs { get; set; } = [];
    public static Claim Create(ExpeditionMgr expeditionMgr)
    {
        return new Claim()
        {
            Target = expeditionMgr.Order.Target!,
            NationCode = expeditionMgr.OwnerId,
            ExpeditionMgrs = new List<ExpeditionMgr> { expeditionMgr }
        };
    }
    public void Add(ExpeditionMgr expeditionMgr) { ExpeditionMgrs.Add(expeditionMgr); }

    public void DetermineSuccess(DistrictMgr districtMgr)
    {
        List<ExpeditionMgr> defendingExpeditionMgrs = districtMgr.ExpeditionMgrs.Where(em => em.Order.ExpeditionAction == ExpeditionAction.MAINTAIN).ToList();
        isSuccessful = ExpeditionMgrs.Count() > defendingExpeditionMgrs.Count();
        if (isSuccessful)
        {
            ExpeditionMgrs.Select(em => em.Result = ExpeditionResult.SUCCESS);
        }
    }
}