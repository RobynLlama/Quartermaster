using HarmonyLib;
using Quartermaster.Systems;
using Quartermaster.Systems.Loadouts;
using UnityEngine.SceneManagement;

namespace Quartermaster.Patches;

internal static class PlayerDefeatPatches
{
  [HarmonyPatch(typeof(HospitalManager), nameof(HospitalManager.DelayedHospitalText)), HarmonyPrefix]
  internal static bool PlayerResAtHospital()
  {
    if (VitalitySystem.IsPlayerDead())
    {
      LogInfo("Player is permanently dead, quit");
      SceneManager.LoadScene("StartMenu");
      return false;
    }

    LoadoutSystem.PlayerResAtHospital();

    //Player needed hospital treatment to survive
    VitalitySystem.VitalityChange(-100, -75);
    VitalitySystem.DamageMaxVitality(25);
    return true;
  }


  [HarmonyPatch(typeof(HospitalManager), nameof(HospitalManager.DelayedReviveText))]
  internal static void PlayerResAfield()
  {
    //If the player is revived afield then the wounds were not bad enough
    //to kill, hence why the allies were able to stabilize them so they
    //never die here but they do take vitality damage
    VitalitySystem.VitalityChange(-35, -25);
    VitalitySystem.DamageMaxVitality(10);
  }
}
