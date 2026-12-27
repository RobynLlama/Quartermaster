using System;
using System.IO;
using Quartermaster.Utils;
using UnityEngine.UI;

namespace Quartermaster.Systems;

public static partial class VitalitySystem
{
  static VitalitySystem()
  {
    var file = Path.Combine(Path.GetDirectoryName(typeof(VitalitySystem).Assembly.Location), "vitality.save.bin");
    if (!File.Exists(file))
    {
      LogInfo("No save data for Vitality system, skipping load");
      return;
    }
    var fs = new FileStream(file, FileMode.Open);
    using var reader = new BinaryReader(fs);
    USVitalityStat.CurrentStat = reader.ReadInt32();
    USVitalityStat.MaxStat = reader.ReadInt32();
    VCVitalityStat.CurrentStat = reader.ReadInt32();
    VCVitalityStat.MaxStat = reader.ReadInt32();

    ActiveVitalityStat = new();
  }

  private class VitalityStat(int cur = 1000, int max = 1000)
  {
    public int CurrentStat = cur;
    public int MaxStat = max;
  }
  private static VitalityStat ActiveVitalityStat;
  private static VitalityStat USVitalityStat = new();
  private static VitalityStat VCVitalityStat = new();
  internal static Text VitalityTextArea;

  internal static void Save()
  {
    var file = Path.Combine(Path.GetDirectoryName(typeof(VitalitySystem).Assembly.Location), "vitality.save.bin");
    LogInfo($"Saving Vitality to {file}");
    var fs = new FileStream(file, FileMode.Create);
    using var writer = new BinaryWriter(fs);
    writer.Write(USVitalityStat.CurrentStat);
    writer.Write(USVitalityStat.MaxStat);
    writer.Write(VCVitalityStat.CurrentStat);
    writer.Write(VCVitalityStat.MaxStat);
  }

  internal static void ChangeSlot()
  {
    if (GameManager.Instance == null || GameManager.Instance.ShootingRange)
    {
      LogInfo("Using a temporary Vitality stat");
      ActiveVitalityStat = new();
      return;
    }

    if (Utilities.GetPlayerFaction() == Faction.VIETNAM_REBELS)
    {
      ActiveVitalityStat = VCVitalityStat;
      LogInfo("Using VC vitality stat");
    }
    else
    {
      ActiveVitalityStat = USVitalityStat;
      LogInfo("Using US Vitality stat");
    }

    ClampVitality();
  }

  public static bool IsPlayerDead()
  {
    ClampVitality();
    return ActiveVitalityStat.CurrentStat == 0;
  }

  public static void ResetSystem()
  {
    ChangeSlot();

    ActiveVitalityStat.MaxStat = 1000;
    ActiveVitalityStat.CurrentStat = 950;

    ClampVitality();
  }

  internal static void ClampVitality()
  {
    ActiveVitalityStat.CurrentStat = Math.Clamp(ActiveVitalityStat.CurrentStat, 0, ActiveVitalityStat.MaxStat);

    if (VitalityTextArea == null)
    {
      //LogInfo("Text area is null but ClampVitality() called");
      return;
    }

    string full = ActiveVitalityStat.CurrentStat == ActiveVitalityStat.MaxStat
      ? "*"
      : string.Empty;

    VitalityTextArea.text = $"Vitality: {GetVitalityString()}{full}";
  }

  public static string GetVitalityString()
  {
    //I LOVE SWITCH EXPRESSIONS
    return ActiveVitalityStat.CurrentStat switch
    {
      > 900 => "PRISTINE",
      > 800 => "HEALTHY",
      > 700 => "STABLE",
      > 600 => "FINE",
      > 500 => "STRAINED",
      > 400 => "UNWELL",
      > 300 => "HURTING",
      > 200 => "RAGGED",
      > 100 => "CRITICAL",
      _ => "LAST STAND",
    };
  }

  public static void VitalityChange(int minAmt, int maxAmt) =>
    VitalityChange(Random.Shared.Next(minAmt, maxAmt));

  public static void VitalityChange(int amt)
  {
    if (amt == 0)
      return;

    ActiveVitalityStat.CurrentStat += amt;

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
    ActiveVitalityStat.MaxStat -= amt;
    SkillsUI.Instance.SkillGainDisplay("MaxVitality-");
    ClampVitality();
  }
}
