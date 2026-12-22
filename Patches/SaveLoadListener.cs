using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class SaveLoadPatches
{
  [HarmonyPatch(typeof(LoadManager), nameof(LoadManager.LoadGameCSA))]
  [HarmonyPatch(typeof(LoadManager), nameof(LoadManager.LoadGameUnion))]
  [HarmonyPostfix]
  internal static void GameIsBeingLoaded()
  {
    LogInfo("Game is being loaded");
    VitalitySystem.ResetSystem();
  }
}
