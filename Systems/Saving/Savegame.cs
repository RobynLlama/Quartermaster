using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Quartermaster.Systems.Saving;

public class SaveGame()
{
  [JsonInclude]
  public InventorySaveData InventorySave { get; set; } = new();
  [JsonInclude]
  public VitalitySystemSaveData VitalitySave { get; set; } = new();
  [JsonInclude]
  public CantinaSystemSaveData CantinaSave { get; set; } = new();

  private IEnumerable<SavedData> EnumerateSave()
  {
    yield return InventorySave;
    yield return VitalitySave;
    yield return CantinaSave;
    //..etc
  }

  public void Save()
  {
    foreach (var data in EnumerateSave())
      data.OnSaving();
  }

  public void Load()
  {
    foreach (var data in EnumerateSave())
      data.OnLoading();
  }
}
