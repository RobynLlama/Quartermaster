using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class PlayerConsumptionPatches
{
  [HarmonyPatch(typeof(JankyBar), nameof(JankyBar.JankyBarEatingDone)), HarmonyPostfix]
  internal static void ConsumeJankyBar()
  {
    VitalitySystem.VitalityBonus(1);
  }
}
