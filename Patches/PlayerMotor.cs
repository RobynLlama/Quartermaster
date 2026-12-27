using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class PlayerMotorPatches
{
  [HarmonyPatch(typeof(PlayerMotor), nameof(PlayerMotor.Update)), HarmonyPostfix]
  internal static void UpdatePostfix(PlayerMotor __instance)
  {
    if (!CantinaSystem.CantinaNeedsRefill)
      return;

    if (__instance.Swimming || __instance.transform.position.y < 0f)
      CantinaSystem.RefillCantina();
  }
}
