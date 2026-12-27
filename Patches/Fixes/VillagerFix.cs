using System.Text;
using HarmonyLib;

namespace Quartermaster.Patches;

internal static class VillagerFix
{
  [HarmonyPatch(typeof(SoldierMotor), nameof(SoldierMotor.OnEnable)), HarmonyPostfix]
  internal static void AssignVillageToVillager(SoldierMotor __instance)
  {
    if (GameManager.Instance.InUSA || GameManager.Instance.InHawaii)
      return;

    if (__instance.Civilian && __instance.Village == null)
    {
      var village = VillageManager.Instance.FindNearestVillage(__instance.transform.position);
      if (village is null)
        return;

      if ((village.transform.position - __instance.transform.position).sqrMagnitude > 160000f)
        return;

      __instance.Village = village;
    }
  }
}
