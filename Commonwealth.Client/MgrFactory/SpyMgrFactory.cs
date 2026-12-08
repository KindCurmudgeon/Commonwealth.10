namespace Commonwealth.Shared.EconomicMgrs;

public static class SpyMgrFactory
{
     public static SpyMgr CreateNew(NationMgr nationMgr)
     {
          return new SpyMgr()
          {
               Id = Guid.NewGuid(),
               NameCode = FindNextNameCode(nationMgr.SpyMgrs),
               District = null,
               Report = null,
               Order = new SpyOrder()
               {
                    Status = SpyState.Added,
                    NewDistrict = null
               }
          };
     }
     public static int FindNextNameCode(List<SpyMgr> existingMgrs)
     {
          int candidate = 1;
          while (existingMgrs.Any(m => m.NameCode == candidate)) candidate++;
          return candidate;
     }
}