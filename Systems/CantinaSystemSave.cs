using System.Text.Json.Serialization;
using Quartermaster.Systems.Saving;

namespace Quartermaster.Systems;

[QuartermasterSaveData("Quartermaster.Cantina")]
public class CantinaSystemSaveData() : SavedData
{
  [JsonInclude]
  public int PlayerWater { get; set; } = 950;

  public override void OnLoading()
  {
    CantinaSystem.PlayerWaterStored = PlayerWater;
  }

  public override void OnSaving()
  {
    PlayerWater = CantinaSystem.PlayerWaterStored;
  }
}
