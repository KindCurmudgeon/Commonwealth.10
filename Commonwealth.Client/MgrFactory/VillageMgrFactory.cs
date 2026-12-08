using Commonwealth.Shared.EconomicMgrs;

public static class VillageMgrFactory {
 public static VillageMgr Create(string district, string villageType)
    {
        return new VillageMgr() {
            Id = Guid.NewGuid(),
            District = district,
            HasChanged = true, 
            VillageType = villageType,
            Order = VillageOrder.Create()
        };
    }
 }