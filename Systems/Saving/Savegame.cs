using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Quartermaster.Systems.Saving;

public class SaveGame()
{
  [JsonInclude]
  public InventorySaveData Inventory { get; set; } = new();

  private IEnumerable<SavedData> EnumerateSave()
  {
    yield return Inventory;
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
