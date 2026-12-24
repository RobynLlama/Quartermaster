using System;
using UnityEngine.UI;

namespace Quartermaster.Systems;

public static partial class VitalitySystem
{
  public static int VitalityStat { get; private set; } = 1000;
  public static int MaxVitalityStat { get; private set; } = 1000;
  internal static Text VitalityTextArea;

  public static void ResetSystem()
  {
    VitalityStat = 1000;
    MaxVitalityStat = 1000;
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

    VitalityTextArea.text = $"Vitality: {GetVitalityString()} ({MaxVitalityStat / 1000d:P1})";
  }

  public static string GetVitalityString()
  {
    //I LOVE SWITCH EXPRESSIONS
    return VitalityStat switch
    {
      > 800 => "HEALTHY",
      > 600 => "FINE",
      > 400 => "UNWELL",
      > 200 => "RAGGED",
      _ => "LAST STAND",
    };
  }

  public static void VitalityChange(int minAmt, int maxAmt) =>
    VitalityChange(Random.Shared.Next(minAmt, maxAmt));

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

  public static void DamageMaxVitality(int minAmt, int maxAmt) =>
    DamageMaxVitality(Random.Shared.Next(minAmt, maxAmt));

  public static void DamageMaxVitality(int amt)
  {
    MaxVitalityStat -= amt;
    SkillsUI.Instance.SkillGainDisplay("MaxVitality-");
    ClampVitality();
  }
}
