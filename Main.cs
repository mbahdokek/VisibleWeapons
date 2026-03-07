using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using static VisibleWpn.Config;

//Public Static for External Access (Compatibility with other scripts)

namespace VisibleWpn
{
    public class Main : Script
    {
        public static int Mode = vwMode;
        public static Prop WpnOnBack;
        public static Prop GunHipR;
        public static Prop WpnOnFront;
        public static Prop ItemHipL;
        public static Ped MC = Game.Player.Character;
        private static readonly CrClipAsset anim = new CrClipAsset("amb@code_human_wander_idles@male@idle_a", "idle_c_backscratch");
        public static WeaponHash backWpn;
        public static WeaponHash rightHip;
        public static WeaponHash frontWpn;
        public static WeaponHash leftHip;
        public static bool useSwapSlot;
        public static Vector3 positionOffset = Vector3.Zero;
        public static Vector3 rotationOffset = Vector3.Zero;
        public static readonly WeaponHash[] MainGuns = new WeaponHash[47]
        {
            WeaponHash.SMG,
            WeaponHash.AssaultSMG,
            WeaponHash.CombatPDW,
            WeaponHash.AssaultRifle,
            WeaponHash.CarbineRifle,
            WeaponHash.AdvancedRifle,
            WeaponHash.MG,
            WeaponHash.CombatMG,
            WeaponHash.PumpShotgun,
            WeaponHash.AssaultShotgun,
            WeaponHash.BullpupShotgun,
            WeaponHash.SniperRifle,
            WeaponHash.HeavySniper,
            WeaponHash.Firework,
            WeaponHash.RPG,
            WeaponHash.SpecialCarbine,
            WeaponHash.BullpupRifle,
            WeaponHash.BullpupRifleMk2,
            WeaponHash.HomingLauncher,
            WeaponHash.Musket,
            WeaponHash.MarksmanRifle,
            WeaponHash.HeavyShotgun,
            WeaponHash.DoubleBarrelShotgun,
            WeaponHash.SawnOffShotgun,
            WeaponHash.Gusenberg,
            WeaponHash.AssaultrifleMk2,
            WeaponHash.CarbineRifleMk2,
            WeaponHash.MilitaryRifle,
            WeaponHash.HeavyRifle,
            WeaponHash.ServiceCarbine,
            WeaponHash.BattleRifle,
            WeaponHash.CompactRifle,
            WeaponHash.CombatMGMk2,
            WeaponHash.PumpShotgunMk2,
            WeaponHash.SweeperShotgun,
            WeaponHash.CombatShotgun,
            WeaponHash.HeavySniperMk2,
            WeaponHash.PrecisionRifle,
            WeaponHash.MarksmanRifleMk2,
            WeaponHash.SpecialCarbineMk2,
            WeaponHash.Minigun,
            WeaponHash.Widowmaker,
            WeaponHash.UnholyHellbringer,
            WeaponHash.GrenadeLauncher,
            WeaponHash.GrenadeLauncherSmoke,
            WeaponHash.Railgun,
            WeaponHash.RailgunXmas3
        };

        public static readonly WeaponHash[] Sidearms = new WeaponHash[23]
        {
            WeaponHash.Pistol,
            WeaponHash.PistolMk2,
            WeaponHash.CombatPistol,
            WeaponHash.APPistol,
            WeaponHash.Pistol50,
            WeaponHash.MarksmanPistol,
            WeaponHash.Revolver,
            WeaponHash.RevolverMk2,
            WeaponHash.DoubleActionRevolver,
            WeaponHash.CeramicPistol,
            WeaponHash.NavyRevolver,
            WeaponHash.PericoPistol,
            WeaponHash.WM29Pistol,
            WeaponHash.SNSPistol,
            WeaponHash.SNSPistolMk2,
            WeaponHash.HeavyPistol,
            WeaponHash.MachinePistol,
            WeaponHash.VintagePistol,
            WeaponHash.MicroSMG,
            WeaponHash.SMGMk2,
            WeaponHash.MiniSMG,
            WeaponHash.UpNAtomizer,
            WeaponHash.TacticalSMG
        };

