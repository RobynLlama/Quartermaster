using System;
using Quartermaster.Utils;

namespace Quartermaster.Systems.Loadouts;

public static partial class LoadoutSystem
{
  internal static WeightedItem<MeleeWeapon>[] VCMelee =
  [
    new(MeleeWeapon.PaddyKnife, 25),
    new(MeleeWeapon.Machete, 25),
    new(MeleeWeapon.Hoe, 20),
    new(MeleeWeapon.BambooSpear, 12.5),
    new(MeleeWeapon.BambooStick, 12.5),
    new(MeleeWeapon.Hammer, 5)
  ];

  internal static WeightedItem<Sidearm>[] VCSidearms =
  [
    new(Sidearm.NagantRevolver, 38),
    new(Sidearm.Mauser, 42),
    new(Sidearm.TT33, 20),
  ];

  internal static WeightedItem<Grenade>[] VCGrenades =
  [
    new(Grenade.Molotov, 45),
    new(Grenade.StickGrenade, 35),
    new(Grenade.Dynamite, 10),
    new(Grenade.M18_White_Smoke, 10),
  ];

  internal static Loadout VCInfantry =
    new RandomizedLoadout(
      "VC Infantry",
      VCMelee,
      VCSidearms,
      [
        new(MainWeapon.AK47, 30),
        new(MainWeapon.MAT_49, 30),
        new(MainWeapon.K50M, 20),
        new(MainWeapon.AKM, 10),
        new(MainWeapon.MP40, 10),
      ],
      [
        new(SecondaryWeapon.RPG_2, 40),
        new(SecondaryWeapon.RPG_7, 25),
        new(SecondaryWeapon.Bow, 20),
        new(SecondaryWeapon.Crossbow, 15),
      ],
      VCGrenades
    );

  internal static Loadout VCAntiAir =
    new RandomizedLoadout(
        "VC Anti-Air Troop",
        VCMelee,
        VCSidearms,
        [
          new(MainWeapon.AK47, 15),
          new(MainWeapon.MAT_49, 25),
          new(MainWeapon.K50M, 25),
          new(MainWeapon.MP40, 20),
          new(MainWeapon.SKS, 10),
          new(MainWeapon.M37_Ithaca, 15)
        ],
        [new(SecondaryWeapon.SA_7_SAM, 100)],
        VCGrenades
      );

  internal static Loadout VCRifleman =
    new RandomizedLoadout(
        "VC Rifleman",
        VCMelee,
        VCSidearms,
        [
          new(MainWeapon.SKS, 42),
          new(MainWeapon.MAS_36, 33),
          new(MainWeapon.MAS_49, 20),
          new(MainWeapon.M1_Garand, 5)
        ],
        [
          new(SecondaryWeapon.RPG_2, 40),
          new(SecondaryWeapon.RPG_7, 25),
          new(SecondaryWeapon.Bow, 20),
          new(SecondaryWeapon.Crossbow, 15),
        ],
        VCGrenades
      );

  internal static Loadout VCSharpshooter =
    new RandomizedLoadout(
      "VC Sharpshooter",
      VCMelee,
      VCSidearms,
      [
        //Nearly every VC Sharpshooter holds a mosin
        new(MainWeapon.Mosin_Nagant, 60),
        //Dragunovs show up in VC small bunkers / checkpoints a lot
        new(MainWeapon.SVD_Dragunov, 38),
        //XM21 rarely shows up in special creates in VC tunnels
        new(MainWeapon.XM21, 4)
      ],
      [
        new(SecondaryWeapon.RPG_2, 35),
        new(SecondaryWeapon.RPG_7, 35),
        new(SecondaryWeapon.Bow, 20),
        new(SecondaryWeapon.TM46_Anti_Tank_Mine, 5),
        new(SecondaryWeapon.AT3_Sagger, 5)
      ],
      VCGrenades
    );

  internal static Loadout VCHeavy =
    new RandomizedLoadout(
      "VC Heavy Support",
      VCMelee,
      VCSidearms,
      [
        new(MainWeapon.RPD, 30),
        new(MainWeapon.RPK, 27.5),
        new(MainWeapon.DP27, 17.5),
        new(MainWeapon.K50M_DrumMag, 10),
        new(MainWeapon.MG_34, 7.5),
        new(MainWeapon.M63, 7.5)
      ],
      [
        new(SecondaryWeapon.AmmoBox, 30),
        new(SecondaryWeapon.FuelJerrycan, 15),
        new(SecondaryWeapon.FirstAidKit, 15),
        new(SecondaryWeapon.Crossbow, 20),
        new(SecondaryWeapon.RPG_7, 20),
      ],
      VCGrenades
    );

  public static readonly WeightedItem<Loadout>[] VCLoadouts = [
    new(VCInfantry, 30),
    new(VCRifleman, 25),
    new(VCHeavy, 25),
    new(VCSharpshooter, 20),
    new(new SingleLoadout(
      "VC Commando",
      MeleeWeapon.Machete_M1942,
      Sidearm.Nagant_Suppressed,
      MainWeapon.M2A17_Flamethrower,
      SecondaryWeapon.PCR_25_Radio,
      Grenade.Mk3_HighExplosive
      ), 5)
  ];

