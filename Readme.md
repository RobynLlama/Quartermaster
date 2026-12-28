# Quarter Master mod for Vietnam War

Quartermaster for Vietnam War is a tweaks, bugfix and balance mod all in one for Vietnam War that aims to correct some of the game's spaghetti code while also offering options to make the game slightly more challenging or less frustrating.

## Configuration

On first run, Quartermaster will create a config file with all its patches, fixes and tweaks set to on by default. Close the game and edit the file Quartermaster.cfg in the BepInEx/Config folder to change which systems, tweaks and fixes are enabled.

### Fixes

Fixes in Quartermaster are delivered as either an all or none option. You cannot select which fixes are applied, sorry.

- **Rations Submenu Fix:** Janky Bars, Meat, Raw Meat and Water all have issues updating their display on the Rations menu. This fix will address Janky Bars, Meat and Raw Meat but not Water. For the water rework see the CantinaSystem entry
- **Soldier Audio Fix:** Soldiers register 13 or so total audio sources, eventually causing resource starvation and the game audio to cut out when unity can't make anymore audio sources for them. This lowers the number of sources per soldier to 3. It doesn't totally fix the issue but it should take 3 - 4 times longer, probably more, before complete starvation happens. I did not notice any audio quality drop or stuttering while using this fix so I believe it is safe to use.
- **Villager Fix:** Villagers have their home village set in a specific method only that seems to be rarely or never called. This home village field is required for giving villagers gifts like candy, money or rations. This fix assigns any villager with no village to the nearest village within reason. Villagers in cities are not fixed as the code specifically checks for the home village field and there is no home city field so it is still impossible to give gifts to city villagers unless there is a nearby village to act as their home
- **Weapons UI Text Fix:** The game's spaghetti codes assigns each weapon its own unique magazine text UI element instead of reusing one. Some weapons accidentally have been assigned an invalid element that is never used. For example the M40 rifle will never update its magazine text element. This fix scans for mismatched text UI elements to the base prefab's text UI element and fixes any discrepancies it finds. Only works for Main Weapons right now because I do not believe Secondary or Sidearms have any issues yet, feel free to report if that is wrong

### Tweaks

Tweaks can be individually toggled in the config because I understand they may be contentious or unwelcome for some users. I think they're all great and you should use them, personally.

#### AI Fire Support Tweak

Features

- Gives all AI Air support requests for the US team double the default cooldown. You will see far fewer Cluster Bomb, Dive Bomb and AC47 Spooky support requests than before.
- Completely disables Napalm and B52 strikes. Napalm was not fun for me and the wave of 3 B52s dropping 96 bombs each obliterates my framerate until I save/load so it wasn't worth it ever. The player air strikes are not effected, feel free to use Napalm or destroy your own frame rate even while running this fix.
- Adds a new use for the Radio Operator skill! You will be alerted if a friendly unit requests an air strike and you are holding a PRR9 radio or wearing the support weapon radio on your back. Your Radio Operator skill determines if you intercept enemy strike intel as well! This makes holding a radio pack as VC useful since you will hear alerts for air strikes in your area. The formula is 20 + 0.5% / Radio skill chance to intercept intel. Its a bit unbalanced in favor of being useful but I like it. Note: This feature uses the AirplaneTransmissionWindow to display the intercepted strike information and will have the F10/F11 Accept/Reject options, they do nothing but feel free to press them anyway.

Known issues:

- I haven't found all the code for every type of fire support yet. The listed fire supports are the only ones I've got hooked in to the alert system plus artillery requests from fire bases.
- Fire bases have an inverse cooldown where it stores "time since last fire support" so I was unable to effectively double it for all sources but AI artillery support isn't spammed like napalm or harmful like B52 strikes so this is acceptable to me anyway.

#### Flashlight Tweak

This simple tweak changes the default 100% red US flashlight to a warm orange color. I have sensitive eyes, that is all.

#### Sun Flare Tweak

This very simple tweak deletes the sun flare. Again, I have sensitive eyes.

#### Respawn Inventory Tweak

This tweak creates a backup of your inventory before the game refreshes it when respawning then restores it afterward. Functionally, you no longer have infinite Janky Bars and Rations when dying. Practically, you can still go to base and get the restock message for rations. What this change really means is you will need to find Janky Bar crates in US bases and stand near them to dig around and find more Janky Bars. Did you know that is a feature in the base game? Did you also know there is a small chance to find 4 bars instead of 1 and give +Luck skill? Now you do!

### Overhauls

These systems add completely new content or full rework and replace an existing game system. I always run with all of them turned on, so that configuration is the most tested and stable. Feel free to turn off ones you don't like and include which toggles you've disabled in any bug reporting, thanks!

