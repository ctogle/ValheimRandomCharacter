using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RandomCharacter
{
    // Test-play cheats: rc_equip [tier] [keep] and rc_goto [tier]. Tiers 1..7 = Meadows..Ashlands.
    static class Loadout
    {
        class Tier
        {
            public Heightmap.Biome Biome;
            public string[] Helmets, Chests, Legs, Capes, OneHand, TwoHand, Ranged, Shields, Ammo, Food, Meads, Tools;
        }

        static readonly Tier[] Tiers =
        {
            new Tier { Biome = Heightmap.Biome.Meadows,
                Helmets = new[]{ "HelmetLeather" }, Chests = new[]{ "ArmorRagsChest", "ArmorLeatherChest" }, Legs = new[]{ "ArmorRagsLegs", "ArmorLeatherLegs" }, Capes = new[]{ "CapeDeerHide" },
                OneHand = new[]{ "Club", "AxeStone", "AxeFlint", "KnifeFlint", "SpearFlint" }, TwoHand = new string[0], Ranged = new[]{ "Bow" },
                Shields = new[]{ "ShieldWood", "ShieldWoodTower" }, Ammo = new[]{ "ArrowWood", "ArrowFlint" },
                Food = new[]{ "CookedMeat", "Raspberry", "Honey", "NeckTailGrilled", "Mushroom", "CookedDeerMeat" }, Meads = new string[0],
                Tools = new[]{ "AxeFlint", "Hammer", "Torch" } },
            new Tier { Biome = Heightmap.Biome.BlackForest,
                Helmets = new[]{ "HelmetTrollLeather", "HelmetBronze" }, Chests = new[]{ "ArmorTrollLeatherChest", "ArmorBronzeChest" }, Legs = new[]{ "ArmorTrollLeatherLegs", "ArmorBronzeLegs" }, Capes = new[]{ "CapeTrollHide", "CapeDeerHide" },
                OneHand = new[]{ "SwordBronze", "AxeBronze", "MaceBronze", "SpearBronze", "KnifeCopper" }, TwoHand = new[]{ "AtgeirBronze" }, Ranged = new[]{ "BowFineWood" },
                Shields = new[]{ "ShieldBronzeBuckler", "ShieldBoneTower" }, Ammo = new[]{ "ArrowBronze", "ArrowFire" },
                Food = new[]{ "QueensJam", "CarrotSoup", "DeerStew", "Blueberries", "BoarJerky", "MinceMeatSauce" }, Meads = new[]{ "MeadHealthMinor", "MeadStaminaMinor" },
                Tools = new[]{ "PickaxeBronze", "AxeBronze", "Hammer", "Torch" } },
            new Tier { Biome = Heightmap.Biome.Swamp,
                Helmets = new[]{ "HelmetIron", "HelmetRoot" }, Chests = new[]{ "ArmorIronChest", "ArmorRootChest" }, Legs = new[]{ "ArmorIronLegs", "ArmorRootLegs" }, Capes = new[]{ "CapeTrollHide" },
                OneHand = new[]{ "SwordIron", "AxeIron", "MaceIron", "SpearElderbark" }, TwoHand = new[]{ "AtgeirIron", "Battleaxe", "SledgeIron" }, Ranged = new[]{ "BowHuntsman" },
                Shields = new[]{ "ShieldBanded", "ShieldIronTower", "ShieldIronSquare" }, Ammo = new[]{ "ArrowIron", "ArrowPoison" },
                Food = new[]{ "TurnipStew", "Sausages", "BlackSoup", "ShocklateSmoothie", "CookedMeat" }, Meads = new[]{ "MeadHealthMedium", "MeadStaminaMinor", "MeadPoisonResist" },
                Tools = new[]{ "PickaxeIron", "AxeIron", "Hammer", "Torch" } },
            new Tier { Biome = Heightmap.Biome.Mountain,
                Helmets = new[]{ "HelmetDrake", "HelmetFenring" }, Chests = new[]{ "ArmorWolfChest", "ArmorFenringChest" }, Legs = new[]{ "ArmorWolfLegs", "ArmorFenringLegs" }, Capes = new[]{ "CapeWolf" },
                OneHand = new[]{ "SwordSilver", "MaceSilver", "SpearWolfFang", "KnifeSilver" }, TwoHand = new[]{ "Battleaxe", "AtgeirIron" }, Ranged = new[]{ "BowDraugrFang" },
                Shields = new[]{ "ShieldSilver", "ShieldSerpentscale" }, Ammo = new[]{ "ArrowSilver", "ArrowFrost", "ArrowObsidian" },
                Food = new[]{ "OnionSoup", "Eyescream", "WolfJerky", "WolfMeatSkewer", "SerpentStew", "CookedWolfMeat" }, Meads = new[]{ "MeadHealthMedium", "MeadStaminaMedium", "MeadFrostResist" },
                Tools = new[]{ "PickaxeIron", "AxeIron", "Hammer", "Torch" } },
            new Tier { Biome = Heightmap.Biome.Plains,
                Helmets = new[]{ "HelmetPadded" }, Chests = new[]{ "ArmorPaddedCuirass", "ArmorWolfChest" }, Legs = new[]{ "ArmorPaddedGreaves", "ArmorWolfLegs" }, Capes = new[]{ "CapeLinen", "CapeLox" },
                OneHand = new[]{ "SwordBlackmetal", "AxeBlackMetal", "MaceNeedle", "KnifeBlackMetal" }, TwoHand = new[]{ "AtgeirBlackmetal" }, Ranged = new[]{ "BowDraugrFang" },
                Shields = new[]{ "ShieldBlackmetal", "ShieldBlackmetalTower" }, Ammo = new[]{ "ArrowNeedle", "ArrowObsidian" },
                Food = new[]{ "LoxPie", "FishWraps", "BloodPudding", "Bread", "CookedLoxMeat" }, Meads = new[]{ "MeadHealthMedium", "MeadStaminaMedium", "BarleyWine" },
                Tools = new[]{ "PickaxeBlackMetal", "AxeBlackMetal", "Hammer", "Torch" } },
            new Tier { Biome = Heightmap.Biome.Mistlands,
                Helmets = new[]{ "HelmetCarapace", "HelmetMage" }, Chests = new[]{ "ArmorCarapaceChest", "ArmorMageChest" }, Legs = new[]{ "ArmorCarapaceLegs", "ArmorMageLegs" }, Capes = new[]{ "CapeFeather", "CapeLinen" },
                OneHand = new[]{ "SwordMistwalker", "AxeJotunBane", "SpearCarapace", "KnifeSkollAndHati" }, TwoHand = new[]{ "AtgeirHimminAfl", "SledgeDemolisher", "THSwordKrom" }, Ranged = new[]{ "BowSpineSnap", "CrossbowArbalest", "StaffFireball", "StaffIceShards" },
                Shields = new[]{ "ShieldCarapace", "ShieldCarapaceBuckler" }, Ammo = new[]{ "ArrowCarapace", "BoltCarapace" },
                Food = new[]{ "MeatPlatter", "HoneyGlazedChicken", "MisthareSupreme", "Salad", "MushroomOmelette", "YggdrasilPorridge", "SeekerAspic" }, Meads = new[]{ "MeadHealthMajor", "MeadStaminaLingering", "MeadEitrMinor" },
                Tools = new[]{ "PickaxeBlackMetal", "AxeJotunBane", "Hammer", "Torch" } },
            new Tier { Biome = Heightmap.Biome.AshLands,
                Helmets = new[]{ "HelmetFlametal", "HelmetAshlandsMediumHood", "HelmetMage_Ashlands" }, Chests = new[]{ "ArmorFlametalChest", "ArmorAshlandsMediumChest", "ArmorMageChest_Ashlands" }, Legs = new[]{ "ArmorFlametalLegs", "ArmorAshlandsMediumlegs", "ArmorMageLegs_Ashlands" }, Capes = new[]{ "CapeAsh", "CapeAsksvin" },
                OneHand = new[]{ "SwordNiedhogg", "MaceEldner", "SpearSplitner", "AxeBerzerkr" }, TwoHand = new[]{ "THSwordSlayer" }, Ranged = new[]{ "BowAshlands", "CrossbowRipper", "StaffClusterbomb", "StaffGreenRoots" },
                Shields = new[]{ "ShieldFlametal", "ShieldFlametalTower" }, Ammo = new[]{ "ArrowCharred", "BoltCharred" },
                Food = new[]{ "ScorchingMedley", "SparklingShroomshake", "MarinatedGreens", "PiquantPie", "RoastedCrustPie", "SizzlingBerryBroth", "SpicyMarmalade", "MashedMeat" }, Meads = new[]{ "MeadHealthMajor", "MeadStaminaLingering", "MeadEitrLingering" },
                Tools = new[]{ "PickaxeBlackMetal", "AxeJotunBane", "Hammer", "Torch" } },
        };

        static readonly System.Random rng = new System.Random();
        static T Pick<T>(IList<T> a) => a[rng.Next(a.Count)];

        static bool ParseTier(Terminal.ConsoleEventArgs args, out int t)
        {
            t = 0;
            if (args.Length < 2 || !int.TryParse(args[1], out t) || t < 1 || t > Tiers.Length)
            {
                args.Context?.AddString($"{args[0]}: give a tier 1-{Tiers.Length} (1 Meadows, 2 Black Forest, 3 Swamp, 4 Mountain, 5 Plains, 6 Mistlands, 7 Ashlands)");
                return false;
            }
            return true;
        }

        // Names checked against ObjectDB; misses are logged and skipped.
        static List<string> Valid(IEnumerable<string> names, List<string> missing)
        {
            var ok = new List<string>();
            foreach (var n in names)
                if (ObjectDB.instance.GetItemPrefab(n) != null) ok.Add(n); else missing.Add(n);
            return ok;
        }

        static string PickFrom(Tier cur, Tier prev, System.Func<Tier, string[]> slot, List<string> missing)
        {
            var src = (prev != null && rng.NextDouble() < 0.25) ? slot(prev) : slot(cur);
            var ok = Valid(src, missing);
            if (ok.Count == 0) ok = Valid(slot(cur), missing);
            return ok.Count > 0 ? Pick(ok) : null;
        }

        static readonly HashSet<string> given = new HashSet<string>();

        static ItemDrop.ItemData Give(Player p, string name, int stack, List<string> got)
        {
            if (given.Contains(name)) return null;
            var prefab = ObjectDB.instance.GetItemPrefab(name);
            var drop = prefab?.GetComponent<ItemDrop>();
            if (drop == null) return null;
            var sh = drop.m_itemData.m_shared;
            const int q = 1;
            int n = Mathf.Clamp(stack, 1, Mathf.Max(1, sh.m_maxStackSize));
            var it = p.GetInventory().AddItem(name, n, q, 0, 0L, "", false);
            if (it != null) given.Add(name);
            if (it != null) got.Add(n > 1 ? $"{name} x{n}" : name);
            return it;
        }

        static void Equip(Terminal.ConsoleEventArgs args)
        {
            var p = Player.m_localPlayer;
            if (p == null || ObjectDB.instance == null) { args.Context?.AddString("rc_equip: no local player"); return; }
            if (!ParseTier(args, out int t)) return;
            bool keep = args.Length > 2 && args[2] == "keep";
            var cur = Tiers[t - 1];
            var prev = t > 1 ? Tiers[t - 2] : null;
            var missing = new List<string>();
            var got = new List<string>();
            var wear = new List<ItemDrop.ItemData>();

            if (!keep) { p.UnequipAllItems(); p.GetInventory().RemoveAll(); }
            given.Clear();
            foreach (var have in p.GetInventory().GetAllItems()) if (have.m_dropPrefab != null) given.Add(have.m_dropPrefab.name);

            foreach (var slot in new System.Func<Tier, string[]>[] { x => x.Helmets, x => x.Chests, x => x.Legs, x => x.Capes })
            {
                var n = PickFrom(cur, prev, slot, missing);
                if (n != null) wear.Add(Give(p, n, 1, got));
            }

            var twoHand = Valid(cur.TwoHand, missing);
            if (twoHand.Count > 0 && rng.NextDouble() < 0.35)
                wear.Add(Give(p, Pick(twoHand), 1, got));
            else
            {
                var w = PickFrom(cur, null, x => x.OneHand, missing);
                if (w != null) wear.Add(Give(p, w, 1, got));
                var s = PickFrom(cur, prev, x => x.Shields, missing);
                if (s != null) wear.Add(Give(p, s, 1, got));
            }

            var ranged = Valid(cur.Ranged, missing);
            if (ranged.Count > 0 && rng.NextDouble() < 0.7)
            {
                var r = Pick(ranged);
                Give(p, r, 1, got);
                bool isStaff = r.StartsWith("Staff");
                var ammo = Valid(cur.Ammo, missing).Where(a => r.StartsWith("Crossbow") ? a.StartsWith("Bolt") : a.StartsWith("Arrow")).ToList();
                if (!isStaff && ammo.Count > 0) Give(p, Pick(ammo), 100, got);
            }

            foreach (var f in Valid(cur.Food, missing).OrderBy(_ => rng.Next()).Take(3)) Give(p, f, 10, got);
            foreach (var m in Valid(cur.Meads, missing)) Give(p, m, 5, got);
            foreach (var tool in Valid(cur.Tools, missing)) Give(p, tool, 1, got);
            foreach (var mat in new[] { "Wood", "Stone", "Resin" }) Give(p, mat, 30, got);

            foreach (var it in wear) if (it != null) p.EquipItem(it, false);

            args.Context?.AddString($"rc_equip {t}: " + string.Join(", ", got));
            if (missing.Count > 0)
            {
                var m = string.Join(", ", missing.Distinct());
                args.Context?.AddString("rc_equip: unknown prefabs skipped: " + m);
                UnityEngine.Debug.LogWarning("[RandomCharacter] rc_equip unknown prefabs: " + m);
            }
        }

        static void Goto(Terminal.ConsoleEventArgs args)
        {
            var p = Player.m_localPlayer;
            var wg = WorldGenerator.instance;
            if (p == null || wg == null) { args.Context?.AddString("rc_goto: no local player / world"); return; }
            if (!ParseTier(args, out int t)) return;
            var biome = Tiers[t - 1].Biome;
            float water = ZoneSystem.instance != null ? ZoneSystem.instance.m_waterLevel : 30f;
            const float edge = 40f;
            for (int i = 0; i < 20000; i++)
            {
                float r = 10000f * Mathf.Sqrt((float)rng.NextDouble());
                float a = (float)(rng.NextDouble() * Mathf.PI * 2);
                float x = r * Mathf.Cos(a), z = r * Mathf.Sin(a);
                if (wg.GetBiome(x, z) != biome) continue;
                if (wg.GetBiome(x + edge, z) != biome || wg.GetBiome(x - edge, z) != biome ||
                    wg.GetBiome(x, z + edge) != biome || wg.GetBiome(x, z - edge) != biome) continue;
                float h = wg.GetHeight(x, z);
                if (h < water + 1f) continue;
                var pos = new Vector3(x, h + 2f, z);
                p.TeleportTo(pos, p.transform.rotation, true);
                args.Context?.AddString($"rc_goto {t}: {biome} at ({x:0}, {z:0}) after {i + 1} samples");
                return;
            }
            args.Context?.AddString($"rc_goto {t}: found no {biome} land spot");
        }

        [HarmonyLib.HarmonyPatch(typeof(Terminal), "InitTerminal")]
        static class Commands
        {
            static void Postfix()
            {
                new Terminal.ConsoleCommand("rc_equip", "rc_equip [1-7] [keep] — random loadout for a biome tier (clears inventory unless 'keep')", Equip, isCheat: true);
                new Terminal.ConsoleCommand("rc_goto", "rc_goto [1-7] — teleport to a random spot in that tier's biome", Goto, isCheat: true);
            }
        }
    }
}
