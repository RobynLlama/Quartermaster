using HarmonyLib;
using Quartermaster.Systems.Saving;

namespace Quartermaster.Patches;

internal static class SaveSystemPatches
{
  [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.SaveToDisk))]
  [HarmonyPostfix]
  internal static void SaveGame()
  {
    SaveSystem.SaveGameNow();
  }

  [HarmonyPatch(typeof(LoadManager), nameof(LoadManager.LoadGameCSA))]
  [HarmonyPatch(typeof(LoadManager), nameof(LoadManager.LoadGameUnion))]
  [HarmonyPostfix]
  internal static void GameIsBeingLoaded()
  {
    SaveSystem.LoadGameNow();
  }
}
