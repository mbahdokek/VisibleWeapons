using GTA.Math;
using GTA;
using System.Collections.Generic;
using System.Linq;
using static VisibleWpn.Main;
using static VisibleWpn.Config;

//Allowing other script to use Reflection -> Delegate to spawn gun prop

namespace VisibleWpn
{
    public class External : Script
    {
        public static void Creator(Weapon gunInput)
        {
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
                    OnBack_ext(gunInput);
                else if (isSidearm && !noPistol)
                    RightHip_ext(gunInput);
                else if ((isMiscItem || isMeleeWeapon) && !noMelee)
                    LeftHip_ext(gunInput);
            }
            if (Mode == 2)
            {
                if (isPrimaryWeapon)
                {
                    if ((!swapped && (gunInput.Group == WeaponGroup.Heavy || gunInput.Group == WeaponGroup.Sniper)) || (swapped && (swapMainGuns.Contains(gunInput.DisplayName) && !swapMainGuns2.Contains(gunInput.DisplayName) && useSwapSlot)))
                        OnBack_ext(gunInput);
                    else
                        OnFront_ext(gunInput);
                }
                else if (isSidearm)
                {
                    if ((!swapped && (gunInput.Group == WeaponGroup.SMG || gunInput.Group == WeaponGroup.Shotgun)) || (swapped && (!swapSidearms.Contains(gunInput.DisplayName) && useSwapSlot)))
                        OnFront_ext(gunInput);
                    else if (!noPistol)
                        RightHip_ext(gunInput);
                }
                else if ((isMiscItem || isMeleeWeapon) && !noMelee)
                {
                    LeftHip_ext(gunInput);
                }
            }
            else if (Mode == 3)
            {
                if (isSidearm)
                {
                    RightHip_ext(gunInput);
                }
                else if (!noMelee)
                {
                    if (isMiscItem || isMeleeWeapon)
                    {
                        LeftHip_ext(gunInput);
                    }
                }
            }
        }

        private static void OnBack_ext(Weapon input)
        {
            if (DoesExists(WpnOnBack))
                WpnOnBack.Delete();
            backWpn = input.Hash;
            WpnOnBack = CreateGunProp(backWpn, MC, input.Model);
            GetAttachments(MC, backWpn, WpnOnBack);
            WpnOnBack.IsVisible = false;

            string weaponName = input.DisplayName;
            if (useSwapSlot)
            {
                (positionOffset, rotationOffset) = GetCustomOffsets(weaponName, offsetsMain);
            }

            Vector3 position = backPos + positionOffset;
            Vector3 rotation = backRot + rotationOffset;

            AnimateGunOnBack();
            WpnOnBack.AttachTo(MC.Bones[Bone.SkelSpine3], position, rotation);

            Script.Wait(50);

            if (DoesExists(WpnOnBack))
                WpnOnBack.IsVisible = true;
        }

        private static void OnFront_ext(Weapon input)
        {
            if (DoesExists(WpnOnFront))
                WpnOnFront.Delete();
            frontWpn = input.Hash;
            WpnOnFront = CreateGunProp(frontWpn, MC, input.Model);
            GetAttachments(MC, frontWpn, WpnOnFront);
            WpnOnFront.IsVisible = false;

            string weaponName = input.DisplayName;
            if (useSwapSlot)
            {
                (positionOffset, rotationOffset) = GetCustomOffsets(weaponName, offsetsMain2);
            }

            Vector3 position = frontPos + positionOffset;
            Vector3 rotation = frontRot + rotationOffset;

            WpnOnFront.AttachTo(MC.Bones[Bone.SkelSpine3], position, rotation);

            Script.Wait(50);

            if (DoesExists(WpnOnFront))
                WpnOnFront.IsVisible = true;
        }

        private static void RightHip_ext(Weapon input)
        {
            if (DoesExists(GunHipR))
                GunHipR.Delete();
            rightHip = input;
            GunHipR = CreateGunProp(rightHip, MC, input.Model);
            GetAttachments(MC, rightHip, GunHipR);
            GunHipR.IsVisible = false;

            string weaponName = input.DisplayName;
            if (useSwapSlot)
            {
                (positionOffset, rotationOffset) = GetCustomOffsets(weaponName, offsetsRhip);
            }

            Vector3 position = hipR_Pos + positionOffset;
            Vector3 rotation = hipR_Rot + rotationOffset;

            GunHipR.AttachTo(MC.Bones[Bone.SkelPelvis], position, rotation);

            Script.Wait(50);

            if (DoesExists(GunHipR))
                GunHipR.IsVisible = true;
        }

        private static void LeftHip_ext(Weapon input)
        {
            if (DoesExists(ItemHipL))
                ItemHipL.Delete();
            leftHip = input;
            ItemHipL = CreateGunProp(leftHip, MC, input.Model);
            GetAttachments(MC, leftHip, ItemHipL);
            ItemHipL.IsVisible = false;

            string weaponName = input.DisplayName;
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

            Script.Wait(50);

            if (DoesExists(ItemHipL))
                ItemHipL.IsVisible = true;
        }
    }
}
