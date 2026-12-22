using HarmonyLib;
using Quartermaster.Systems;
using UnityEngine.SceneManagement;

namespace Quartermaster.Patches;

internal static class PlayerDefeatPatches
{
  [HarmonyPatch(typeof(HospitalManager), nameof(HospitalManager.DelayedHospitalText)), HarmonyPostfix]
  internal static void PlayerResAtHospital()
  {
    LoadoutSystem.PlayerResAtHospital();

    if (VitalitySystem.IsDeathPermanent())
    {
      LogInfo("Player is permanently dead, quit");
      SceneManager.LoadScene("StartMenu");
      return;
    }

    //Player needed hospital treatment to survive and loses between
    //5 - 7 vitality plus damages max vitality
    VitalitySystem.VitalityChange(-5);
    VitalitySystem.RandomVitalityChange(-2, 333);
    VitalitySystem.DamageMaxVitality();
  }


  [HarmonyPatch(typeof(HospitalManager), nameof(HospitalManager.DelayedReviveText))]
  internal static void PlayerResAfield()
  {
    //If the player is revived afield then the wounds were not bad enough
    //to kill, hence why the allies were able to stabilize them so they
    //never die here but they do take vitality damage
    VitalitySystem.VitalityChange(-4);
    VitalitySystem.DamageMaxVitality();
  }
}
