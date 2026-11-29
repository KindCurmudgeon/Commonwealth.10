using Commonwealth.Shared.EconomicMgrs;

public static class MgrExtenstions
{
    public static DistrictMgr? FindDistrict(this List<DistrictMgr> districtMgrs, string districtName)
    {
        return districtMgrs.Find(dm=>dm.Name == districtName);
    }
    public static SpyMgr? FindSpy(this List<SpyMgr> spyMgrs, Guid id)
    {
        return spyMgrs.Find(sm=>sm.Id == id);
    }
}