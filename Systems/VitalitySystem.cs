using System;

namespace Quartermaster.Systems;

public static partial class VitalitySystem
{
  public static int VitalityStat { get; private set; } = 75;
  public static int MaxVitalityStat { get; private set; } = 100;

  internal static void ClampVitality() =>
    VitalityStat = Math.Clamp(VitalityStat, 0, MaxVitalityStat);

  public static void VitalityBonus(int amt)
  {
    VitalityStat += amt;
    QuickTextUI.Instance.SetText("Vitality+");
    ClampVitality();
  }

  public static void VitalityPenalty(int amt)
  {
    VitalityStat -= amt;
    QuickTextUI.Instance.SetText("Vitality-");
    ClampVitality();
  }

  public static void DamageMaxVitality()
  {
    MaxVitalityStat -= 1;
    QuickTextUI.Instance.SetText("WoundRecovery-");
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
