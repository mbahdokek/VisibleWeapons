using GTA;
using GTA.Math;
using GTA.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using static VisibleWpn.Config;

namespace VisibleWpn
{
    public class NPC : Script
    {
        private static readonly Dictionary<Ped, Weapon> lastMainGun = new Dictionary<Ped, Weapon>();
        private static readonly Dictionary<Ped, Weapon> lastSidearm = new Dictionary<Ped, Weapon>();
        private static readonly Dictionary<Ped, Weapon> lastMisc = new Dictionary<Ped, Weapon>();
        private static readonly Dictionary<Ped, Prop> propMainGun = new Dictionary<Ped, Prop>();
        private static readonly Dictionary<Ped, Prop> propSidearm = new Dictionary<Ped, Prop>();
        private static readonly Dictionary<Ped, Prop> propMisc = new Dictionary<Ped, Prop>();
        private static readonly Dictionary<Ped, int> npcWeaponCounts = new Dictionary<Ped, int>();
        private static Vector3 backOrFrontPos = Vector3.Zero;
        private static Vector3 backOrFrontRot = Vector3.Zero;
        private static readonly IEnumerable<WeaponHash> miscGroup = Main.MiscItems.Concat(Main.Melees);
        private static DateTime npcCleanupTimer = DateTime.Now;
        private static Vector3 gunShaped = Vector3.Zero;

        // Honestly, hate this NPC things, full of uncertainty, optimization-hell
        // Don't even try to rearangge things, it will break (race condition n shit)

        public NPC()
        {
            Tick += new EventHandler(OnTick);
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (npcEnable)
            {
                ProcessNPC(); //NPC Weapons
                CheckWeaponCount();
                if ((DateTime.Now - npcCleanupTimer).TotalSeconds > 5) // GC Interval
                {
                    CleanUp();
                    npcCleanupTimer = DateTime.Now;
                }
            }
        }

        public static void ProcessNPC()
        {
            Vector3 playerPos = Game.Player.Character.Position;
            bool useNPCSlots = applySwapMode == 1 || applySwapMode == 2;

            Ped[] npcSource;
            if (npcRadius == 0)
                npcSource = World.GetAllPeds();
            else npcSource = World.GetNearbyPeds(Main.MC, npcRadius);

            foreach (Ped npc in npcSource)
            {
                if (!Main.DoesExists(npc) || !npc.IsHuman || npc.IsPlayer || npc.IsDead ||
                    npc.PedType == PedType.Player0 || npc.PedType == PedType.Player1 || npc.PedType == PedType.Player2 ||
                    excludedNPC.Contains(npc.PedType))
                    continue;

                if (npcSides == 1 || npcSides == 3)
                {
                    var wpnFilter = useNPCSlots ? swapSidearms.Select(n => Utils.GetWeaponHashFromDisplayName(n)) : Main.Sidearms.Cast<WeaponHash>();
                    UpdateNPC(npc, lastSidearm, propSidearm, wpnFilter, Bone.SkelPelvis, hipR_Pos_NPC, hipR_Rot_NPC, new[] { WeaponGroup.Pistol });
                    InitializeNPC(npc, lastSidearm, propSidearm, wpnFilter, Bone.SkelPelvis, hipR_Pos_NPC, hipR_Rot_NPC, new[] { WeaponGroup.Pistol });
                }

                if (npcBackOrFront == 1)
                {
                    backOrFrontPos = backPos_NPC;
                    backOrFrontRot = backRot_NPC;
                }
                else if (npcBackOrFront == 2)
                {
                    backOrFrontPos = frontPos_NPC;
                    backOrFrontRot = frontRot_NPC;
                }

                if (npcBackOrFront != 0)
                {
                    IEnumerable<WeaponHash> wpnFilter;
                    string[] swapLists;
                    if (npcBackOrFront == 1)
                    {
                        swapLists = swapMainGuns;
                    }
                    if (npcBackOrFront == 2)
                    {
                        swapLists = swapMainGuns2;
                    }
                    else swapLists = null;

                    wpnFilter = useNPCSlots ? swapLists.Select(n => Utils.GetWeaponHashFromDisplayName(n)) : Main.MainGuns.Cast<WeaponHash>();
                    UpdateNPC(npc, lastMainGun, propMainGun, wpnFilter, Bone.SkelSpine3, backOrFrontPos, backOrFrontRot, Utils.MainWpnGroup);
                    InitializeNPC(npc, lastMainGun, propMainGun, wpnFilter, Bone.SkelSpine3, backOrFrontPos, backOrFrontRot, Utils.MainWpnGroup);
                }

                if (npcSides == 2 || npcSides == 3)
                {
                    var wpnFilter = useNPCSlots ? swapMelees.Concat(swapMiscItems).Select(n => Utils.GetWeaponHashFromDisplayName(n)) : miscGroup.Cast<WeaponHash>();
                    UpdateNPC(npc, lastMisc, propMisc, wpnFilter, Bone.SkelPelvis, hipL_Pos_NPC, hipL_Rot_NPC, Utils.HipLGroup);
                    InitializeNPC(npc, lastMisc, propMisc, wpnFilter, Bone.SkelPelvis, hipL_Pos_NPC, hipL_Rot_NPC, Utils.HipLGroup);
                }
            }
        }

