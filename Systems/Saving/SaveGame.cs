using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Quartermaster.Systems.Saving;

public class SaveGame
{
  [JsonInclude]
  public List<SaveSystem.SerialDataWrapper> Data = [];
}
