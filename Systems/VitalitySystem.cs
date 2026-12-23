using System;
using UnityEngine.UI;

namespace Quartermaster.Systems;

public static partial class VitalitySystem
{
  public static int VitalityStat { get; private set; } = 75;
  public static int MaxVitalityStat { get; private set; } = 100;
  internal static Text VitalityTextArea;

  public static void ResetSystem()
  {
    VitalityStat = 75;
    MaxVitalityStat = 100;
    ClampVitality();
  }

  internal static void ClampVitality()
  {
    VitalityStat = Math.Clamp(VitalityStat, 0, MaxVitalityStat);

    if (VitalityTextArea == null)
    {
      //LogInfo("Text area is null but ClampVitality() called");
      return;
    }

    VitalityTextArea.text = $"Vitality: {GetSurvivalPctString()}";
  }


  public static bool RandomVitalityChange(int amt, int permille = 125)
  {
    if (Random.Shared.Next(1000) < permille)
    {
      VitalityChange(amt);
      return true;
    }

    return false;
  }

  public static void VitalityChange(int amt)
  {
    if (amt == 0)
      return;

    VitalityStat += amt;
    if (amt > 0)
      SkillsUI.Instance.SkillGainDisplay("Vitality+");
    else
      SkillsUI.Instance.SkillGainDisplay("Vitality-");
    ClampVitality();
  }

  public static bool RandomDamageMaxVitality(int permille)
  {
    if (Random.Shared.Next(1000) < permille)
    {
      DamageMaxVitality();
      return true;
    }

    return false;
  }

  public static void DamageMaxVitality()
  {
    MaxVitalityStat -= 1;
    SkillsUI.Instance.SkillGainDisplay("Recovery-");
    ClampVitality();
  }

  public static string GetSurvivalPctString()
  {
    var permille = ComputeVitalityPermille();
    return $"{(1000d - permille) / 1000:P1}";
  }

  public static bool IsDeathPermanent()
  {
    var permille = ComputeVitalityPermille();
    int roll = Random.Shared.Next(1000);
    return roll < permille;
  }
}
