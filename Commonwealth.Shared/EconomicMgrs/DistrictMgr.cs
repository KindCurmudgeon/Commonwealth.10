using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json.Serialization;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Shared.EconomicMgrs;

public class DistrictMgr : Accounting, IEconActivity
{
    //   public bool HasChanged { get; set; } = false;
    public required string Name { get; set; }
    public Report? LastSeasonGoodsReport { get; set; }
    public Report? LastSeasonVillageReport { get; set; }
    public List<string> Adjustments { get; set; } = [];
    public int? Owner { get; set; }
    public int Population { get; set; }
    public List<string> AllowedVillages { get; set; } = [];
    public required FoodMetrics FoodMetrics { get; set; }
    public int StaffAvailable { get; set; }
    public int ForeignVillageCount { get; set; }
    public List<VillageMgr> VillageMgrs {get;set;} = [];

    [JsonConstructor] public DistrictMgr() { }
    [SetsRequiredMembers]
    public DistrictMgr(string name, List<Asset> goods, FoodMetrics foodMetrics, int staffAvailable, List<VillageMgr> villageMgrs) : base(goods, staffAvailable)
    {
        Name = name;
        FoodMetrics = foodMetrics;
        StaffAvailable = staffAvailable;
        VillageMgrs = villageMgrs;
    }
    public void Reset()
    {
        ResetEconActivity(StaffAvailable);
    }
    public Report CreateGoodsReport(string? appendix, List<string> goodNames)
    {
        Report report = new Report($"{Name} Goods - {appendix}");
        switch (FoodMetrics?.FoodStatus)
        {
            case FoodStatus.RATIONING:
                report.AddTextEntry("Food Rationing is in Effect!");
                break;
            case FoodStatus.FAMINE:
                report.AddTextEntry("FAMINE!!!");
                break;
        }
        ReportTableData tableData = new ReportTableData("Activity")
        {
            FirstHeading = "",
            ColumnHeadings = goodNames,
            RowDatas = CreateTableRows(goodNames)
        };
        report.AddTable(tableData);
        return report;
    }
    public Report CreateVillageReport(string? appendix)
    {
        Report report = new Report($"{Name} Villages - {appendix}");
        report.AddTextEntry($"Population: {Population}");
        int unemployed = Population - StaffRemaining;
        if (Population > 0)
        {
            int pcu = (int)(unemployed / Population) * 100;
            report.AddTextEntry($"Unemployed: {unemployed}  ({pcu}%)");
        }
        return report;
    }

    public List<Asset> GetDistrictNeed(List<VillageMgr> myVillagesHere, EconMath econMath)
    {
        return econMath.GetDistrictNeed(this, myVillagesHere);
    }

    // public void HandlePopulationConsumption(EconMath econMath)
    // {
    //     List<Asset> foodConsumed = FoodMetrics.AllocatedFoodConsumed;
    //     ConsumeGoods(nameof(EconActivity.Food), foodConsumed);
    // }
    // public void HandleVillageTransactions(EconomicMgr econMgr, EconMath econMath)
    // {
    //     List<VillageMgr> prioritizedMgrs = GatherAndPrioritizeVillageMgrsHere();
    //     foreach (VillageMgr mgr in prioritizedMgrs) mgr.Activation(this, econMgr, econMath);
    //     foreach (VillageMgr mgr in prioritizedMgrs) mgr.Operation(this, econMgr, econMath);
    //     foreach (VillageMgr mgr in prioritizedMgrs) {
    //         Console.WriteLine($"Constuction Build Before: {mgr.Order.Build}");
    //         mgr.Construction(this, econMgr, econMath);
    //         Console.WriteLine($"Constuction Build After: {mgr.Order.Build}");
    //     }
    //     foreach (VillageMgr mgr in prioritizedMgrs) mgr.Production(this, econMgr, econMath);

    //     List<VillageMgr> GatherAndPrioritizeVillageMgrsHere()
    //     {
    //         List<VillageMgr> priority = [];
    //         List<VillageMgr> villagesHere = econMgr.AllVillageMgrs.Here(Name);
    //         priority = villagesHere.OwnedBy(Owner ?? 0);
    //         priority = priority.OrderByDescending(vm => vm.Order.PremiumWages).ToList();
    //         List<VillageMgr> remaining = villagesHere.Except(priority).ToList();
    //         remaining = remaining.OrderByDescending(vm => vm.Order.PremiumWages).ToList();
    //         priority.AddRange(remaining);
    //         return priority;
    //     }
    // }
}
// public partial class DistrictInfo : EconActivity
// {
//     public int? Owner { get; set; }
//     public int? Population { get; set; }
//     public List<string>? AllowedVillages { get; set; }
//     public FoodMetrics? FoodMetrics { get; set; }
//     public int StaffAvailable { get; set; }
//     public int ForeignVillageCount { get; set; }

//     [JsonConstructor] public DistrictInfo(){}
//     [SetsRequiredMembers] public DistrictInfo(List<Asset>? goods) 
//                         : base(goods) { }

// }
public class FoodMetrics
{
    public List<Asset> AllocatedFoodConsumed { get; set; } = [];
    public double SeasonsOfFood { get; set; }
    public double ProductionCapacity { get; set; }
    public FoodStatus FoodStatus { get; set; }
    public int FoodNeeded { get; set; }
    public int FoodConsumed { get; set; }
    public string? Summary { get; set; }
    [JsonConstructor] public FoodMetrics() { }

}
public enum FoodStatus
{
    NONE = 0,
    OK = 1,
    [Description("Food Rationing")] RATIONING = 2,
    [Description("Famine")] FAMINE = 3
}
public partial class EconomicMgr
{
    public static void HandleFoodConsumption(DistrictMgr mgr)
    {
        List<Asset> foodConsumed = mgr.FoodMetrics.AllocatedFoodConsumed;
        mgr.ConsumeGoods(nameof(Accounting.Food), foodConsumed);
    }

}



