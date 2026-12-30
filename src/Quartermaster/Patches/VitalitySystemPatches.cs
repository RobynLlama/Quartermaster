using HarmonyLib;
using Quartermaster.Systems;
using Quartermaster.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Quartermaster.Patches;

internal static class VitalitySystemPatches
{
  [HarmonyPatch(typeof(HealthUI), nameof(HealthUI.Awake)), HarmonyPostfix]
  internal static void VitalityPanelAddon()
  {
    var parent = HealthUI.Instance.gameObject.transform.Find("HealthMainUI").gameObject;
    var textPref = parent.transform.Find("WaterSlider/TextLeft").gameObject;
    var vitalityPanel = new GameObject("Vitality Panel");
    vitalityPanel.transform.SetParent(parent.transform, false);
    vitalityPanel.transform.localPosition = new(0, 160, 0);
    var textInst = Object.Instantiate(textPref, vitalityPanel.transform);
    var textItem = textInst.GetComponent<Text>();
    textItem.rectTransform.sizeDelta = new(450, 30);
    textItem.rectTransform.pivot = new(0f, 0.5f);
    textItem.transform.localPosition = new(-280f, -10f, 0f);
    textItem.text = "Vitality: ";
    textItem.color = new(1f, 0.66f, 0.68f, 1f);
    VitalitySystem.VitalityTextArea = textItem;
    VitalitySystem.ClampVitality();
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

  [HarmonyPatch(typeof(HospitalManager), nameof(HospitalManager.DelayedHospitalText)), HarmonyPrefix]
  internal static bool PlayerResAtHospital()
  {
    if (VitalitySystem.IsPlayerDead())
    {
      LogInfo("Player is permanently dead, quit");
      SceneManager.LoadScene("StartMenu");
      return false;
    }

    //Player needed hospital treatment to survive
    VitalitySystem.VitalityChange(-100, -75);
    VitalitySystem.DamageMaxVitality(25);
    return true;
  }

  #region Consumables
  [HarmonyPatch(typeof(JankyBar), nameof(JankyBar.JankyBarEatingDone)), HarmonyPostfix]
  internal static void ConsumeJankyBar()
  {
    QuickTextUI.Instance.SetText("Yummy!");
    VitalitySystem.VitalityChange(25, 50);
    if (Utilities.D1000Roll(150))
      VitalitySystem.VitalityChange(10, 20);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.DrinkWaterFromCantina)), HarmonyPrefix]
  internal static void DrinkWaterPre()
  {
    if (RationsManager.Instance.CantinaWaterPct < 10f)
      return;

    //marginal vitality gain if we're not thirsty enough
    if (RationsManager.Instance.HydrationPct > 90f)
    {
      QuickTextUI.Instance.SetText("You weren't thirsty");
      VitalitySystem.VitalityChange(2, 10);
      return;
    }

    VitalitySystem.VitalityChange(10, 25);
    return;
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.DrinkWaterFromCantina)), HarmonyPostfix]
  internal static void DrinkWaterPost()
  {
    CantinaSystem.UpdateRationsSubMenu();
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.EatingCompleted)), HarmonyPrefix]
  internal static void EatCookedMeat()
  {
    //Since you have to hunt for meat its fine to get
    //a little vitality even if you're full
    if (PlayerStats.Instance.Hunger < 0.05f)
    {
      QuickTextUI.Instance.SetText("You weren't hungry");
      VitalitySystem.VitalityChange(10, 20);
      return;
    }

    VitalitySystem.VitalityChange(20, 40);
  }

  [HarmonyPatch(typeof(PlayerMotor), nameof(PlayerMotor.RationEatComplete)), HarmonyPrefix]
  internal static void EatRation()
  {
    //only gain marginal vitality if not hungry
    if (PlayerStats.Instance.Hunger < 0.10f)
    {
      QuickTextUI.Instance.SetText("You weren't hungry");
      VitalitySystem.VitalityChange(2, 5);
      return;
    }

    VitalitySystem.VitalityChange(10, 20);
  }

  [HarmonyPatch(typeof(PlayerMotor), nameof(PlayerMotor.EatFoodComplete)), HarmonyPrefix]
  internal static void EatVendorFood()
  {
    //vendor food is very lenient because you pay for it
    if (PlayerStats.Instance.Hunger < 0.05f)
    {
      QuickTextUI.Instance.SetText("You weren't hungry");
      VitalitySystem.VitalityChange(10, 15);
      return;
    }

    VitalitySystem.VitalityChange(35, 75);
  }

  [HarmonyPatch(typeof(Bed), nameof(Bed.SleepSkillGains)), HarmonyPostfix]
  internal static void PlayerSleep()
  {
    VitalitySystem.VitalityChange(25, 50);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.SmokeCigarettes)), HarmonyPostfix]
  internal static void SmokeCig()
  {
    if (RationsManager.Instance.SpecialCigarettes > 0)
    {
      //smoking special ciggy
      VitalitySystem.VitalityChange(3, 15);
      if (Utilities.D1000Roll(100))
        VitalitySystem.DamageMaxVitality(1);
    }
    else
    {
      //normal ciggy
      VitalitySystem.VitalityChange(2, 10);
      if (Utilities.D1000Roll(100))
        VitalitySystem.DamageMaxVitality(2);
    }

  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.BeerHydration)), HarmonyPostfix]
  internal static void DrinkBeer()
  {
    if (HeartBreath.Instance.Beers < 7)
      VitalitySystem.VitalityChange(5, 7);
    else
    {
      if (Utilities.D1000Roll(450))
      {
        QuickTextUI.Instance.SetText("Ugh, that one didn't go down well");
        VitalitySystem.DamageMaxVitality(2);
      }
      else
        VitalitySystem.VitalityChange(1, 5);
    }
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.KetamoanEffectOver)), HarmonyPostfix]
  internal static void TakeK()
  {
    //K Pills trade max vitality to keep you alive
    VitalitySystem.VitalityChange(50, 100);
    if (Utilities.D1000Roll(100))
    {
      QuickTextUI.Instance.SetText("I should be careful with this stuff");
      VitalitySystem.DamageMaxVitality(10);
    }
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.SyringeEffects)), HarmonyPostfix]
  internal static void TakeMorphine()
  {
    if (Utilities.D1000Roll(100))
    {
      QuickTextUI.Instance.SetText("I should be careful with this stuff");
      VitalitySystem.VitalityChange(-10);
      VitalitySystem.DamageMaxVitality(5);
    }
    else
    {
      VitalitySystem.VitalityChange(35, 70);
    }
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.ODFadeBlackTexOff)), HarmonyPostfix]
  internal static void MildOverdose()
  {
    //slept it off but still bad for you
    VitalitySystem.VitalityChange(-50, -25);
    VitalitySystem.DamageMaxVitality(10);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.ODdeath)), HarmonyPostfix]
  internal static void SevereOverdose()
  {
    //overdosing is very bad for you
    VitalitySystem.VitalityChange(-75);
    VitalitySystem.DamageMaxVitality(30);
  }
  #endregion
}
