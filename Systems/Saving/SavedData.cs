namespace Quartermaster.Systems.Saving;

/// <summary>
/// The base class for discrete saved game systems
/// </summary>
public abstract class SavedData
{
  /// <summary>
  /// Update all values to reflect current state or
  /// reset them to defaults
  /// </summary>
  public abstract void OnSaving();

  /// <summary>
  /// Copy all values out of the DTO into the system
  /// </summary>
  public abstract void OnLoading();

  protected static void CopyManagedToNativeList<T>(Il2CppSystem.Collections.Generic.List<T> list, T[] managedArray)
  {
    list.Clear();
    foreach (var item in managedArray)
      list.Add(item);
  }
}
