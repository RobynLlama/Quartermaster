using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class PlayerConsumptionPatches
{
  #region Positive
  [HarmonyPatch(typeof(JankyBar), nameof(JankyBar.JankyBarEatingDone)), HarmonyPostfix]
  internal static void ConsumeJankyBar()
  {
    VitalitySystem.VitalityChange(1);
    //45% chance the power of Janky Bar invigorates you
    VitalitySystem.RandomVitalityChange(2, 450);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.DrinkWaterFromCantina)), HarmonyPrefix]
  internal static void DrinkWater()
  {
    //no water, drink would fail
    if (RationsManager.Instance.CantinaWaterPct < 10f)
      return;

    //marginal vitality gain if we're not thirsty enough
    if (RationsManager.Instance.HydrationPct > 0.76f)
    {
      VitalitySystem.RandomVitalityChange(1);
      return;
    }


    VitalitySystem.VitalityChange(1);
    VitalitySystem.RandomVitalityChange(1);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.EatingCompleted)), HarmonyPrefix]
  internal static void EatCookedMeat()
  {
    //only gain vitality if hungry
    if (PlayerStats.Instance.Hunger < 0.32f)
      return;

    VitalitySystem.VitalityChange(1);
    VitalitySystem.RandomVitalityChange(1, 450);
  }

  [HarmonyPatch(typeof(PlayerMotor), nameof(PlayerMotor.RationEat)), HarmonyPrefix]
  internal static void EatRation()
  {
    //no rations
    if (PlayerMotor.Instance.Rations == 0)
      return;

    //only gain marginal vitality if not hungry
    if (PlayerStats.Instance.Hunger < 0.32f)
    {
      VitalitySystem.RandomVitalityChange(1, 180);
      return;
    }


    VitalitySystem.VitalityChange(1);
    VitalitySystem.RandomVitalityChange(1, 180);
  }

  [HarmonyPatch(typeof(PlayerMotor), nameof(PlayerMotor.EatFoodComplete)), HarmonyPrefix]
  internal static void EatVendorFood()
  {
    //only gain vitality if hungry
    if (PlayerStats.Instance.Hunger < 0.32f)
      return;

    VitalitySystem.VitalityChange(1);
    VitalitySystem.RandomVitalityChange(1, 575);
  }
  #endregion

  #region Negative
  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.SmokeCigarettes)), HarmonyPostfix]
  internal static void SmokeCig()
  {
    //0.25*0.125 ~3.1% or approx 3226 cigarettes to drain vitality completely
    if (VitalitySystem.RandomVitalityChange(-2, 250))
      VitalitySystem.RandomDamageMaxVitality(125);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.BeerHydration)), HarmonyPostfix]
  internal static void DrinkBeer()
  {
    //About 6400 beers to damage vitality to 0
    if (VitalitySystem.RandomVitalityChange(-1, 125))
      VitalitySystem.RandomDamageMaxVitality(125);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.KetamoanEffectOver)), HarmonyPostfix]
  internal static void TakeK()
  {
    //about 728 K pills will do you
    if (VitalitySystem.RandomVitalityChange(-2, 275))
      VitalitySystem.RandomDamageMaxVitality(500);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.SyringeEffects)), HarmonyPostfix]
  internal static void TakeMorphine()
  {
    //1455 injections on average
    if (VitalitySystem.RandomVitalityChange(-2, 250))
      VitalitySystem.RandomDamageMaxVitality(275);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.ODSleepFadeFromBlack)), HarmonyPrefix]
  internal static void SleepOrOverdose()
  {
    if (!RationsManager.Instance.Overdosing)
    {
      //sleeping is good for you
      VitalitySystem.VitalityChange(2);
      VitalitySystem.RandomVitalityChange(1, 185);
      return;
    }

    //overdosing is very bad for you
    VitalitySystem.VitalityChange(-5);
    VitalitySystem.DamageMaxVitality();
    VitalitySystem.RandomDamageMaxVitality(250);
  }
  #endregion
}
