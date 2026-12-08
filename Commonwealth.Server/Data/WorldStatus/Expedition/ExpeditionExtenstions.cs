using Commonwealth.Shared.EconomicMgrs;

public partial class Expedition
{
    public static Expedition Create(ExpeditionMgr expeditionMgr)
    {
        return new Expedition()
        {
            Id = expeditionMgr.Id,
            Host = expeditionMgr.Host,
            NameCode = expeditionMgr.NameCode,
            Order = expeditionMgr.Order
        };
    }
    public static Expedition CreateHomeExpedition(string homeDistrict)
    {
        return new Expedition()
        {
            Id = Guid.NewGuid(),
            Host = homeDistrict,
            NameCode = 0,
            Order = new ExpeditionOrder()
            {
                ExpeditionAction = ExpeditionAction.MAINTAIN,
            }
        };
    }
    public ExpeditionMgr CreateMgr(int nationCode)
    {
        return new ExpeditionMgr()
        {
            Id = Id,
            Order = Order,
            HasChanged = false,
            Host = Host,
            OwnerId = nationCode,
            NameCode = NameCode,
        };
    }
    public void SeasonUpdate(ExpeditionMgr expeditionMgr)
    {
        switch (expeditionMgr.Order.ExpeditionAction)
        {
            case ExpeditionAction.CLAIM:
                break;
            case ExpeditionAction.MAINTAIN:
                break;
            case ExpeditionAction.SUPPORT:
                break;
            case ExpeditionAction.DISBAND:
                break;
        }
    }

}