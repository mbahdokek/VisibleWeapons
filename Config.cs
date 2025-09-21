using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace VisibleWpn
{
    public class Config : Script
    {
        public static string GetPath()
        {
            string codeBase = Assembly.GetExecutingAssembly().CodeBase;
            UriBuilder uri = new UriBuilder(codeBase);
            string path = Uri.UnescapeDataString(uri.Path);
            return Path.GetDirectoryName(path);
        }
        public static readonly ScriptSettings iniFile = ScriptSettings.Load(Path.Combine(GetPath(), "VisibleWeapons.ini"));
        public static float backX;
        public static float backY;
        public static float backZ;
        public static float backRotX;
        public static float backRotY;
        public static float backRotZ;
        public static float frontX;
        public static float frontY;
        public static float frontZ;
        public static float frontRotX;
        public static float frontRotY;
        public static float frontRotZ;
        public static float hipL_X;
        public static float hipL_Y;
        public static float hipL_Z;
        public static float hipL_X_Rot;
        public static float hipL_Y_Rot;
        public static float hipL_Z_Rot;
        public static float hipR_X;
        public static float hipR_Y;
        public static float hipR_Z;
        public static float hipR_X_Rot;
        public static float hipR_Y_Rot;
        public static float hipR_Z_Rot;
        public static int vwMode;
        public static bool turnOff1;
        public static bool turnOff2;
        public static bool noPistol;
        public static bool noMelee;
        public static bool npcEnable;
        public static bool debugLog;
        public static bool backAnim;
        public static bool onlySwapSlotWeapons;
        public static int npcBackOrFront;
        public static int npcSides;
        public static int applySwapMode;
        public static float npcRadius;
        public static float backX_NPC;
        public static float backY_NPC;
        public static float backZ_NPC;
        public static float backRotX_NPC;
        public static float backRotY_NPC;
        public static float backRotZ_NPC;
        public static float frontX_NPC;
        public static float frontY_NPC;
        public static float frontZ_NPC;
        public static float frontRotX_NPC;
        public static float frontRotY_NPC;
        public static float frontRotZ_NPC;
        public static float hipL_X_NPC;
        public static float hipL_Y_NPC;
        public static float hipL_Z_NPC;
        public static float hipL_X_Rot_NPC;
        public static float hipL_Y_Rot_NPC;
        public static float hipL_Z_Rot_NPC;
        public static float hipR_X_NPC;
        public static float hipR_Y_NPC;
        public static float hipR_Z_NPC;
        public static float hipR_X_Rot_NPC;
        public static float hipR_Y_Rot_NPC;
        public static float hipR_Z_Rot_NPC;
        public static Vector3 backPos;
        public static Vector3 backRot;
        public static Vector3 frontPos;
        public static Vector3 frontRot;
        public static Vector3 hipL_Pos;
        public static Vector3 hipL_Rot;
        public static Vector3 hipR_Pos;
        public static Vector3 hipR_Rot;
        public static Vector3 backPos_NPC;
        public static Vector3 backRot_NPC;
        public static Vector3 frontPos_NPC;
        public static Vector3 frontRot_NPC;
        public static Vector3 hipL_Pos_NPC;
        public static Vector3 hipL_Rot_NPC;
        public static Vector3 hipR_Pos_NPC;
        public static Vector3 hipR_Rot_NPC;
        public static PedType[] excludedNPC;
        public static string[] swapMainGuns;
        public static string[] swapMainGuns2;
        public static string[] swapSidearms;
        public static string[] swapMiscItems;
        public static string[] swapMelees;
        public static Dictionary<string, (Vector3, Vector3)> offsetsMain;
        public static Dictionary<string, (Vector3, Vector3)> offsetsMain2;
        public static Dictionary<string, (Vector3, Vector3)> offsetsRhip;
        public static Dictionary<string, (Vector3, Vector3)> offsetsLhip;
        public static Dictionary<string, (Vector3, Vector3)> offsetsLhipMisc;

        public Config()
        {
            Load();
        }

        public static void SaveFloat(string configID, float value)
        {
            iniFile.SetValue("PLACEMENT", configID, value.ToString(CultureInfo.InvariantCulture));
            iniFile.Save();
        }

        public static void SaveFloatNPC(string configID, float value)
        {
            iniFile.SetValue("PLACEMENT_NPC", configID, value.ToString(CultureInfo.InvariantCulture));
            iniFile.Save();
        }

        public static void SaveBool(string configID, bool value)
        {
            iniFile.SetValue("MISC", configID, value.ToString(CultureInfo.InvariantCulture));
            iniFile.Save();
        }

        public static void SaveInt(string configID, int value)
        {
            iniFile.SetValue("MISC", configID, value.ToString(CultureInfo.InvariantCulture));
            iniFile.Save();
        }

        public static void Load()
        {
            backX = iniFile.GetValue("PLACEMENT", "Back_X_Position", 0.075f, CultureInfo.InvariantCulture);
            backY = iniFile.GetValue("PLACEMENT", "Back_Y_Position", -0.15f, CultureInfo.InvariantCulture);
            backZ = iniFile.GetValue("PLACEMENT", "Back_Z_Position", -0.02f, CultureInfo.InvariantCulture);
            backRotX = iniFile.GetValue("PLACEMENT", "Back_X_Rotation", 0f, CultureInfo.InvariantCulture);
            backRotY = iniFile.GetValue("PLACEMENT", "Back_Y_Rotation", 165f, CultureInfo.InvariantCulture);
            backRotZ = iniFile.GetValue("PLACEMENT", "Back_Z_Rotation", 0f, CultureInfo.InvariantCulture);

            frontX = iniFile.GetValue("PLACEMENT", "Front_X_Position", 0f, CultureInfo.InvariantCulture);
            frontY = iniFile.GetValue("PLACEMENT", "Front_Y_Position", 0.23f, CultureInfo.InvariantCulture);
            frontZ = iniFile.GetValue("PLACEMENT", "Front_Z_Position", -0.02f, CultureInfo.InvariantCulture);
            frontRotX = iniFile.GetValue("PLACEMENT", "Front_X_Rotation", 195f, CultureInfo.InvariantCulture);
            frontRotY = iniFile.GetValue("PLACEMENT", "Front_Y_Rotation", 155f, CultureInfo.InvariantCulture);
            frontRotZ = iniFile.GetValue("PLACEMENT", "Front_Z_Rotation", -1.5f, CultureInfo.InvariantCulture);

            hipL_X = iniFile.GetValue("PLACEMENT", "LeftHip_X_Position", 0f, CultureInfo.InvariantCulture);
            hipL_Y = iniFile.GetValue("PLACEMENT", "LeftHip_Y_Position", -0.01f, CultureInfo.InvariantCulture);
            hipL_Z = iniFile.GetValue("PLACEMENT", "LeftHip_Z_Position", -0.22f, CultureInfo.InvariantCulture);
            hipL_X_Rot = iniFile.GetValue("PLACEMENT", "LeftHip_X_Rotation", 90f, CultureInfo.InvariantCulture);
            hipL_Y_Rot = iniFile.GetValue("PLACEMENT", "LeftHip_Y_Rotation", -105f, CultureInfo.InvariantCulture);
            hipL_Z_Rot = iniFile.GetValue("PLACEMENT", "LeftHip_Z_Rotation", 0f, CultureInfo.InvariantCulture);

            hipR_X = iniFile.GetValue("PLACEMENT", "RightHip_X_Position", 0f, CultureInfo.InvariantCulture);
            hipR_Y = iniFile.GetValue("PLACEMENT", "RightHip_Y_Position", -0.01f, CultureInfo.InvariantCulture);
            hipR_Z = iniFile.GetValue("PLACEMENT", "RightHip_Z_Position", 0.22f, CultureInfo.InvariantCulture);
            hipR_X_Rot = iniFile.GetValue("PLACEMENT", "RightHip_X_Rotation", -90f, CultureInfo.InvariantCulture);
            hipR_Y_Rot = iniFile.GetValue("PLACEMENT", "RightHip_Y_Rotation", 15f, CultureInfo.InvariantCulture);
            hipR_Z_Rot = iniFile.GetValue("PLACEMENT", "RightHip_Z_Rotation", 0f, CultureInfo.InvariantCulture);

            vwMode = iniFile.GetValue("MISC", "VisibleWeapons_Mode", 1, CultureInfo.InvariantCulture);
            turnOff1 = iniFile.GetValue("MISC", "DisableOnDeadOrArrested", true, CultureInfo.InvariantCulture);
            turnOff2 = iniFile.GetValue("MISC", "DisableInCar", true, CultureInfo.InvariantCulture);
            noPistol = iniFile.GetValue("MISC", "DisablePistolHip", false, CultureInfo.InvariantCulture);
            noMelee = iniFile.GetValue("MISC", "DisableMeleeHip", false, CultureInfo.InvariantCulture);
            backAnim = iniFile.GetValue("MISC", "AnimatePutGunToBack", false, CultureInfo.InvariantCulture);
            applySwapMode = iniFile.GetValue("MISC", "SlotSwapMode", 0, CultureInfo.InvariantCulture);
            onlySwapSlotWeapons = iniFile.GetValue("MISC", "OnlyUseWeaponsInSwapSlot", false, CultureInfo.InvariantCulture);
            npcEnable = iniFile.GetValue("MISC", "EnableVisibleWeapons_NPC", true, CultureInfo.InvariantCulture);
            npcBackOrFront = iniFile.GetValue("MISC", "NPCMainGunMode", 1, CultureInfo.InvariantCulture);
            npcSides = iniFile.GetValue("MISC", "NPCSidesMode", 3, CultureInfo.InvariantCulture);
            excludedNPC = ParsePed(iniFile.GetValue("MISC", "NPCExclusion", "", CultureInfo.InvariantCulture));
            npcRadius = iniFile.GetValue("MISC", "NPCRadius", 0.0f, CultureInfo.InvariantCulture);
            debugLog = iniFile.GetValue("MISC", "DebugLog", false, CultureInfo.InvariantCulture);

            backX_NPC = iniFile.GetValue("PLACEMENT_NPC", "Back_X_Position", 0.075f, CultureInfo.InvariantCulture);
            backY_NPC = iniFile.GetValue("PLACEMENT_NPC", "Back_Y_Position", -0.15f, CultureInfo.InvariantCulture);
            backZ_NPC = iniFile.GetValue("PLACEMENT_NPC", "Back_Z_Position", -0.02f, CultureInfo.InvariantCulture);
            backRotX_NPC = iniFile.GetValue("PLACEMENT_NPC", "Back_X_Rotation", 0f, CultureInfo.InvariantCulture);
            backRotY_NPC = iniFile.GetValue("PLACEMENT_NPC", "Back_Y_Rotation", 165f, CultureInfo.InvariantCulture);
            backRotZ_NPC = iniFile.GetValue("PLACEMENT_NPC", "Back_Z_Rotation", 0f, CultureInfo.InvariantCulture);

            //NPC
            frontX_NPC = iniFile.GetValue("PLACEMENT_NPC", "Front_X_Position", 0f, CultureInfo.InvariantCulture);
            frontY_NPC = iniFile.GetValue("PLACEMENT_NPC", "Front_Y_Position", 0.23f, CultureInfo.InvariantCulture);
            frontZ_NPC = iniFile.GetValue("PLACEMENT_NPC", "Front_Z_Position", -0.02f, CultureInfo.InvariantCulture);
            frontRotX_NPC = iniFile.GetValue("PLACEMENT_NPC", "Front_X_Rotation", 195f, CultureInfo.InvariantCulture);
            frontRotY_NPC = iniFile.GetValue("PLACEMENT_NPC", "Front_Y_Rotation", 155f, CultureInfo.InvariantCulture);
            frontRotZ_NPC = iniFile.GetValue("PLACEMENT_NPC", "Front_Z_Rotation", -1.5f, CultureInfo.InvariantCulture);

            hipL_X_NPC = iniFile.GetValue("PLACEMENT_NPC", "LeftHip_X_Position", 0f, CultureInfo.InvariantCulture);
            hipL_Y_NPC = iniFile.GetValue("PLACEMENT_NPC", "LeftHip_Y_Position", -0.01f, CultureInfo.InvariantCulture);
            hipL_Z_NPC = iniFile.GetValue("PLACEMENT_NPC", "LeftHip_Z_Position", -0.22f, CultureInfo.InvariantCulture);
            hipL_X_Rot_NPC = iniFile.GetValue("PLACEMENT_NPC", "LeftHip_X_Rotation", 90f, CultureInfo.InvariantCulture);
            hipL_Y_Rot_NPC = iniFile.GetValue("PLACEMENT_NPC", "LeftHip_Y_Rotation", -105f, CultureInfo.InvariantCulture);
            hipL_Z_Rot_NPC = iniFile.GetValue("PLACEMENT_NPC", "LeftHip_Z_Rotation", 0f, CultureInfo.InvariantCulture);

            hipR_X_NPC = iniFile.GetValue("PLACEMENT_NPC", "RightHip_X_Position", 0f, CultureInfo.InvariantCulture);
            hipR_Y_NPC = iniFile.GetValue("PLACEMENT_NPC", "RightHip_Y_Position", -0.01f, CultureInfo.InvariantCulture);
            hipR_Z_NPC = iniFile.GetValue("PLACEMENT_NPC", "RightHip_Z_Position", 0.22f, CultureInfo.InvariantCulture);
            hipR_X_Rot_NPC = iniFile.GetValue("PLACEMENT_NPC", "RightHip_X_Rotation", -90f, CultureInfo.InvariantCulture);
            hipR_Y_Rot_NPC = iniFile.GetValue("PLACEMENT_NPC", "RightHip_Y_Rotation", 15f, CultureInfo.InvariantCulture);
            hipR_Z_Rot_NPC = iniFile.GetValue("PLACEMENT_NPC", "RightHip_Z_Rotation", 0f, CultureInfo.InvariantCulture);

            swapMainGuns = ParseWeaponNames(iniFile.GetValue("SLOT_SWAP", "Back_Slot", "", CultureInfo.InvariantCulture));
            swapMainGuns2 = ParseWeaponNames(iniFile.GetValue("SLOT_SWAP", "Front_Slot", "", CultureInfo.InvariantCulture));
            swapSidearms = ParseWeaponNames(iniFile.GetValue("SLOT_SWAP", "RightHip_Slot", "", CultureInfo.InvariantCulture));
            swapMelees = ParseWeaponNames(iniFile.GetValue("SLOT_SWAP", "LeftHip_Slot", "", CultureInfo.InvariantCulture));
            swapMiscItems = ParseWeaponNames(iniFile.GetValue("SLOT_SWAP", "LHip_StunGun_Slot", "", CultureInfo.InvariantCulture));

            string customSlotOffset_main = iniFile.GetValue("SLOT_SWAP_OFFSET", "Back_Slot", "", CultureInfo.InvariantCulture);
            string customSlotOffset_main2 = iniFile.GetValue("SLOT_SWAP_OFFSET", "Front_Slot", "", CultureInfo.InvariantCulture);
            string customSlotOffset_rHip = iniFile.GetValue("SLOT_SWAP_OFFSET", "RightHip_Slot", "", CultureInfo.InvariantCulture);
            string customSlotOffset_lHip = iniFile.GetValue("SLOT_SWAP_OFFSET", "LeftHip_Slot", "", CultureInfo.InvariantCulture);
            string customSlotOffset_lhip_misc = iniFile.GetValue("SLOT_SWAP_OFFSET", "LHip_StunGun_Slot", "", CultureInfo.InvariantCulture);
            

            backPos = new Vector3(backX, backY, backZ);
            backRot = new Vector3(backRotX, backRotY, backRotZ);
            frontPos = new Vector3(frontX, frontY, frontZ);
            frontRot = new Vector3(frontRotX, frontRotY, frontRotZ);
            hipL_Pos = new Vector3(hipL_X, hipL_Y, hipL_Z);
            hipL_Rot = new Vector3(hipL_X_Rot, hipL_Y_Rot, hipL_Z_Rot);
            hipR_Pos = new Vector3(hipR_X, hipR_Y, hipR_Z);
            hipR_Rot = new Vector3(hipR_X_Rot, hipR_Y_Rot, hipR_Z_Rot);
            backPos_NPC = new Vector3(backX_NPC, backY_NPC, backZ_NPC);
            backRot_NPC = new Vector3(backRotX_NPC, backRotY_NPC, backRotZ_NPC);
            frontPos_NPC = new Vector3(frontX_NPC, frontY_NPC, frontZ_NPC);
            frontRot_NPC = new Vector3(frontRotX_NPC, frontRotY_NPC, frontRotZ_NPC);
            hipL_Pos_NPC = new Vector3(hipL_X_NPC, hipL_Y_NPC, hipL_Z_NPC);
            hipL_Rot_NPC = new Vector3(hipL_X_Rot_NPC, hipL_Y_Rot_NPC, hipL_Z_Rot_NPC);
            hipR_Pos_NPC = new Vector3(hipR_X_NPC, hipR_Y_NPC, hipR_Z_NPC);
            hipR_Rot_NPC = new Vector3(hipR_X_Rot_NPC, hipR_Y_Rot_NPC, hipR_Z_Rot_NPC);
            offsetsMain = ParseOffsets(customSlotOffset_main, swapMainGuns);
            offsetsMain2 = ParseOffsets(customSlotOffset_main2, swapMainGuns2);
            offsetsRhip = ParseOffsets(customSlotOffset_rHip, swapSidearms);
            offsetsLhip = ParseOffsets(customSlotOffset_lHip, swapMelees);
            offsetsLhipMisc = ParseOffsets(customSlotOffset_lhip_misc, swapMiscItems);
        }
        private static PedType[] ParsePed(string pedTypeList)
        {
            var validPedTypes = new List<PedType>();
            if (string.IsNullOrWhiteSpace(pedTypeList))
            {
                return Array.Empty<PedType>();
            }

            foreach (var entry in pedTypeList.Split(','))
            {
                try
                {
                    var pedType = (PedType)Enum.Parse(typeof(PedType), entry.Trim(), true);
                    if (Enum.IsDefined(typeof(PedType), pedType))
                    {
                        validPedTypes.Add(pedType);
                    }
                    else
                    {
                        Utils.Logger.Log($"Invalid PedType skipped: {entry.Trim()}");
                    }
                }
                catch (ArgumentException)
                {
                    Utils.Logger.Log($"Failed to parse PedType: {entry.Trim()}");
                }
            }
            return validPedTypes.ToArray();
        }

        private static string[] ParseWeaponNames(string weaponList)
        {
            return weaponList.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(w => w.Trim()).ToArray();
        }

        private static Dictionary<string, (Vector3 positionOffset, Vector3 rotationOffset)> ParseOffsets(string offsetList, string[] weaponNames)
        {
            var offsets = new Dictionary<string, (Vector3, Vector3)>();
            var entries = offsetList.Split(new[] { ';' }, StringSplitOptions.None);

            for (int i = 0; i < weaponNames.Length; i++)
            {
                Vector3 position = Vector3.Zero;
                Vector3 rotation = Vector3.Zero;

                if (i < entries.Length)
                {
                    var entry = entries[i].Trim();
                    if (!string.IsNullOrEmpty(entry))
                    {
                        var vectorParts = entry.Split(new[] { "),(" }, StringSplitOptions.RemoveEmptyEntries);

                        if (vectorParts.Length >= 1)
                        {
                            string posStr = vectorParts[0].TrimStart('(');
                            position = ParseVector3(posStr);
                        }

                        if (vectorParts.Length >= 2)
                        {
                            string rotStr = vectorParts[1].TrimEnd(')');
                            rotation = ParseVector3(rotStr);
                        }
                    }
                }
                offsets[weaponNames[i]] = (position, rotation);
            }

            return offsets;
        }

        private static Vector3 ParseVector3(string vectorString)
        {
            try
            {
                var values = vectorString.Trim('(', ')').Split(',')
                    .Select(float.Parse).ToArray();
                return new Vector3(values[0], values[1], values[2]);
            }
            catch
            {
                Utils.Logger.Log($"Invalid vector format: {vectorString}");
                return Vector3.Zero;
            }
        }

        public static (Vector3 position, Vector3 rotation) GetCustomOffsets(string wpnDisplayName, Dictionary<string, (Vector3, Vector3)> offsets)
        {
            if (string.IsNullOrEmpty(wpnDisplayName) || offsets == null)
            {
                return (Vector3.Zero, Vector3.Zero);
            }
            return offsets.TryGetValue(wpnDisplayName, out var result) ? result : (Vector3.Zero, Vector3.Zero);
        }
    }
}
