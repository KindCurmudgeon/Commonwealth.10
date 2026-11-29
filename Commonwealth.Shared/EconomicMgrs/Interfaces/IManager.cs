using Commonwealth.Shared.Common;
namespace Commonwealth.Shared.EconomicMgrs;

public interface IManager
{
    public string? Name { get; }
    public List<string> Adjustments { get; set; }


}


