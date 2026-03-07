using GTA;
using GTA.Native;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace VisibleWpn
{

    internal class Utils : Script
    {
        public static List<WeaponHash> AddonGuns = new List<WeaponHash>();
        private static List<WeaponHash> weaponHashCache; // Optimization?

        public static bool AddonWeapon(WeaponHash wpnHash)
        {
            
            if (weaponHashCache.Contains(wpnHash) && !Enum.IsDefined(typeof(WeaponHash), wpnHash))
                return true;
            else return false;
        }

        public static void CacheWeaponHashes()
        {
            weaponHashCache = Weapon.GetAllWeaponHashesForHumanPeds().ToList();
        }

        public static bool FilterGroup(Weapon weapon, IEnumerable<WeaponGroup> wpnGroupEnum)
        {
            return wpnGroupEnum.Contains(weapon.Group);
        }

        public static readonly WeaponGroup[] MainWpnGroup = new WeaponGroup[6]
        {
            WeaponGroup.AssaultRifle,
            WeaponGroup.SMG,
            WeaponGroup.Shotgun,
            WeaponGroup.Sniper,
            WeaponGroup.Heavy,
            WeaponGroup.MG
        };

        public static readonly WeaponGroup[] HipLGroup = new WeaponGroup[2]
        {
            WeaponGroup.Melee,
            WeaponGroup.Stungun
        };

        public static HudStatValues GetWeaponHUDStats(WeaponHash weaponHash) // R* why no RoF native function, FUCK!
        {
            HudStatValues stats = new HudStatValues();
            IntPtr structPtr = Marshal.AllocHGlobal(Marshal.SizeOf<HudStatValues>());

            try
            {
                // Memory to Native Func.
                bool success = Function.Call<bool>(Hash.GET_WEAPON_HUD_STATS, (uint)weaponHash, structPtr);

                if (success)
                    // Marshal it back to struct
                    stats = Marshal.PtrToStructure<HudStatValues>(structPtr);
            }
            finally
            {
                Marshal.FreeHGlobal(structPtr); // Free memory to prevent leaks
            }

            return stats;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)] // Thanks to the leaked game source files
        public struct HudStatValues
        {
            public byte Damage;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] Padding1;

            public byte Speed;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] Padding2;

            public byte Capacity;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] Padding3;

            public byte Accuracy;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public byte[] Padding4;

            public byte Range;
        }

        public static class Logger
        {
            private static readonly string logFilePath = Path.Combine(Config.GetPath(), "VisibleWeapons_Log.txt");

            static Logger()
            {
                if (Config.debugLog)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(logFilePath, false))
                        {
                            writer.WriteLine("===== Visible Weapons Log Started =====");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to initialize log: {ex.Message}");
                    }
                }
            }

            public static void Empty()
            {
                if (Config.debugLog)
                    File.Create(logFilePath).Close();
            }

            public static void Log(string message)
            {
                if (Config.debugLog)
                {
                    try
                    {
                        using (StreamWriter writer = new StreamWriter(logFilePath, true))
                        {
                            writer.WriteLine($"{DateTime.Now}: {message}");
                        }
                    }
                    catch (Exception ex)
                    {

                        Console.WriteLine($"Logging error: {ex.Message}");
                    }
                }
            }
        }

        public static string ShowKeyboardInput(string defaultText, int maxLength)
        {
            string[] chunks = new string[8];
            for (int i = 0; i < 8; i++)
            {
                chunks[i] = defaultText.Length > i * 64 ? defaultText.Substring(i * 64, Math.Min(64, defaultText.Length - i * 64)) : "";
            }

            Function.Call(Hash.DISPLAY_ONSCREEN_KEYBOARD_WITH_LONGER_INITIAL_STRING, 4, "FMMC_KEY_TIP8", "", chunks[0], chunks[1], chunks[2], chunks[3], chunks[4], chunks[5], chunks[6], chunks[7], maxLength + 1);

            while (Function.Call<int>(Hash.UPDATE_ONSCREEN_KEYBOARD) == 0)
            {
                Yield();
            }

            if (Function.Call<int>(Hash.UPDATE_ONSCREEN_KEYBOARD) == 1)
            {
                return Function.Call<string>(Hash.GET_ONSCREEN_KEYBOARD_RESULT);
            }

            return null;
        }

        public static WeaponHash GetWeaponHashFromDisplayName(string displayName)
        {
            foreach (WeaponHash weaponHash in weaponHashCache)
            {
                string weaponDisplayName = Weapon.GetDisplayNameFromHash(weaponHash);

                if (weaponDisplayName.Equals(displayName, StringComparison.OrdinalIgnoreCase))
                {
                    return weaponHash;
                }
            }
            return WeaponHash.Unarmed;
        }
    }
}