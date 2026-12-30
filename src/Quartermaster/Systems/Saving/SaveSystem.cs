using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using UnityEngine;

namespace Quartermaster.Systems.Saving;

public static partial class SaveSystem
{

  private static string SaveRoot => Path.Combine(Application.persistentDataPath, "QMSaves");
  private static readonly Dictionary<string, SavedData> SaveElements = [];


  static SaveSystem()
  {
    DirectoryInfo info = new(SaveRoot);
    if (!info.Exists)
      info.Create();

    _serializerOptions = new(LazyEvalOptions);
  }

  public static string GetSaveSlot()
  {
    string saveSlot = GameManager.Instance.UnionFaction ? "VC" : "US";
    string fileName = $"save_{saveSlot}.json.gz";
    return Path.Combine(SaveRoot, fileName);
  }

  public static void NewGame()
  {
    SaveElements.Clear();
    foreach (var item in HandledTypes)
      SaveElements.Add(item.Key, item.Value.Constructor());
  }

  public static void SaveGameNow()
  {
    var contents = new SaveGame();

    foreach (var item in SaveElements.Values)
    {
      item.OnSaving();
      if (!TypeKeyCache.TryGetValue(item.GetType(), out var key))
      {
        LogErr($"Unable to save {item.GetType().Name}, no valid key in cache");
        continue;
      }
      LogInfo($"Saving with key: {key}");
      var serialData = JsonSerializer.SerializeToElement(item, item.GetType(), Options);
      contents.Data.Add(new(key, serialData));
    }

    FileStream file = new(GetSaveSlot(), FileMode.Create);
    using GZipStream save = new(file, System.IO.Compression.CompressionLevel.Optimal);
    JsonSerializer.Serialize(save, contents, Options);
    LogInfo($"Game saved to: {GetSaveSlot()}");
  }

  public static void LoadGameNow()
  {
    try
    {
      NewGame();
      FileStream file = new(GetSaveSlot(), FileMode.Open);
      using GZipStream save = new(file, CompressionMode.Decompress);
      var currentSave = JsonSerializer.Deserialize<SaveGame>(save, Options);

      if (currentSave is null)
      {
        LogErr("Unable to load the current save file, it may be corrupt");
        return;
      }

      foreach (var item in currentSave.Data)
      {
        if (HandledTypes.TryGetValue(item.ModelKey, out var handler))
        {
          if (item.ModelData.Deserialize(handler.TypeHandle, Options) is SavedData value)
            SaveElements[item.ModelKey] = value;
          else
            LogErr($"Unable to deserialize a model with type key: {item.ModelKey}, save is corrupted");
        }
        else
          LogWarn($"Save element with key {item.ModelKey} is not present in registry, some mods may have been removed since your last save");
      }

      foreach (var item in SaveElements.Values)
        item.OnLoading();
    }
    catch (Exception ex)
    {
      LogInfo($"The save does not exist or is invalid, creating a new save\n  ExceptionType: {ex.GetType().Name}");
      return;
    }
  }
}
