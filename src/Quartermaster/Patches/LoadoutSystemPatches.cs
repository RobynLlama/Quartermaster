using HarmonyLib;
using Quartermaster.Systems.Loadouts;

namespace Quartermaster.Patches;

internal static class LoadoutSystemPatches
{
  [HarmonyPatch(typeof(HospitalManager), nameof(HospitalManager.DelayedHospitalText)), HarmonyPrefix]
  internal static void PlayerResAtHospital()
  {
    LoadoutSystem.PlayerResAtHospital();
  }
}
