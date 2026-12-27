using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal class NoSaveSystemPatches
{
  [HarmonyPatch(typeof(StartManager), nameof(StartManager.DelayedClear)), HarmonyPostfix]
  internal static void ClearDataForNewGame()
  {
    //reset systems on new game since the save system won't be here to do it
    VitalitySystem.ResetSystem();
    CantinaSystem.ResetSystem();
  }

  [HarmonyPatch(typeof(LoadManager), nameof(LoadManager.LoadGameCSA))]
  [HarmonyPatch(typeof(LoadManager), nameof(LoadManager.LoadGameUnion))]
  [HarmonyPostfix]
  internal static void GameIsBeingLoaded()
  {
    //reset systems on load since the save system won't do it
    VitalitySystem.ResetSystem();
    CantinaSystem.ResetSystem();
  }
}
