using HarmonyLib;
using Quartermaster.Systems;
using Quartermaster.Systems.Saving;

namespace Quartermaster.Patches;

internal static class SaveSystemPatches
{
  [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.SaveToDisk))]
  [HarmonyPostfix]
  internal static void SaveGame()
  {
    VitalitySystem.Save();
    SaveSystem.SaveGameNow();
  }

  [HarmonyPatch(typeof(StartManager), nameof(StartManager.DelayedClear)), HarmonyPostfix]
  internal static void ClearDataForNewGame()
  {
    //LogInfo("New game clear called");
    SaveSystem.NewGame();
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
    SaveSystem.LoadGameNow();
  }
}
