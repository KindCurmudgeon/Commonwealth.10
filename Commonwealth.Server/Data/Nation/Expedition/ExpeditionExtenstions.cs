using Commonwealth.Shared.EconomicMgrs;

public partial class Expedition
{
    public Expedition Create(ExpeditionMgr expeditionMgr)
    {
        return new Expedition()
        {
            Id = expeditionMgr.Id,
            District = expeditionMgr.District,
            NameCode = expeditionMgr.NameCode,
            Order = expeditionMgr.Order
        };

    }
    public ExpeditionMgr CreateMgr(int nationCode)
    {
        return new ExpeditionMgr()
        {
            Id = Id,
            Order = Order,
            HasChanged = false,
            District = District,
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
            case ExpeditionAction.RETURN:
                break;
        }
    }

}