        public static readonly WeaponHash[] MiscItems = new WeaponHash[5]
        {
            WeaponHash.StunGun,
            WeaponHash.StunGunMultiplayer,
            WeaponHash.CompactEMPLauncher,
            WeaponHash.SnowballLauncher,
            WeaponHash.CompactGrenadeLauncher
        };

        public static readonly WeaponHash[] Melees = new WeaponHash[13]
        {
            WeaponHash.Knife,
            WeaponHash.Nightstick,
            WeaponHash.SwitchBlade,
            WeaponHash.Dagger,
            WeaponHash.Machete,
            WeaponHash.FlareGun,
            WeaponHash.Flashlight,
            WeaponHash.Wrench,
            WeaponHash.Hammer,
            WeaponHash.BattleAxe,
            WeaponHash.Hatchet,
            WeaponHash.StoneHatchet,
            (WeaponHash)3670016037
        };

        public Main()
        {
            Tick += new EventHandler(OnTick);
            useSwapSlot = applySwapMode == 0 || applySwapMode == 1;
            Utils.CacheWeaponHashes();
            Utils.Logger.Empty();
        }

        private void OnTick(object sender, EventArgs e)
        {
            //new TextElement("Debug Path" + Config.GetPath(), new PointF(50f, 38f), 0.5f).ScaledDraw();
            MC = Game.Player.Character;

            // Mode 0 = Disable All
            if (Mode == 0 || !DoesExists(MC))
                CleanAll();

            //Disable inside car
            if ((MC.IsInVehicle() && MC.CurrentVehicle.Model.IsCar && turnOff2) || !MC.IsVisible)
            {
                Visible(WpnOnFront, false);
                Visible(GunHipR, false);
                Visible(WpnOnBack, false);
                Visible(ItemHipL, false);
            }
            else
            {
                Visible(WpnOnFront, true);
                Visible(GunHipR, true);
                Visible(WpnOnBack, true);
                Visible(ItemHipL, true);
            }
            //Check Dead/Arrest
            if (!Game.Player.IsPlaying && turnOff1)
                CleanAll();
            if (Game.Player.CanControlCharacter && Function.Call<bool>(Hash.IS_PLAYER_SCRIPT_CONTROL_ON, Game.Player) && !MC.IsInVehicle())
            {
                //Activation
                if ((Game.IsControlJustReleased(Control.SelectWeapon) || (Game.IsControlJustPressed(Control.SelectWeaponUnarmed) || Game.IsControlJustPressed(Control.SelectWeaponMelee) || Game.IsControlJustPressed(Control.SelectWeaponHandgun) ||
                    Game.IsControlJustPressed(Control.SelectWeaponHeavy) || Game.IsControlJustPressed(Control.SelectWeaponAutoRifle) || Game.IsControlJustPressed(Control.SelectWeaponShotgun) ||
                    Game.IsControlJustPressed(Control.SelectWeaponSmg) || Game.IsControlJustPressed(Control.SelectWeaponSniper) || Game.IsControlJustPressed(Control.SelectWeaponSpecial)) && Game.LastInputMethod == InputMethod.MouseAndKeyboard) && Mode != 0)
                {
                    Weapon gunInput = MC.Weapons.Current;

                    bool isPrimaryWeapon;
                    bool isSidearm;
                    bool isMiscItem;
                    bool isMeleeWeapon;
                    bool isMod = Utils.AddonWeapon(gunInput.Hash);
                    bool swapped = (swapMainGuns.Contains(gunInput.DisplayName) || swapMainGuns2.Contains(gunInput.DisplayName) || swapSidearms.Contains(gunInput.DisplayName) || swapMelees.Contains(gunInput.DisplayName) || swapMiscItems.Contains(gunInput.DisplayName));

                    if (onlySwapSlotWeapons && useSwapSlot)
                    {
                        isPrimaryWeapon = swapMainGuns.Contains(gunInput.DisplayName);
                        isSidearm = swapSidearms.Contains(gunInput.DisplayName);
                        isMiscItem = swapMiscItems.Contains(gunInput.DisplayName);
                        isMeleeWeapon = swapMelees.Contains(gunInput.DisplayName);
                    }
                    else
                    {
                        isPrimaryWeapon = ((swapMainGuns.Contains(gunInput.DisplayName) || swapMainGuns2.Contains(gunInput.DisplayName)) && useSwapSlot) || !swapped && (MainGuns.Contains(gunInput) || (isMod && (Utils.FilterGroup(gunInput, Utils.MainWpnGroup))));
                        isSidearm = (swapSidearms.Contains(gunInput.DisplayName) && useSwapSlot) || !swapped && (Sidearms.Contains(gunInput) || (isMod && gunInput.Group == WeaponGroup.Pistol));
                        isMiscItem = (swapMiscItems.Contains(gunInput.DisplayName) && useSwapSlot) || MiscItems.Contains(gunInput) ||
                                    (isMod && gunInput.Group == WeaponGroup.Stungun);
                        isMeleeWeapon = (swapMelees.Contains(gunInput.DisplayName) && useSwapSlot) || Melees.Contains(gunInput) ||
                                       (isMod && gunInput.Group == WeaponGroup.Melee);
                    }

                    if (Mode == 1)
                    {

                        if (isPrimaryWeapon && !swapMainGuns2.Contains(gunInput.DisplayName) && !isSidearm && !isMiscItem && !isMeleeWeapon)
                            OnBack();
                        else if (isSidearm && !noPistol)
                            RightHip();
                        else if ((isMiscItem || isMeleeWeapon) && !noMelee)
                            LeftHip();
                    }
                    if (Mode == 2)
                    {
                        if (isPrimaryWeapon)
                        {
                            if ((!swapped && (gunInput.Group == WeaponGroup.Heavy || gunInput.Group == WeaponGroup.Sniper)) || (swapped && (swapMainGuns.Contains(gunInput.DisplayName) && !swapMainGuns2.Contains(gunInput.DisplayName) && useSwapSlot)))
                                OnBack();
                            else
                                OnFront();
                        }
                        else if (isSidearm)
                        {
                            if ((!swapped && (gunInput.Group == WeaponGroup.SMG || gunInput.Group == WeaponGroup.Shotgun)) || (swapped && (!swapSidearms.Contains(gunInput.DisplayName) && useSwapSlot)))
                                OnFront();
                            else if (!noPistol)
                                RightHip();
                        }
                        else if ((isMiscItem || isMeleeWeapon) && !noMelee)
                        {
                            LeftHip();
                        }
                    }
                    else if (Mode == 3)
                    {
                        if (isSidearm)
                        {
                            RightHip();
                        }
                        else if (!noMelee)
                        {
                            if (isMiscItem || isMeleeWeapon)
                            {
                                LeftHip();
                            }
                        }
                    }
                }
                //Delete Gun if Found on Hand
                if (Function.Call<bool>(Hash.IS_PED_SWITCHING_WEAPON, MC))
                {
                    Wait(100);
                    if (DoesExists(WpnOnBack))
                    {
                        if (MC.Weapons.Current.Hash == backWpn)
                            WpnOnBack.Delete();
                    }
                    if (DoesExists(WpnOnFront))
                    {
                        if (MC.Weapons.Current.Hash == frontWpn)
                            WpnOnFront.Delete();
                    }
                    if (DoesExists(ItemHipL))
                    {
                        if (MC.Weapons.Current.Hash == leftHip)
                            ItemHipL.Delete();
                    }
                    if (DoesExists(GunHipR))
                    {
                        if (MC.Weapons.Current.Hash == rightHip)
                            GunHipR.Delete();
                    }
                }
            }
        }

