using System.Text.Json.Serialization;
using Quartermaster.Systems.Saving;

namespace Quartermaster.Systems;

[QuartermasterSaveData("Quartermaster.Vitality")]
public class VitalitySystemSaveData : SavedData
{

  [JsonInclude]
  public int USMaxVitality { get; set; } = 1000;
  [JsonInclude]
  public int USVitality { get; set; } = 950;
  [JsonInclude]
  public int VCMaxVitality { get; set; } = 1000;
  [JsonInclude]
  public int VCVitality { get; set; } = 950;

  public override void OnLoading()
  {
    VitalitySystem.USVitalityStat.MaxStat = USMaxVitality;
    VitalitySystem.USVitalityStat.CurrentStat = USVitality;
    VitalitySystem.VCVitalityStat.MaxStat = VCMaxVitality;
    VitalitySystem.VCVitalityStat.CurrentStat = VCVitality;
    VitalitySystem.ChangeSlot();
    VitalitySystem.ClampVitality();
  }

  public override void OnSaving()
  {
    VitalitySystem.ClampVitality();
    USMaxVitality = VitalitySystem.USVitalityStat.MaxStat;
    USVitality = VitalitySystem.USVitalityStat.CurrentStat;
    VCMaxVitality = VitalitySystem.VCVitalityStat.MaxStat;
    VCVitality = VitalitySystem.VCVitalityStat.CurrentStat;
  }
}
