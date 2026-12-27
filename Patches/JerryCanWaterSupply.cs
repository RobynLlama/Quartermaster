using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal class JerrycanWaterSupplyPatches
{
  [HarmonyPatch(typeof(JerryCanWaterSupply), nameof(JerryCanWaterSupply.RefillCantinaWater)), HarmonyPrefix]
  internal static bool RefillCantinaFromJerrycan()
  {
    if (CantinaSystem.CantinaNeedsRefill)
      CantinaSystem.RefillCantina();

    return false;
  }
}
