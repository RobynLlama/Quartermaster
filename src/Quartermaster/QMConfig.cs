using BepInEx.Configuration;

namespace Quartermaster;

public class QuartermasterConfig(ConfigFile input)
{
  //Fixes
  public readonly ConfigEntry<bool> EnableFixes = input.Bind("Fixes", "EnableFixes", true, "Enables the various fixes such as Villagers having no home, the M40 weapon UI never updating, etc");
  //Tweaks
  public readonly ConfigEntry<bool> EnableFlashlightTweak = input.Bind("Tweaks", "EnableFlashlightTweak", true, "Changes the US flashlight from solid red to a warm orange");
  public readonly ConfigEntry<bool> EnableSunTweak = input.Bind("Tweaks", "EnableSunTweak", true, "Removes the high-intensity sun flare completely");
  public readonly ConfigEntry<bool> EnableAirForceTweak = input.Bind("Tweaks", "EnableAirForceTweak", true, "Doubles the cooldown of AI airstrikes, removes AI Napalm B52 bomber strikes completely.\nThis also enables the Airstrike detection function on the PRR9/Support Radio");
  public readonly ConfigEntry<bool> EnableInventoryTweak = input.Bind("Tweaks", "EnableInventoryTweak", true, "The player will not regain Janky Bars or Rations when respawning. This setting complements the cantina overhaul");
  //Overhauls
  public readonly ConfigEntry<bool> EnableSaveSystem = input.Bind("Overhauls", "EnableSaveSystem", true, "Enables writing specific save information to disk for persistence, without this enabled modded game systems will simply reset on new game / load");
  public readonly ConfigEntry<bool> EnableCantinaSystem = input.Bind("Overhauls", "EnableCantinaSystem", true, "The cantina will stop using PCT to store its water and the bug where the last 10% is undrinkable will be fixed. The cantina will hold 950ml of water, enough for 5 drinks. This works with the save system!");
  public readonly ConfigEntry<bool> EnableVitalitySystem = input.Bind("Overhauls", "EnableVitalitySystem", true, "Your character will have a new stat on the health menu called vitality. You are at risk of permanent death when at Last Stand. An asterisk will show next to the stat if it is at its current maximum. This works with the save system!");
  public readonly ConfigEntry<bool> EnableLoadoutSystem = input.Bind("Overhauls", "EnableLoadoutSystem", true, "When revived at a hospital, you will drop all your weapons and be equipped with a faction-appropriate loadout. Great for trying out new guns");

}