        private static void OnBack()
        {
            if (DoesExists(WpnOnBack))
                WpnOnBack.Delete();
            backWpn = MC.Weapons.Current.Hash;
            WpnOnBack = CreateGunProp(backWpn, MC);
            GetAttachments(MC, backWpn, WpnOnBack);
            WpnOnBack.IsVisible = false;

            string weaponName = MC.Weapons.Current.DisplayName;
            if (useSwapSlot)
            {
                (positionOffset, rotationOffset) = GetCustomOffsets(weaponName, offsetsMain);
            }

            Vector3 position = backPos + positionOffset;
            Vector3 rotation = backRot + rotationOffset;

            AnimateGunOnBack();
            WpnOnBack.AttachTo(MC.Bones[Bone.SkelSpine3], position, rotation);

            //Delete gun if on hand
            while (Hud.IsComponentActive(HudComponent.WeaponWheel))
                Yield();
            Wait(50);
            if (MC.Weapons.Current.Hash == backWpn && !Hud.IsComponentActive(HudComponent.WeaponWheel)) //Check HUD to delay the deletion prior using select weapon other than TAB key)
                WpnOnBack.Delete();
            if (DoesExists(WpnOnBack))
                WpnOnBack.IsVisible = true;
        }

        private static void OnFront()
        {
            if (DoesExists(WpnOnFront))
                WpnOnFront.Delete();
            frontWpn = MC.Weapons.Current.Hash;
            WpnOnFront = CreateGunProp(frontWpn, MC);
            GetAttachments(MC, frontWpn, WpnOnFront);
            WpnOnFront.IsVisible = false;

            string weaponName = MC.Weapons.Current.DisplayName;
            if (useSwapSlot)
            {
                (positionOffset, rotationOffset) = GetCustomOffsets(weaponName, offsetsMain2);
            }

            Vector3 position = frontPos + positionOffset;
            Vector3 rotation = frontRot + rotationOffset;

            WpnOnFront.AttachTo(MC.Bones[Bone.SkelSpine3], position, rotation);

            //Delete gun duplicate
            while (Hud.IsComponentActive(HudComponent.WeaponWheel))
                Yield();
            Wait(50);
            if (MC.Weapons.Current.Hash == frontWpn && !Hud.IsComponentActive(HudComponent.WeaponWheel))
                WpnOnFront.Delete();
            if (DoesExists(WpnOnFront))
                WpnOnFront.IsVisible = true;
        }

