

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using Commonwealth.Shared.EconomicMgrs;
using Commonwealth.Shared.EndpointDTOs;

namespace Commonwealth.Client.ClientEconomics;

// public partial class ClientEconomicMgr : EconomicMgr
// {
//     public InfoPackage InfoPackage { get; set; } = default!;
//     public NationMgr NationMgr { get; set; } = default!;
//     public IEconMath EconMath {get;set;} = default!;


//     [SetsRequiredMembers]
//     public ClientEconomicMgr(MgrPackage mgrPackage, InfoPackage infoPackage, IEconMath econMath)
//     {
//         InfoPackage = infoPackage;
//         EconParms = infoPackage.EconParms;
//         NationMgr = mgrPackage.NationMgr;
//         AllNationMgrs = new List<NationMgr>() { NationMgr };
//         AllDistrictMgrs = mgrPackage.OwnedDistrictMgrs;
//         AllDistrictMgrs.AddRange(mgrPackage.ExpansionDistrictMgrs);
//         AllVillageMgrs = mgrPackage.OwnedVillageMgrs;
//         AllTradeMgrs = mgrPackage.TradeMgrs;
//         AllSpyMgrs = mgrPackage.SpyMgrs;
//         MarketPrices = infoPackage.MarketPrices ?? [];

//         EconMath = econMath;
//     }
// }
