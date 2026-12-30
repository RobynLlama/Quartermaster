using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Quartermaster.Systems.Saving;

public static partial class SaveSystem
{
  private readonly record struct SaveSerializer(Type TypeHandle, Func<SavedData> Constructor);
  private static readonly Dictionary<string, SaveSerializer> HandledTypes = [];
  private static readonly Dictionary<Type, string> TypeKeyCache = [];
  private static readonly Lazy<JsonSerializerOptions> _serializerOptions;
  private static JsonSerializerOptions Options => _serializerOptions.Value;

  public class SerialDataWrapper
  {
    [JsonInclude]
    public string ModelKey { get; set; }
    [JsonInclude]
    public JsonElement ModelData { get; set; }

    public SerialDataWrapper(string key, JsonElement data)
    {
      ModelKey = key;
      ModelData = data;
    }

    [JsonConstructor]
    public SerialDataWrapper()
    {
      ModelKey = "_JSON_";
    }
  }

  public static void AddSavedData<T>() where T : SavedData, new()
  {
    var newType = typeof(T);
    var att = newType.GetCustomAttributes(false).OfType<QuartermasterSaveDataAttribute>().FirstOrDefault();
    if (att is null)
    {
      LogErr($"Type {newType.Name} does not have a valid QuartermasterSaveData Attribute, it was not registered");
      return;
    }
    var modelKey = att.SaveID;
    TypeKeyCache[newType] = modelKey;
    HandledTypes[modelKey] = new(newType, () => new T());
    SaveElements.Add(modelKey, new T());
    LogInfo($"Registered SaveData: {newType} as {modelKey}");
  }

  private static JsonSerializerOptions LazyEvalOptions()
  {
    return new()
    {
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
      DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
      DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
      NumberHandling = JsonNumberHandling.Strict,
      WriteIndented = false,
      Converters =
      {
        new JsonStringEnumConverter(),
      }
    };
  }
}