        private static void RightHip()
        {
            if (DoesExists(GunHipR))
                GunHipR.Delete();
            rightHip = MC.Weapons.Current.Hash;
            GunHipR = CreateGunProp(rightHip, MC);
            GetAttachments(MC, rightHip, GunHipR);
            GunHipR.IsVisible = false;

            string weaponName = MC.Weapons.Current.DisplayName;
            if (useSwapSlot)
            {
                (positionOffset, rotationOffset) = GetCustomOffsets(weaponName, offsetsRhip);
            }

            Vector3 position = hipR_Pos + positionOffset;
            Vector3 rotation = hipR_Rot + rotationOffset;

            GunHipR.AttachTo(MC.Bones[Bone.SkelPelvis], position, rotation);

            //Delete duplicate
            while (Hud.IsComponentActive(HudComponent.WeaponWheel))
                Yield();
            Wait(50);
            if (MC.Weapons.Current.Hash == rightHip && !Hud.IsComponentActive(HudComponent.WeaponWheel))
                GunHipR.Delete();
            if (DoesExists(GunHipR))
                GunHipR.IsVisible = true;
        }

        private static void LeftHip()
        {
            if (DoesExists(ItemHipL))
                ItemHipL.Delete();
            leftHip = MC.Weapons.Current.Hash;
            ItemHipL = CreateGunProp(leftHip, MC);
            GetAttachments(MC, leftHip, ItemHipL);
            ItemHipL.IsVisible = false;

            string weaponName = MC.Weapons.Current.DisplayName;
            Vector3 gunShaped_melee = Vector3.Zero;
            Dictionary<string, (Vector3, Vector3)> offsets;
            if (MiscItems.Contains(leftHip) || swapMiscItems.Contains(weaponName))
            {
                gunShaped_melee = new Vector3(0, 0, 100);
                offsets = offsetsLhipMisc;
            }
            else offsets = offsetsLhip;

            if (useSwapSlot)
            {
                (positionOffset, rotationOffset) = GetCustomOffsets(weaponName, offsets);
            }

            Vector3 position = hipL_Pos + positionOffset;
            Vector3 rotation = hipL_Rot + gunShaped_melee + rotationOffset;

            ItemHipL.AttachTo(MC.Bones[Bone.SkelPelvis], position, rotation);

            //Dupli-Del
            while (Hud.IsComponentActive(HudComponent.WeaponWheel))
                Yield();
            Wait(50);
            if (MC.Weapons.Current.Hash == leftHip && !Hud.IsComponentActive(HudComponent.WeaponWheel))
                ItemHipL.Delete();
            if (DoesExists(ItemHipL))
                ItemHipL.IsVisible = true;
        }

