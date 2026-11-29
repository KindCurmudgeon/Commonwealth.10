

using Commonwealth.Server.Data;
using Commonwealth.Shared.EconomicMgrs;

namespace Commonwealth.Server.MgrFactory;

// public static class ExpeditionMgrFactory
// {
//     public static List<ExpeditionMgr> AssembleExpeditionMgrs(this Nation nation)
//     {
//         List<ExpeditionMgr> mgrs = [];
//         foreach (Expedition expedition in nation.Expeditions)
//         {
//             ExpeditionMgr expeditionMgr = CreateMgr(expedition.Order, nation.Identity.NationCode);
//             mgrs.Add(expeditionMgr);
//         }
//         return mgrs;
//     }
//     public static ExpeditionMgr CreateMgr(this ExpeditionOrder order, int nationCode)
//     {
//         return new ExpeditionMgr(order, nationCode, false);
//     }
// }