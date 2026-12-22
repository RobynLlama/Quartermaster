using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class PlayerDefeatPatches
{
  [HarmonyPatch(typeof(HospitalManager), nameof(HospitalManager.DelayedHospitalText)), HarmonyPostfix]
  internal static void PlayerResAtHospital() =>
    LoadoutSystem.PlayerResAtHospital();
}
