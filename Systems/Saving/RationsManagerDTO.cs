using System.Text.Json.Serialization;

namespace Quartermaster.Systems.Saving;

public class RationsManagerDTO : SaveDTO
{
  [JsonInclude]
  public float CantinaWaterPCT { get; set; }
  [JsonInclude]
  public float HydrationPCT { get; set; }
  public override void OnLoading()
  {
    RationsManager.Instance.CantinaWaterPct = CantinaWaterPCT;
    RationsManager.Instance.HydrationPct = HydrationPCT;
  }

  public override void OnSaving()
  {
    CantinaWaterPCT = RationsManager.Instance.CantinaWaterPct;
    HydrationPCT = RationsManager.Instance.HydrationPct;
  }
}