        private void Visible(Entity slot, bool isVisible)
        {
            if (DoesExists(slot))
                slot.IsVisible = isVisible;
        }

        public static void GetAttachments(Ped ped, WeaponHash sourceWpn, Entity targetWpnObj)
        {
            foreach (var component in WeaponComponent.GetAllHashes()) //SHVDN NativeMemory saves the day again
            {
                if (ped != MC && component == WeaponComponentHash.FlashlightLight)
                    continue;

                if (Function.Call<bool>(Hash.HAS_PED_GOT_WEAPON_COMPONENT, ped, sourceWpn, component))
                {
                    //int tintCompID = Function.Call<int>(Hash.GET_WEAPON_OBJECT_COMPONENT_TINT_INDEX, sourceWpnObj, component);
                    int tintCompID = Function.Call<int>(Hash.GET_PED_WEAPON_COMPONENT_TINT_INDEX, ped, sourceWpn, component);
                    Function.Call(Hash.GIVE_WEAPON_COMPONENT_TO_WEAPON_OBJECT, targetWpnObj, component);
                    Function.Call(Hash.SET_WEAPON_OBJECT_COMPONENT_TINT_INDEX, targetWpnObj, component, tintCompID);
                }
            }
            //int tintID = Function.Call<int>(Hash.GET_WEAPON_OBJECT_TINT_INDEX, sourceWpnObj);
            int tintID = Function.Call<int>(Hash.GET_PED_WEAPON_TINT_INDEX, ped, sourceWpn);
            Function.Call(Hash.SET_WEAPON_OBJECT_TINT_INDEX, targetWpnObj, tintID);
            int camoID = Function.Call<int>(Hash.GET_PED_WEAPON_CAMO_INDEX, ped, sourceWpn);
            Function.Call(Hash.SET_WEAPON_OBJECT_CAMO_INDEX, targetWpnObj, camoID);
        }

        public static void CleanAll()
        {
            Entity[] gunObj = { WpnOnBack, WpnOnFront, GunHipR, ItemHipL };

            foreach (Entity obj in gunObj)
            {
                if (DoesExists(obj))
                {
                    obj.Delete();
                }
            }
        }

        public static bool DoesExists(Entity entity)
        {
            return Function.Call<bool>(Hash.DOES_ENTITY_EXIST, entity);
        }

        public static Prop CreateGunProp(WeaponHash source, Ped sourcePed)
        {
            Vector3 pos = MC.Position;
            return Function.Call<Prop>(Hash.CREATE_WEAPON_OBJECT, source, 0, pos.X, pos.Y, pos.Z, false, 1f, sourcePed.Weapons.CurrentWeaponObject.Model.Hash, false, true);
        }

        public static Prop CreateGunProp(WeaponHash source, Ped sourcePed, Model weaponModel)
        {
            Vector3 pos = sourcePed.Position;
            return Function.Call<Prop>(Hash.CREATE_WEAPON_OBJECT, source, 0, pos.X, pos.Y, pos.Z, false, 1f, weaponModel.Hash, false, true);
        }

        public static void AnimateGunOnBack()
        {
            //Animation
            if (!MC.IsPlayingAnimation(anim) && backAnim)
            {
                MC.Task.PlayAnimation(anim, AnimationBlendDelta.SlowBlendIn, AnimationBlendDelta.VerySlowBlendOut, 1500, (AnimationFlags)48, 0.5f);
            }
        }
    }
}
