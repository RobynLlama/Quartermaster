using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class UIChanges
{
  [HarmonyPatch(typeof(GameMainUI), nameof(GameMainUI.HealthUpdate)), HarmonyPostfix]
  internal static void HealthUIPost()
  {
    GameMainUI.Instance.Health.text +=
      $" ({VitalitySystem.GetSurvivalPctString()})";
  }
}