#### Save System

This is the basic version of my work-in-progress save system. It will be used to give mods the ability to save and load data as well as hooking into base game systems to save things not currently saved. It does not currently act as a complete replacement for saves.

I am willing to look into splitting this into its own module so other modders can use it without pulling in all of Quartermaster if there is interest.

Known Issues:

- I forgor to hook into autosaves so only manual saves trigger the save system.
- The load portion of the save system is probably too early for overwriting a small minority of base game systems (I will address this with a late load method for those instances but nothing needs them right now)

#### Loadout System

When respawning at a hospital, a new loadout will be chosen for you, completely replacing your existing weapons. I have included some loadouts that I believe to be thematically appropriate for each faction to fill the role of Infantry, Rifleman, Marksman, Support and rarely Commando.

This system also exposes several enums that map directly onto integers used to store equipment information by the base game so it makes working with those a lot easier if you're working on a mod. I can consider splitting that into a reference assembly so you don't pull in the full Quartermaster when using its types if there is interest.

#### Cantina System

This simple system replaces the cantina's percent based water tracking with strict integer tracking the contents of the cantina by milliliter. Default settings are that the cantina now has 950ml and provides enough liquid for 5 drinks, each still restoring 25% of your thirst.

The cantina system also fixes the final drink bug where the final 10% of the cantina is not accessible due to a greater than check in the cantina drink code.

This system is compatible with the save system and will record your cantina's state when saving is enabled.

#### Vitality System

This system adds a readout in the health panel for your character vitality. Think of this as a difficulty selection between Normal and Hardcore where you can still die many times but death eventually comes for us all. If you die when your vitality is fully empty the game will quit you out to the main menu. From there you are on the honor system to start a new game in the same slot you just left, I don't delete your saves for you, sorry.

The vitality is a text display broadly describing your general health. It has 10 descriptions that get progressively worse sounding as you lose vitality. You can restore some amount of your lost vitality by eating food, drinking water and resting.

Going to hospital, being patched up in the field and overdosing all have serious impacts on your vitality and damage your max vitality as well. These are what will eventually kill your character.

Eating rations, cooked meat or vendor food have positive effects on your character as long as you're at least a little hungry. Drinking water has positive effects as long as you're a little thirsty. Sleeping is always beneficial. Janky Bars always boost your vitality even if you're not hungry. Nothing can stop the power of Kansota City flowing through your veins!

Smoking of any type has a miniscule chance to damage your max vitality. Drinking in excess beyond being drunk also has a chance to harm max vitality, otherwise indulging in these vices provides a small vitality bonus.

Medical supplies such as morphine and K pills have a chance to show "I should be careful with this stuff" which indicates you lost some max vitality. Either way, you get a sizeable boost to your current vitality in exchange so these items can save your life right now at the cost of some max vitality in the long run.

This system hooks into the save system and stores your vitality per faction so Vietnamese vitality is separate from US soldier vitality. Without the save system it simply resets each time a save is created or loaded since it has no way to store data.

## Installation

### Windows

Put the Quartermaster.dll file from the release zip into your BepInEx/plugins directory. You will need to use BepInEx 6 bleeding edge from [BepInEx Official Download](https://builds.bepinex.dev/projects/bepinex_be) of version 793 or higher. You want the zip that looks like this `BepInEx-Unity.IL2CPP-win-x64-6.0.0-be` since that is the Windows version of bleeding edge BepInEx that runs on IL2CPP games like Vietnam War.

I recommend adding `-nolog` to your custom launch options if you don't already. The game can generate thousands of warnings per second due to particle system misconfiguration, coroutines being started while objects are inactive, etc and it is a serious performance hit while its writing those to disk

### Linux

If you're running the game through proton on linux you still want the windows loader and you will probably need to edit your game's launch options or prefix overrides to set WinHttp.dll to native then builtin in that order or Bep won't load at all.

This is the exact launch option I use for my game, **this is only for linux users**: `WINEDLLOVERRIDES="winhttp=n,b" PULSE_LATENCY_MSEC=60 gamemoderun %COMMAND% -force-d3d11-no-singlethreaded -force-d3d11-flip-model -window-mode exclusive -gc-max-time-slice=3 -nolog`

I honestly can't verify the flags do anything except `-nolog`, that is something I recommend all users regardless of operating system use because the game can output legitimately thousands of warnings per second and that disk hit is massive when it happens. The pulse latency is just to stop audio crackling and the wine override will let Bep load your mods without changing the prefix, so I find it easier
