using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Quartermaster.Systems.Saving;

public class SaveGame
{
  [JsonInclude]
  public RationsManagerDTO RationSave = new();

  private IEnumerable<SaveDTO> EnumerateSave()
  {
    yield return RationSave;
    //..etc
  }

  public void Save()
  {
    foreach (var dto in EnumerateSave())
      dto.OnSaving();
  }

  public void Load()
  {
    foreach (var dto in EnumerateSave())
      dto.OnLoading();
  }
}