        private static void InitializeNPC(Ped npc, Dictionary<Ped, Weapon> npcWeapon, Dictionary<Ped, Prop> npcWpnProp, IEnumerable<WeaponHash> wpnFilter, Bone attachBone, Vector3 position, Vector3 rotation, IEnumerable<WeaponGroup> wpnGroupEnum)
        {
            Vector3 gunShaped = Vector3.Zero;

            int currentWeaponCount = npc.Weapons.Count;

            if (!npcWeaponCounts.ContainsKey(npc))
                npcWeaponCounts.Add(npc, currentWeaponCount);

            // Initialize Weapon
            if (!npcWeapon.ContainsKey(npc))
            {
                List<Weapon> pickWeapons = npc.Weapons.Where(wpn => wpnFilter.Contains(wpn.Hash) || (Utils.AddonWeapon(wpn.Hash) && Utils.FilterGroup(wpn, wpnGroupEnum))).ToList();

                Weapon initWeapon = null;
                Weapon currentWpn = npc.Weapons.Current;
                Weapon selectWpn = npc.Weapons[Function.Call<WeaponHash>(Hash.GET_SELECTED_PED_WEAPON, npc)];
                Weapon bestWpn = npc.Weapons[Function.Call<WeaponHash>(Hash.GET_BEST_PED_WEAPON, npc)];

                if (pickWeapons.Contains(currentWpn))
                    initWeapon = currentWpn;
                else if (pickWeapons.Contains(selectWpn))
                    initWeapon = selectWpn;
                else if (pickWeapons.Contains(bestWpn))
                    initWeapon = bestWpn;
                else
                    initWeapon = pickWeapons.OrderByDescending(wpn => Utils.GetWeaponHUDStats(wpn.Hash).Damage * Utils.GetWeaponHUDStats(wpn.Hash).Speed).FirstOrDefault(); 

                if (initWeapon == null)
                    return;

                if (!npcWpnProp.ContainsKey(npc))
                {
                    if (Main.MiscItems.Contains(initWeapon.Hash))
                        gunShaped = new Vector3(0, 0, 100);

                    Prop wpnProp = MakeWeaponProp(npc, initWeapon, attachBone, position, rotation + gunShaped);
                    npcWeapon.Add(npc, initWeapon);
                    npcWpnProp.Add(npc, wpnProp);
                    Utils.Logger.Log($"Initializing weapon:{initWeapon.LocalizedName} for NPC {npc.Handle}:{npc.PedType}");

                    if (wpnProp.Model.Hash == 0 || !Main.DoesExists(wpnProp))
                    {
                        Utils.Logger.Log($"Prop init failed. Invalid prop model for NPC {npc.Handle}:{npc.PedType}. Retrying on next tick");
                        npcWpnProp[npc].Delete();
                        npcWpnProp.Remove(npc);
                        npcWeapon.Remove(npc);
                    }    
                }
            }
        }

