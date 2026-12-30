using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class CantinaSystemPatches
{
  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.DrinkWaterFromCantina)), HarmonyPrefix]
  internal static void DrinkWaterPre()
  {
    CantinaSystem.UpdateCantinaPCT();

    if (!CantinaSystem.CanDrinkWater)
      return;

    CantinaSystem.DrinkFromCantina();
  }

  [HarmonyPatch(typeof(PlayerMotor), nameof(PlayerMotor.Update)), HarmonyPostfix]
  internal static void FillCantinaFromWaterSource(PlayerMotor __instance)
  {
    if (!CantinaSystem.CantinaNeedsRefill)
      return;

    if (__instance.Swimming || __instance.transform.position.y < 0f)
      CantinaSystem.RefillCantina();
  }

  [HarmonyPatch(typeof(JerryCanWaterSupply), nameof(JerryCanWaterSupply.RefillCantinaWater)), HarmonyPrefix]
  internal static bool RefillCantinaFromJerrycan()
  {
    if (CantinaSystem.CantinaNeedsRefill)
      CantinaSystem.RefillCantina();

    return false;
  }
}
