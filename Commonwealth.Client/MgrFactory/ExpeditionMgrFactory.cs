
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

public static class ExpeditionMgrFactory
{
    public static ExpeditionMgr CreateNew(string? districtName, MgrPackage mgrPackage)
    {
        return new ExpeditionMgr()
        {
            Id = Guid.NewGuid(),
            Host = null,
            Order = new ExpeditionOrder()
            {
                Target = null,
                Age = 0,
                ExpeditionAction = ExpeditionAction.NONE
            },
            HasChanged = true,
            OwnerId = mgrPackage.NationMgr.NationCode   ,
            NameCode = FindOpenExpeditionName(mgrPackage.DistrictMgrs),
            Result = ExpeditionResult.NONE
        };
    }
    public static int FindOpenExpeditionName(List<DistrictMgr> districtMgrs)
    {
        List<ExpeditionMgr> allExpeditionMgrs = districtMgrs.SelectMany(dm=>dm.ExpeditionMgrs).ToList();
        int nameCode = 1;
        while (allExpeditionMgrs.Any(dm=>dm.NameCode == nameCode))
        {
            nameCode++;
        }
        return nameCode;
    }
}