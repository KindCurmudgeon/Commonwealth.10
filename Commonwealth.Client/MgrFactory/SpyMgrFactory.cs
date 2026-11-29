namespace Commonwealth.Shared.EconomicMgrs;

public static class SpyMgrFactory
{
     public static SpyMgr CreateNew(int nationCode)
     {
          return new SpyMgr()
          {
               Id = Guid.NewGuid(),
               District = null,
               Report = null,
               Order = new SpyOrder()
               {
                    Status = SpyState.Added,
                    NewDistrict = null
               }
          };
     }
}