        private static void UpdateNPC(Ped npc, Dictionary<Ped, Weapon> npcWeapon, Dictionary<Ped, Prop> npcWpnProp, IEnumerable<WeaponHash> wpnFilter, Bone attachBone, Vector3 position, Vector3 rotation, IEnumerable<WeaponGroup> wpnGroupEnum)
        {
            if (npcWeapon.ContainsKey(npc)) //Only execute for NPCs listed in Dict
            {
                // NPC pulls out weapon - delete prop
                if (wpnFilter.Contains(npc.Weapons.Current.Hash) || (Utils.AddonWeapon(npc.Weapons.Current.Hash) && Utils.FilterGroup(npc.Weapons.Current, wpnGroupEnum)))
                {
                    if (npcWpnProp.ContainsKey(npc) && Main.DoesExists(npc.Weapons.CurrentWeaponObject) && npc.Weapons.CurrentWeaponObject.IsVisible && Main.DoesExists((npcWpnProp[npc])))
                    {
                        RemoveProp(npc, npcWpnProp);
                        npcWeapon[npc] = npc.Weapons.Current;
                        Utils.Logger.Log($"NPC Weapon:{npcWeapon[npc].LocalizedName} from {npc.Handle}:{npc.PedType} is removed");
                    }

                    // Fucking finally! Bodyguard/followers, or any mod that strictly control NPCs current wpn (not a simple GiveWeapon). Don't ask me why this works, pure luck I'd say.
                    else if (!Main.DoesExists(npc.Weapons.CurrentWeaponObject))
                    {
                        if (npcWpnProp.ContainsKey(npc))
                            return;

                        if (Main.MiscItems.Contains(npcWeapon[npc].Hash))
                            gunShaped = new Vector3(0, 0, 100);

                        Prop wpnProp = MakeWeaponProp(npc, npc.Weapons.Current, attachBone, position, rotation + gunShaped);
                        if (Main.DoesExists(wpnProp))
                        {
                            if (!npcWpnProp.ContainsKey(npc))
                                npcWpnProp.Add(npc, wpnProp);
                            else npcWpnProp[npc] = wpnProp;
                            Utils.Logger.Log($"Weapon:{npcWeapon[npc].LocalizedName} holstered to NPC {npc.Handle}:{npc.PedType}. NPC is Bodyguard, right?");
                        }
                        else
                        {
                            Utils.Logger.Log($"Weapon:{npcWeapon[npc].LocalizedName} failed to holster on NPC {npc.Handle}:{npc.PedType}. NPC is Bodyguard, right?");
                        }
                    }
                }

                // NPC holstered the gun - make prop
                else if (npc.Weapons.Current.Group == WeaponGroup.Unarmed)
                {
                    if (npcWpnProp.ContainsKey(npc))
                        return;

                    if (Main.MiscItems.Contains(npcWeapon[npc].Hash))
                        gunShaped = new Vector3(0, 0, 100);

                    Prop wpnProp = MakeWeaponProp(npc, npcWeapon[npc], attachBone, position, rotation + gunShaped);
                    if (Main.DoesExists(wpnProp))
                    {
                        npcWpnProp.Add(npc, wpnProp);
                        Utils.Logger.Log($"Weapon:{npcWeapon[npc].LocalizedName} holstered to NPC {npc.Handle}:{npc.PedType}");
                    }
                    else
                    {
                        Utils.Logger.Log($"Weapon:{npcWeapon[npc].LocalizedName} failed to holster on NPC {npc.Handle}:{npc.PedType}");
                    }
                }
            }
        }

        private static void CheckWeaponCount()
        {
            foreach (Ped npc in npcWeaponCounts.Keys.ToList())
            {
                int currentCount = npc.Weapons.Count;
                if (npcWeaponCounts.TryGetValue(npc, out int lastCount) && currentCount != lastCount)
                {
                    ForceReInitNPC(npc);
                    npcWeaponCounts[npc] = currentCount;
                }
            }
        }

        private static void ForceReInitNPC(Ped npc)
        {
            if (lastMainGun.ContainsKey(npc))
                lastMainGun.Remove(npc);
            if (lastSidearm.ContainsKey(npc))
                lastSidearm.Remove(npc);
            if (lastMisc.ContainsKey(npc))
                lastMisc.Remove(npc);

            RemoveProp(npc, propMainGun);
            RemoveProp(npc, propSidearm);
            RemoveProp(npc, propMisc);

            Utils.Logger.Log($"Reinitializing NPC {npc.Handle} due to weapon count change");
        }

        public static void CleanUp()
        {
            List<Ped> toRemove = lastMainGun.Keys.Concat(lastSidearm.Keys).Concat(lastMisc.Keys)
                .Where(npc => !Main.DoesExists(npc) || npc.IsDead)
                .Distinct()
                .ToList();

            foreach (Ped npc in toRemove)
            {
                RemoveProp(npc, propMainGun);
                RemoveProp(npc, propSidearm);
                RemoveProp(npc, propMisc);
                lastMainGun.Remove(npc);
                lastSidearm.Remove(npc);
                lastMisc.Remove(npc);
                npcWeaponCounts.Remove(npc);
                Utils.Logger.Log($"NPC {npc.Handle} not found, cleaning up weapons.");
            }
        }

        public static void Reset(int mode)
        {
            Dictionary<Ped, Weapon> gunDict = null;
            Dictionary<Ped, Prop> propDict = null;

            switch (mode)
            {
                case 1:
                    gunDict = lastMainGun;
                    propDict = propMainGun;
                    break;
                case 2:
                    gunDict = lastSidearm;
                    propDict = propSidearm;
                    break;
                case 3:
                    gunDict = lastMisc;
                    propDict = propMisc;
                    break;
            }

            foreach (Ped npc in gunDict.Keys)
            {
                RemoveProp(npc, propDict);
            }
        }

        private static Prop MakeWeaponProp(Ped npc, Weapon weapon, Bone bone, Vector3 position, Vector3 rotation)
        {
            Prop weaponProp = Main.CreateGunProp(weapon, npc, weapon.Model);
            Main.GetAttachments(npc, weapon.Hash, weaponProp);
            weaponProp.AttachTo(npc.Bones[bone], position, rotation);
            return weaponProp;
        }

        private static void RemoveProp(Ped npc, Dictionary<Ped, Prop> propEntry)
        {
            if (propEntry.ContainsKey(npc))
            {
                if (Main.DoesExists(propEntry[npc]))
                {
                    propEntry[npc].Delete();
                    propEntry.Remove(npc);
                }
            }
        }

    }
}