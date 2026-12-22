using HarmonyLib;
using Quartermaster.Systems;

namespace Quartermaster.Patches;

internal static class PlayerConsumptionPatches
{
  #region Positive
  [HarmonyPatch(typeof(JankyBar), nameof(JankyBar.JankyBarEatingDone)), HarmonyPostfix]
  internal static void ConsumeJankyBar()
  {
    //50% chance the power of Janky Bar invigorates you
    VitalitySystem.RandomVitalityChange(1, 500);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.DrinkWaterFromCantina)), HarmonyPrefix]
  internal static void DrinkWater()
  {
    //no water, drink would fail
    if (RationsManager.Instance.CantinaWaterPct < 10f)
      return;

    //we're not actually thirsty so no vitality
    if (RationsManager.Instance.HydrationPct > 0.75f)
      return;

    //gain vitality 12.5% of the time
    VitalitySystem.RandomVitalityChange(1);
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
    if (VitalitySystem.RandomVitalityChange(-2, 25))
      VitalitySystem.RandomDamageMaxVitality(275);
  }

  [HarmonyPatch(typeof(RationsManager), nameof(RationsManager.ODSleepFadeFromBlack)), HarmonyPrefix]
  internal static void Overdose()
  {
    if (!RationsManager.Instance.Overdosing)
      return;

    //overdosing is very bad for you
    VitalitySystem.VitalityChange(-5);
    VitalitySystem.DamageMaxVitality();
    VitalitySystem.RandomDamageMaxVitality(250);
  }
  #endregion
}
