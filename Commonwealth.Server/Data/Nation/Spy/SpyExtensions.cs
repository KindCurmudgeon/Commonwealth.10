using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.Data;

public partial class Spy
{
     public static Spy Create(SpyMgr mgr)
     {
          return new Spy()
          {
               Id = mgr.Id,
               CodeName = 0,
               Order = mgr.Order,
               District = null,
               Report = null,
          };
     }
     public void SeasonUpdate(SpyMgr spyMgr, List<Spy> existingSpies)
     {
          if (spyMgr.Order.NewDistrict is not null)
          {
               District = spyMgr.Order.NewDistrict;
               Order.NewDistrict = null;
          }

          switch (spyMgr.Order?.Status)
          {
               case SpyState.Registered:
                    CodeName = GetNextCodeName();
                    CodeName = spyMgr.NameCode;
                    Order.Status = (District is not null) ? SpyState.Active : SpyState.Inactive;
                    break;
               case SpyState.Inactive:
                    Order.Status = SpyState.Active;
                    break;
               case SpyState.ToBeRetired:
                    existingSpies.RemoveAll(s => s.Id == spyMgr.Id);
                    break;
               default:
                    break;
          }
          CreateReport();

          int GetNextCodeName()
          {
               int candidate = 1;
               while (existingSpies.Find(s => s.CodeName == candidate) is not null) candidate++;
               return candidate;
          }
          void CreateReport()
          {
               // Report = null;
               // if (Order.Status == SpyState.Active)
               // {
               //      DistrictStatus district = worldStatus.GetDistrict(District!);
               //      Report = district?.LastSeasonVillageReport;
               // }
          }
     }
     public SpyMgr CreateMgr()
     {
          return new SpyMgr()
          {
               Id = Id,
               NameCode = CodeName,
               District = District,
               Report = Report,
               Order = Order,
               HasChanged = false
          };
     }
}
