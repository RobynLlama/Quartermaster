namespace Quartermaster.Systems.Saving;

/// <summary>
/// The base class for discrete saved game systems
/// </summary>
public abstract class SaveDTO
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
}
