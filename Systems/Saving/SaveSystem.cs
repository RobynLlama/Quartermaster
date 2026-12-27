using System;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using UnityEngine;

namespace Quartermaster.Systems.Saving;

public static class SaveSystem
{

  private static string SaveRoot => Path.Combine(Application.persistentDataPath, "QMSaves");
  private static SaveGame CurrentSave;


  static SaveSystem()
  {
    NewGame();

    DirectoryInfo info = new(SaveRoot);
    if (!info.Exists)
      info.Create();
  }

  public static string GetSaveSlot()
  {
    string saveSlot = GameManager.Instance.UnionFaction ? "VC" : "US";
    string fileName = $"save_{saveSlot}.json.gz";
    return Path.Combine(SaveRoot, fileName);
  }

  public static void NewGame()
  {
    CurrentSave = new();
  }

  public static void SaveGameNow()
  {
    CurrentSave.Save();
    FileStream file = new(GetSaveSlot(), FileMode.OpenOrCreate);
    using GZipStream save = new(file, System.IO.Compression.CompressionLevel.Optimal);
    JsonSerializer.Serialize(save, CurrentSave);
    LogInfo($"Game saved to: {GetSaveSlot()}");
  }

  public static void LoadGameNow()
  {
    try
    {
      FileStream file = new(GetSaveSlot(), FileMode.Open);
      using GZipStream save = new(file, CompressionMode.Decompress);
      CurrentSave = JsonSerializer.Deserialize<SaveGame>(save);
    }
    catch (Exception ex)
    {
      LogInfo($"The save does not exist or is invalid, creating a new save\n  ExceptionType: {ex.GetType().Name}");
      CurrentSave = new();
      return;
    }

    CurrentSave.Load();
  }
}
