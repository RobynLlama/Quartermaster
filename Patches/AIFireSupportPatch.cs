using System;
using HarmonyLib;
using Quartermaster.Systems.Loadouts;
using Quartermaster.Utils;

namespace Quartermaster.Patches;

internal static class FireSupportReduction
{
  public static int AirstrikeTimeMod = 2;

  internal static void WarnPlayerAboutStrike(Faction strikeOrigin, string strikeDescription)
  {
    LogInfo($"Strike Spoiler | {strikeOrigin}, {strikeDescription}");

    //Check if the player has a radio of some sort
    if (!RadioManager.Instance.RadioPRR9Owned && WeaponManager.Instance.SecondaryWeapon != (int)SecondaryWeapon.PCR_25_Radio)
    {
      LogInfo($"Can't warn player about {strikeDescription}, no radio");
      return;
    }

    if (Utilities.GetPlayerFaction() == strikeOrigin)
    {
      RadioUI.Instance.IncomingAircraftRadioMsg($"Friendly {strikeDescription}");
      return;
    }

    int radioSkill = (int)SkillManager.Instance.RadioOperator;
    int successChance = 200 + (radioSkill * 5);

    if (Utilities.D1000Roll(successChance))
    {
      RadioUI.Instance.IncomingAircraftRadioMsg($"Intercepted Intel: enemy {strikeDescription}!");
      SkillsUI.Instance.SkillGainDisplay("RadioOperator+");
      SkillManager.Instance.RadioOperator++;
    }
    else
      LogInfo("Strike Spoiler | Player failed check");
  }

  #region Fire Support

  [HarmonyPatch(typeof(FirebaseArtilleryManager), nameof(FirebaseArtilleryManager.RequestFiresupportAI)), HarmonyPostfix]
  internal static void AIRequestFireSupportUS()
  {
    WarnPlayerAboutStrike(Faction.UNITED_STATES, "artillery support, take cover");
  }

  [HarmonyPatch(typeof(FirebaseArtilleryManagerVC), nameof(FirebaseArtilleryManagerVC.RequestArtilleryStrikeNPC)), HarmonyPrefix]
  internal static void AIRequestFireSupportVC()
  {
    if (FirebaseArtilleryManagerVC.Instance.ArtilleryStrikeGlobalNPCReady)
      WarnPlayerAboutStrike(Faction.VIETNAM_REBELS, "artillery barrage, hunker down");
  }

  #endregion

  #region US Air Strikes

  [HarmonyPatch(typeof(AirForceManagerUSA), nameof(AirForceManagerUSA.RequestAC47SpookyAI)), HarmonyPostfix]
  internal static void AIRequestSpookyUS()
  {
    WarnPlayerAboutStrike(Faction.UNITED_STATES, "AC47 Spooky on site");
    AirForceManagerUSA.Instance.AC47SpookyCooldownTimeAI = AirForceManagerUSA.Instance.AC47SpookyCooldownTimeMax * AirstrikeTimeMod;
  }

  [HarmonyPatch(typeof(AirForceManagerUSA), nameof(AirForceManagerUSA.RequestNaplmAirstrikeAI)), HarmonyPrefix]
  internal static bool AIRequestNapalmUS()
  {
    //We're outta napalm
    AirForceManagerUSA.Instance.NapalmCooldownTimeAI = 1_000_000;
    return false;
  }

  [HarmonyPatch(typeof(AirForceManagerUSA), nameof(AirForceManagerUSA.AirstrikeB52ExecuteAI)), HarmonyPrefix]
  internal static bool AIRequestB52()
  {
    //We're outta B52s
    return false;
  }

  [HarmonyPatch(typeof(AirForceManagerUSA), nameof(AirForceManagerUSA.RequestDiveBombAirstrikeAI)), HarmonyPostfix]
  internal static void AIRequestDiveBombUS()
  {
    WarnPlayerAboutStrike(Faction.UNITED_STATES, "dive bombers nearby");
    AirForceManagerUSA.Instance.DivebombCooldownTimeAI = AirForceManagerUSA.Instance.AirstrikeCooldownMax * 2;
  }

  [HarmonyPatch(typeof(AirForceManagerUSA), nameof(AirForceManagerUSA.RequestClusterAirstrikeAI)), HarmonyPostfix]
  internal static void AIRequestClusterBombUS()
  {
    WarnPlayerAboutStrike(Faction.UNITED_STATES, "cluster bomb strike nearby");
    AirForceManagerUSA.Instance.ClusterCooldownTimeAI = AirForceManagerUSA.Instance.ClusterCooldownAIMax * 2;
  }

  #endregion

  #region Vietnam Rebels
  [HarmonyPatch(typeof(AirForceManagerVC), nameof(AirForceManagerVC.SpawnAN2Bomber)), HarmonyPostfix]
  internal static void SpawnAN2Bomber()
  {
    WarnPlayerAboutStrike(Faction.VIETNAM_REBELS, "AN2 Bomber patrolling");
  }
  #endregion
}
