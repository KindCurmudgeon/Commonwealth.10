
using Commonwealth.Shared.EconomicMgrs;

public static class ExpeditionMgrFactory
{
    public static ExpeditionMgr CreateNew(int nationCode)
    {
        ExpeditionOrder order = new ExpeditionOrder(string.Empty) {};
        return new ExpeditionMgr(order, nationCode, isNew: true) { };
    }
}