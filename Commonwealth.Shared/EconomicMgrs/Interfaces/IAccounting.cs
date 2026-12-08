using Commonwealth.Shared.Common;

namespace Commonwealth.Shared.EconomicMgrs;
public interface IAccounting 
{
    public List<Asset> Initial { get; }
    public List<Asset> Trading { get; }
    public List<Asset> Food { get; }
    public List<Asset> Villages { get; }
    public List<Asset> Production { get; }
    public List<Asset> Spying { get; }
    public List<Asset> Final { get; }
    public int StaffRemaining { get; }
    public bool ConsumeGoods(string accountName, List<Asset> amount);
    public bool ConsumeStaff(int amount);
    public bool AddGoods(string account, List<Asset> goods);
    public void AccountingReset();
    public void AccountingInit(List<Asset> initialGoods, int staffAvailable);   
}