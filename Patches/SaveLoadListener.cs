using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class SaveLoadPatches
{
  [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.SaveToDisk))]
  [HarmonyPostfix]
  internal static void SaveGame()
  {
    VitalitySystem.Save();
  }

  [HarmonyPatch(typeof(StartManager), nameof(StartManager.DelayedClear)), HarmonyPostfix]
  internal static void ClearDataForNewGame()
  {
    //LogInfo("New game clear called");
    VitalitySystem.ResetSystem();
    CantinaSystem.ResetSystem();
  }

  [HarmonyPatch(typeof(LoadManager), nameof(LoadManager.LoadGameCSA))]
  [HarmonyPatch(typeof(LoadManager), nameof(LoadManager.LoadGameUnion))]
  [HarmonyPostfix]
  internal static void GameIsBeingLoaded()
  {
    //LogInfo("Game is being loaded");
    VitalitySystem.ChangeSlot();
    CantinaSystem.ResetSystem();
  }
}
