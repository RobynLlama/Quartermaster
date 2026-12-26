using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Quartermaster.Systems.Saving;

public class SaveGame
{
  [JsonInclude]
  public RationsManagerData RationSave = new();

  private IEnumerable<SavedData> EnumerateSave()
  {
    yield return RationSave;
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