  internal static WeightedItem<MeleeWeapon>[] USMelee =
  [
    new(MeleeWeapon.KaBar, 50),
    new(MeleeWeapon.Machete_M1942, 40),
    new(MeleeWeapon.KaBar_T2, 10),
  ];

  internal static WeightedItem<Sidearm>[] USSidearms =
  [
    new(Sidearm.M1911, 60),
    new(Sidearm.NagantRevolver, 35),
    new(Sidearm.Colt_Python, 5)
  ];

  internal static WeightedItem<Grenade>[] USGrenades =
  [
    new(Grenade.M26A1_Fragmentation, 50),
    new(Grenade.M34_WhitePhosphorous, 25),
    new(Grenade.Mk3_HighExplosive, 15),
    new(Grenade.M18_White_Smoke, 10),
  ];

  internal static Loadout USInfantry =
    new RandomizedLoadout(
      "US Infantry",
      USMelee,
      USSidearms,
      [
        new(MainWeapon.M16A1, 35),
        new(MainWeapon.Car_15, 10),
        new(MainWeapon.M3A1_GreaseGun, 12.5),
        new(MainWeapon.M16A1_XM148, 7.5),
        new(MainWeapon.M1_Carbine, 20),
        new(MainWeapon.L1A1, 15),
      ],
      [
        new(SecondaryWeapon.M79_GrenadeLauncher, 50),
        new(SecondaryWeapon.M72_LAW, 30),
        new(SecondaryWeapon.Bow, 20),
      ],
      USGrenades
    );

  internal static Loadout USRifleman =
    new RandomizedLoadout(
      "US Rifleman",
      USMelee,
      USSidearms,
      [
        new(MainWeapon.M1_Garand, 30),
        new(MainWeapon.M14, 30),
        new(MainWeapon.MAS_36, 25),
        new(MainWeapon.MAS_49, 15),
      ],
      [
        new(SecondaryWeapon.M79_GrenadeLauncher, 50),
        new(SecondaryWeapon.M72_LAW, 15),
        new(SecondaryWeapon.Bow, 35),
      ],
      USGrenades
    );

  internal static Loadout USAntiAir =
    new RandomizedLoadout(
      "US Anti-Air Troop",
      USMelee,
      USSidearms,
      [
        new(MainWeapon.Owen_Gun, 20),
        new(MainWeapon.M1_Garand, 17.5),
        new(MainWeapon.M37_Ithaca, 17.5),
        new(MainWeapon.L1A1, 15),
        new(MainWeapon.M16A1, 12.5),
        new(MainWeapon.M16A1_TapedBarrel, 12.5),
        new(MainWeapon.M16A1_XM148, 5)
      ],
      [
        new(SecondaryWeapon.XM41E2_Redeye, 100)
      ],
      USGrenades
    );

  internal static Loadout USSharpshooter =
    new RandomizedLoadout(
      "US Sharpshooter",
      USMelee,
      USSidearms,
      [
        new(MainWeapon.M40, 35),
        new(MainWeapon.Winchester_M70, 25),
        new(MainWeapon.PVS2_Starlight, 25),
        new(MainWeapon.XM21, 15),
      ],
      [
        new(SecondaryWeapon.PCR_25_Radio, 30),
        new(SecondaryWeapon.M79_GrenadeLauncher, 25),
        new(SecondaryWeapon.Bow, 15),
        new(SecondaryWeapon.M18_ClaymoreMine, 15),
        new(SecondaryWeapon.M72_LAW, 10),
        new(SecondaryWeapon.M16_AntiPersonnelMine, 5),
      ],
      USGrenades
    );

  internal static Loadout USHeavy =
      new RandomizedLoadout(
        "US Heavy Support",
        USMelee,
        USSidearms,
        [
          new(MainWeapon.M63, 40),
          new(MainWeapon.PPSh_41, 40),
          new(MainWeapon.M63_X, 10),
          new(MainWeapon.M63Carbine, 10)
        ],
        [
          new(SecondaryWeapon.AmmoBox, 30),
          new(SecondaryWeapon.FuelJerrycan, 15),
          new(SecondaryWeapon.FirstAidKit, 15),
          new(SecondaryWeapon.M79_GrenadeLauncher, 20),
          new(SecondaryWeapon.M72_LAW, 20),
        ],
        USGrenades
      );

  public static readonly WeightedItem<Loadout>[] USLoadouts = [
    new(USInfantry, 30),
    new(USRifleman, 25),
    new(USHeavy, 25),
    new(USSharpshooter, 20),
    new(new SingleLoadout(
      "US Special Forces",
      MeleeWeapon.Sabre,
      Sidearm.M1911_Commander,
      MainWeapon.M37_Ithaca_Riot,
      SecondaryWeapon.M79_ChinaLake,
      Grenade.Mk3_HighExplosive
    ), 5),
  ];
}
