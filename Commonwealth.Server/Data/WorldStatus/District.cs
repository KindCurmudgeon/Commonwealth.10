using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;
using Commonwealth.Server.Parameters;
using Commonwealth.Server.Utilities;
using Commonwealth.Shared.Common;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.Data;

public partial class District
{
    public Guid Id {get;set;}
    public required string Name { get; set; }
    public int Population { get; set; } // Season
    public int DeltaPopulation { get; set; }// Season
    public int Owner { get; set; }// Season
    public List<Village> Villages {get;set;} = [];
    public List<Expedition> Expeditions { get; set; } = []; 
    public List<Asset> Goods { get; set; } = [];// Season
    public FoodMetrics FoodMetrics { get; set; } = default!;// Season
    public int StaffAvailable { get; set; } // Season
    public Report? LastSeasonGoodsReport { get; set; } // Season
    public Report? LastSeasonVillageReport { get; set; } // Season
   
    [JsonConstructor] public District() { }


}


