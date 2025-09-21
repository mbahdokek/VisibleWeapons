using GTA;
using GTA.Math;
using GTA.Native;
using LemonUI.Elements;
using LemonUI.Menus;
using LemonUI.Scaleform;
using System;
using System.Collections.Generic;
using System.Drawing;
using static VisibleWpn.Config;

namespace VisibleWpn
{
    public class Menu : Script
    {
        private static readonly LemonUI.ObjectPool pool = new LemonUI.ObjectPool();
        private static readonly float MenuWidth = 384;
        private static readonly float MenuHeight = 128;
        private static readonly string BannerDictionary = "shopui_title_gr_gunmod";
        private static readonly string BannerImage = "shopui_title_gr_gunmod";
        private static readonly NativeMenu MainMenu = new NativeMenu("Visible Weapons", "Configurator", "", new ScaledTexture(PointF.Empty, new SizeF(MenuWidth, MenuHeight), BannerDictionary, BannerImage));
        private static readonly NativeMenu BackPosingMenu = new NativeMenu("Visible Weapons", "Adjust Gun Placement On Back ", "", new ScaledTexture(PointF.Empty, new SizeF(MenuWidth, MenuHeight), BannerDictionary, BannerImage));
        private static readonly NativeMenu FrontPosingMenu = new NativeMenu("Visible Weapons", "Adjust Gun Placement On Front ", "", new ScaledTexture(PointF.Empty, new SizeF(MenuWidth, MenuHeight), BannerDictionary, BannerImage));
        private static readonly NativeMenu RHipPoseMenu = new NativeMenu("Visible Weapons", "Adjust Gun Placement On Right Hip ", "", new ScaledTexture(PointF.Empty, new SizeF(MenuWidth, MenuHeight), BannerDictionary, BannerImage));
        private static readonly NativeMenu LHipPoseMenu = new NativeMenu("Visible Weapons", "Adjust Gun Placement On Left Hip", "", new ScaledTexture(PointF.Empty, new SizeF(MenuWidth, MenuHeight), BannerDictionary, BannerImage));
        private static readonly NativeMenu MiscMenu = new NativeMenu("Visible Weapons", "Miscellaneous Settings", "", new ScaledTexture(PointF.Empty, new SizeF(MenuWidth, MenuHeight), BannerDictionary, BannerImage));
        private static readonly NativeMenu SwapSlotMenu = new NativeMenu("Visible Weapons", "Swap Weapon Slot", "", new ScaledTexture(PointF.Empty, new SizeF(MenuWidth, MenuHeight), BannerDictionary, BannerImage));
        private static readonly CrClipAsset posingAnim = new CrClipAsset("mp_sleep", "bind_pose_180");
        private static Vector3 gunBackRot;
        private static Vector3 gunBackPos;
        private static Vector3 gunFrontPos;
        private static Vector3 gunFrontRot;
        private static Vector3 gunHipPos;
        private static Vector3 gunHipRot;
        private static Vector3 miscHipPos;
        private static Vector3 miscHipRot;
        private int poseMode = 0;
        private bool camCheck = false;
        private bool poseKeyPress = false;
        private bool forNPC = false;
        DateTime poseKeyStart;

        private static readonly List<NativeItem> MainMenuItem = new List<NativeItem>
        {
            new NativeItem("~r~Disable Visible Weapons", ""),
            new NativeItem("~b~Enable VisibleWeapons ~g~(All On: primary on Back)", ""),
            new NativeItem("~b~Enable VisibleWeapons ~g~(All On: primary on Front)", ""),
            new NativeItem("~b~Enable VisibleWeapons ~y~(Sidearm Only: hips)", ""),
            new NativeCheckboxItem("~r~Enable ~w~VisibleWeapons for ~y~NPC", npcEnable),
            new NativeListItem<string>("Gun Adjustment for", "Adjust Gun Placement options below will only be applied to what selected here", "Player", "NPC"),
            new NativeItem("Adjust Gun Placement (Back)", ""),
            new NativeItem("Adjust Gun Placement (Front/Chest)", ""),
            new NativeItem("Adjust Gun Placement (Right Hip)", ""),
            new NativeItem("Adjust Item Placement (Left Hip)", ""),
            new NativeItem("~b~Misc Settings", "NPC, Weapon slot swap, and other things is here. If not, it's only accessible through .ini")
        };

        public Menu()
        {
            Initialize();
        }
        private InstructionalButtons PosingButtonGFX;
        public void Initialize()
        {
            PosingButtonGFX = new InstructionalButtons();
            PosingButtonGFX.Add(new InstructionalButton("Exit Posing", Control.PhoneCancel));
            PosingButtonGFX.Add(new InstructionalButton("+", Control.PhoneRight));
            PosingButtonGFX.Add(new InstructionalButton("-", Control.PhoneLeft));
            PosingButtonGFX.Add(new InstructionalButton("Tilt Char", Control.MoveUpDown));
            PosingButtonGFX.Add(new InstructionalButton("Rotate Char", Control.MoveLeftRight));
            FrontPosingMenu.Parent = MainMenu;
            BackPosingMenu.Parent = MainMenu;
            LHipPoseMenu.Parent = MainMenu;
            RHipPoseMenu.Parent = MainMenu;
            MiscMenu.Parent = MainMenu;
            SwapSlotMenu.Parent = MiscMenu;

            pool.Add(MainMenu);
            pool.Add(BackPosingMenu);
            pool.Add(FrontPosingMenu);
            pool.Add(LHipPoseMenu);
            pool.Add(RHipPoseMenu);
            pool.Add(MiscMenu);
            pool.Add(SwapSlotMenu);
            Tick += OnTick;

            MenuParams();
            ItemFunctions();
            AddItemsToMenu(BackPosingMenu, BackPosingItem);
            AddItemsToMenu(FrontPosingMenu, FrontPosingItem);
            AddItemsToMenu(RHipPoseMenu, RHipPoseItem);
            AddItemsToMenu(LHipPoseMenu, LHipPoseItem);
            AddItemsToMenu(MiscMenu, OtherMenuItem);
            AddItemsToMenu(SwapSlotMenu, SwapSlotItems);
            AddItemsToMenu(SwapSlotMenu, SwapOffsetItems);
            AddItemsToMenu(SwapSlotMenu, SwapSlotMiscItems);
        }

        private void MenuParams()
        {
            AddItemsToMenu(MainMenu, MainMenuItem);

            BannerTxtConfig(MainMenu);
            BannerTxtConfig(FrontPosingMenu);
            BannerTxtConfig(BackPosingMenu);
            BannerTxtConfig(LHipPoseMenu);
            BannerTxtConfig(RHipPoseMenu);
            BannerTxtConfig(MiscMenu);
            BannerTxtConfig(SwapSlotMenu);
            pool.ForEach<NativeMenu>(x =>
            {
                x.SoundOpened = null;
                x.SoundClose = null;
                x.SoundActivated = null;
                x.SoundLeftRight = null;
                x.SoundUpDown = null;
            });
            pool.ForEach<NativeMenu>(MainMenu =>
            {
                foreach (NativeItem Item in MainMenu.Items)
                {
                    Item.UseCustomBackground = true;
                    Item.Colors.BackgroundNormal = Color.FromArgb(180, 49, 49, 49);
                    Item.Colors.BackgroundHovered = Color.FromArgb(255, 39, 96, 36);
                    Item.UpdateColors();
                }
            });
        }

        private void OnTick(object sender, EventArgs e)
        {
            pool.Process();

            //new TextElement("gunBackPosX_2 " + gunBackPos.X, new PointF(50f, 58f), 0.5f).ScaledDraw();
            if ((Game.IsControlJustPressed(Control.LookBehind) && Game.IsControlPressed(Control.Reload) && Game.LastInputMethod == InputMethod.GamePad && !MainMenu.Visible) || Game.WasCheatStringJustEntered("VIWE") && Main.MC.IsIdle)
            {
                MainMenu.Visible = !MainMenu.Visible;
            }

            if (MainMenu.Visible)
            {
                //if (BackPosingMenu.Visible || FrontPosingMenu.Visible)
                //    return;
                if (forNPC)
                {
                    gunBackRot = backRot_NPC;
                    gunBackPos = backPos_NPC;
                    gunFrontRot = frontRot_NPC;
                    gunFrontPos = frontPos_NPC;
                    gunHipRot = hipR_Rot_NPC;
                    gunHipPos = hipR_Pos_NPC;
                    miscHipRot = hipL_Rot_NPC;
                    miscHipPos = hipL_Pos_NPC;
                }
                else
                {
                    gunBackRot = backRot;
                    gunBackPos = backPos;
                    gunFrontRot = frontRot;
                    gunFrontPos = frontPos;
                    gunHipRot = hipR_Rot;
                    gunHipPos = hipR_Pos;
                    miscHipRot = hipL_Rot;
                    miscHipPos = hipL_Pos;
                }
            }
            Posing();
        }

        private void AddItemsToMenu(NativeMenu menu, List<NativeItem> items)
        {
            foreach (var item in items)
            {
                menu.Add(item);
                item.TitleFont = GTA.UI.Font.ChaletComprimeCologneNotGamerName;
            }
        }

        private static readonly List<NativeItem> BackPosingItem = new List<NativeItem>
        {
            new NativeItem("Firearm Rotation X-axis"),
            new NativeItem("Firearm Rotation Y-axis"),
            new NativeItem("Firearm Rotation Z-axis"),
            new NativeItem("Firearm Position X-axis"),
            new NativeItem("Firearm Position Y-axis"),
            new NativeItem ("Firearm Position Z-axis"),
            new NativeItem ("~r~Save Adjustments"),
        };
        private static readonly List<NativeItem> FrontPosingItem = new List<NativeItem>
        {
            new NativeItem("Firearm Rotation X-axis"),
            new NativeItem("Firearm Rotation Y-axis"),
            new NativeItem("Firearm Rotation Z-axis"),
            new NativeItem("Firearm Position X-axis"),
            new NativeItem("Firearm Position Y-axis"),
            new NativeItem ("Firearm Position Z-axis"),
            new NativeItem ("~r~Save Adjustments"),
        };
        private static readonly List<NativeItem> RHipPoseItem = new List<NativeItem>
        {
            new NativeItem("Sidearm Rotation X-axis"),
            new NativeItem("Sidearm Rotation Y-axis"),
            new NativeItem("Sidearm Rotation Z-axis"),
            new NativeItem("Sidearm Position X-axis"),
            new NativeItem("Sidearm Position Y-axis"),
            new NativeItem ("Sidearm Position Z-axis"),
            new NativeItem ("~r~Save Adjustments"),
        };
        private static readonly List<NativeItem> LHipPoseItem = new List<NativeItem>
        {
            new NativeItem("Melee Rotation X-axis"),
            new NativeItem("Melee Rotation Y-axis"),
            new NativeItem("Melee Rotation Z-axis"),
            new NativeItem("Melee Position X-axis"),
            new NativeItem("Melee Position Y-axis"),
            new NativeItem ("Melee Position Z-axis"),
            new NativeItem("~r~Save Adjustments") ,
        };
        private static readonly List<NativeItem> OtherMenuItem = new List<NativeItem>
        {
            new NativeCheckboxItem("~b~Remove Guns ~g~on Dead/Arrested (Safer)", turnOff1),
            new NativeCheckboxItem("~b~Remove Guns ~g~when in a Car", turnOff2),
            new NativeCheckboxItem("~b~Remove Pistol ~g~(Right Hip)", noPistol),
            new NativeCheckboxItem("~b~Remove Melee ~g~(Left Hip)", noMelee),
            new NativeCheckboxItem("Put Weapon ~y~on Back Animation", "Disable this if you have problem with mods like Pull Your Guns Out", backAnim),
            new NativeListItem<int>("NPC Main Gun Mode", "0 = ~r~off, ~w~~n~1 = ~g~back, ~w~~n~2 = ~g~front", 0, 1, 2),
            new NativeListItem<int>("NPC Sides (OnHip) Mode", "0 = ~r~off, ~w~~n~1 = ~g~RightHip, ~w~~n~2 = ~g~LeftHip ~w~~n~ 3 = Both Hip is on", 0, 1, 2, 3),
            new NativeItem("Swap Weapon Slot", "Swap weapon to another slot and add offset to that weapon if you want (~r~Be careful! ~w~Recommended only for advanced users)")
        };
        private static readonly List<NativeItem> SwapSlotItems = new List<NativeItem>
        {
            new NativeItem("Add to ~b~Back ~w~Slot", "Put weapon to main gun ~b~(Back) ~w~slot"),
            new NativeItem("Add to ~b~Front ~w~Slot", "Put weapon to main gun ~b~(Front) ~w~slot. This slot won't work if Visible Weapons Primary on Back"),
            new NativeItem("Add to ~b~Right Hip ~w~Slot", "Put weapon to sidearm ~b~(right-hip) ~w~slot"),
            new NativeItem("Add to ~b~Left Hip ~w~Slot", "Put weapon to melee ~b~(left-hip) ~w~slot"),
            new NativeItem("Add to ~b~LHip StunGun ~w~Slot", "same as ~b~LeftHip ~y~but +100 Z-axis. ~w~Intended for gun-shaped weapon")
        };
        static readonly string desc = "Additional adjustment for position,rotation of each weapons listed in ";
        private static readonly List<NativeItem> SwapOffsetItems = new List<NativeItem>
        {
            new NativeItem("Edit Back Slot Offsets", desc + "Back Slot individually"),
            new NativeItem("Edit Front Slot Offsets", desc + "Front Slot individually"),
            new NativeItem("Edit Right Hip Slot Offsets",desc + "Right-Hip Slot individually"),
            new NativeItem("Edit Left Hip Slot Offsets", desc + "Left-Hip Slot individually"),
            new NativeItem("Edit LHip StunGun Slot Offsets", desc + "Left-Hip Melee (for gun-shaped weapon) Slot individually")
        };
        private static readonly List<NativeItem> SwapSlotMiscItems = new List<NativeItem>
        {
            new NativeCheckboxItem("~r~Use Only ~w~Weapons from Swap Slots", "Enable to make Visible Weapons uses only weapons you have set in Swap Weapon Slots (if it's not there it won't be displayed)", onlySwapSlotWeapons),
            new NativeListItem<int>("Swap Slot Apply Mode", "0 = Apply slot swap only to Player, ~n~1 = Apply to Player + NPC, ~n~2 = Apply slot swap only to NPC", 0, 1, 2)
        };

        private void ItemFunctions()
        {
            MainMenuItem[0].Activated += (sender, e) => DisableViWe();
            MainMenuItem[1].Activated += (sender, e) => EnableViWe1();
            MainMenuItem[2].Activated += (sender, e) => EnableViWe2();
            MainMenuItem[3].Activated += (sender, e) => EnableViWe3();
            NativeCheckboxItem enableNPC = MainMenuItem[4] as NativeCheckboxItem;
            enableNPC.CheckboxChanged += (sender, e) =>
            {
                SaveBool("EnableVisibleWeapons_NPC", enableNPC.Checked);
                string npcOnOff = enableNPC.Checked ? "~g~Enabled" : "~r~Disabled";
                GTA.UI.Screen.ShowSubtitle("Visible Weapons for NPC is " + npcOnOff, 3500);
                Load();
                NPC.Reset(1);
                NPC.Reset(2);
                NPC.Reset(3);
            };
            NPC_PlayerMode(MainMenuItem[5]);
            MainMenuItem[6].Activated += (sender, e) =>
            {
                if (Main.DoesExists(Main.WpnOnBack))
                {
                    MainMenu.Visible = false;
                    BackPosingMenu.Visible = true;
                    UpdateBack(gunBackPos, gunBackRot, false, forNPC);
                    GTA.UI.Screen.ShowSubtitle("You are in ~y~Posing Menu.\n ~w~Select ~b~Save Adjustments ~w~to save changes you've made.", 5000);
                }
                else GTA.UI.Screen.ShowSubtitle("~r~No Weapon Found on This Slot.\n ~w~Please holster the gun to that slot first", 4500);
            };
            MainMenuItem[7].Activated += (sender, e) =>
            {
                if (Main.DoesExists(Main.WpnOnFront))
                {
                    MainMenu.Visible = false;
                    FrontPosingMenu.Visible = true;
                    UpdateFront(gunFrontPos, gunFrontRot, false, forNPC);
                    GTA.UI.Screen.ShowSubtitle("You are in ~y~Posing Menu.\n ~w~Select ~b~Save Adjustments ~w~to save changes you've made.", 5000);
                }
                else GTA.UI.Screen.ShowSubtitle("~r~No Weapon Found on This Slot.\n ~w~Please holster the gun to that slot first", 4500);
            };
            MainMenuItem[8].Activated += (sender, e) =>
            {
                if (Main.DoesExists(Main.GunHipR))
                {
                    MainMenu.Visible = false;
                    RHipPoseMenu.Visible = true;
                    UpdateHipR(gunHipPos, gunHipRot, false, forNPC);
                    GTA.UI.Screen.ShowSubtitle("You are in ~y~Posing Menu.\n ~w~Select ~b~Save Adjustments ~w~to save changes you've made.", 5000);
                }
                else GTA.UI.Screen.ShowSubtitle("~r~No Weapon Found on This Slot.\n ~w~Please holster the gun to that slot first", 4500);
            };
            MainMenuItem[9].Activated += (sender, e) =>
            {
                if (Main.DoesExists(Main.ItemHipL))
                {
                    MainMenu.Visible = false;
                    LHipPoseMenu.Visible = true;
                    UpdateHipL(miscHipPos, miscHipRot, false, forNPC);
                    GTA.UI.Screen.ShowSubtitle("You are in ~y~Posing Menu.\n ~w~Select ~b~Save Adjustments ~w~to save changes you've made.", 5000);
                }
                else GTA.UI.Screen.ShowSubtitle("~r~No Weapon Found on This Slot.\n ~w~Please holster the gun to that slot first", 4500);
            };
            MainMenuItem[10].Activated += (sender, e) =>
            {
                MainMenu.Visible = false;
                MiscMenu.Visible = true;
            };

            //Misc Submenu
            NativeCheckboxItem turnOffCheck = OtherMenuItem[0] as NativeCheckboxItem;
            NativeCheckboxItem turnOffCheck1 = OtherMenuItem[1] as NativeCheckboxItem;
            NativeCheckboxItem hipCheck = OtherMenuItem[2] as NativeCheckboxItem;
            NativeCheckboxItem hipCheck1 = OtherMenuItem[3] as NativeCheckboxItem;
            NativeCheckboxItem animBack = OtherMenuItem[4] as NativeCheckboxItem;
            NativeListItem<int> npcMainGunMode = OtherMenuItem[5] as NativeListItem<int>;
            NativeListItem<int> npcSidesMode = OtherMenuItem[6] as NativeListItem<int>;
            turnOffCheck.CheckboxChanged += (sender, e) =>
            {
                SaveBool("DisableOnDeadOrArrested", turnOffCheck.Checked);
                if (turnOffCheck.Checked)
                    GTA.UI.Screen.ShowSubtitle("Attached guns will be removed when you die/arrested", 5000);
                Load();
            };
            turnOffCheck1.CheckboxChanged += (sender, e) =>
            {
                SaveBool("DisableInCar", turnOffCheck1.Checked);
                if (turnOffCheck1.Checked)
                    GTA.UI.Screen.ShowSubtitle("Attached guns will be removed when you are in a car", 5000);
                Load();
            };
            hipCheck.CheckboxChanged += (sender, e) =>
            {
                Main.CleanAll();
                SaveBool("DisablePistolHip", hipCheck.Checked);
                if (hipCheck.Checked)
                    GTA.UI.Screen.ShowSubtitle("Right Hip (Pistol) has been deactivated! You can re-equip now", 5000);
                Load();
            };
            hipCheck1.CheckboxChanged += (sender, e) =>
            {
                Main.CleanAll();
                SaveBool("DisableMeleeHip", hipCheck1.Checked);
                if (hipCheck1.Checked)
                    GTA.UI.Screen.ShowSubtitle("Left Hip (Melee) has been deactivated! You can re-equip now", 5000);
                Load();
            };
            animBack.CheckboxChanged += (sender, e) =>
            {
                SaveBool("AnimatePutGunToBack", animBack.Checked);
                if (animBack.Checked)
                    GTA.UI.Screen.ShowSubtitle("Put gun on back animation is Enabled", 5000);
                Load();
            };
            npcMainGunMode.SelectedItem = npcBackOrFront;
            npcMainGunMode.ItemChanged += (sender, e) =>
            {
                int npcMainGun = npcMainGunMode.SelectedItem;
                switch (npcMainGun)
                {
                    case 0:
                        SaveInt("NPCMainGunMode", 0);
                        GTA.UI.Screen.ShowSubtitle("NPC Main Gun: ~r~Off ~w~(Sidearms Only)", 3000);
                        break;
                    case 1:
                        SaveInt("NPCMainGunMode", 1);
                        GTA.UI.Screen.ShowSubtitle("NPC Main Gun: ~g~On Back", 3000);
                        break;
                    case 2:
                        SaveInt("NPCMainGunMode", 2);
                        GTA.UI.Screen.ShowSubtitle("NPC Main Gun: ~g~On Front", 3000);
                        break;
                }
                Load();
                NPC.Reset(1);
            };
            npcSidesMode.SelectedItem = npcSides;
            npcSidesMode.ItemChanged += (sender, e) =>
            {
                int npcSides = npcSidesMode.SelectedItem;
                switch (npcSides)
                {
                    case 0:
                        SaveInt("NPCSidesMode", 0);
                        GTA.UI.Screen.ShowSubtitle("NPC Sides: ~r~Off ~w~(Both Left-Right)", 3000);
                        break;
                    case 1:
                        SaveInt("NPCSidesMode", 1);
                        GTA.UI.Screen.ShowSubtitle("NPC Sides: ~g~RHip Only ~w~(Pistols slot)", 3000);
                        break;
                    case 2:
                        SaveInt("NPCSidesMode", 2);
                        GTA.UI.Screen.ShowSubtitle("NPC Sides: ~g~LHip Only ~w~(Melee slot)", 3000);
                        break;
                    case 3:
                        SaveInt("NPCSidesMode", 3);
                        GTA.UI.Screen.ShowSubtitle("NPC Sides: ~g~All On ~w~(Both Left-Right)", 3000);
                        break;
                }
                Load();
                NPC.Reset(2);
                NPC.Reset(3);
            };
            OtherMenuItem[7].Activated += (sender, e) =>
            {
                MainMenu.Visible = false;
                MiscMenu.Visible = false;
                SwapSlotMenu.Visible = true;
            };

            //Posing Submenu (Back)
            //When Closed, use Config value to revert changes to previously saved player value
            BackPosingItem[0].Activated += (sender, e) => PoseMode(13);
            BackPosingItem[1].Activated += (sender, e) => PoseMode(14);
            BackPosingItem[2].Activated += (sender, e) => PoseMode(15);
            BackPosingItem[3].Activated += (sender, e) => PoseMode(1);
            BackPosingItem[4].Activated += (sender, e) => PoseMode(2);
            BackPosingItem[5].Activated += (sender, e) => PoseMode(3);
            BackPosingItem[6].Activated += (sender, e) =>
            {
                UpdateBack(gunBackPos, gunBackRot, true, forNPC);
                if (forNPC) NPC.Reset(1);
            };
            BackPosingMenu.Closed += (sender, e) => UpdateBack(backPos, backRot, false, false);

            //Posing Submenu (Front)
            FrontPosingItem[0].Activated += (sender, e) => PoseMode(16);
            FrontPosingItem[1].Activated += (sender, e) => PoseMode(17);
            FrontPosingItem[2].Activated += (sender, e) => PoseMode(18);
            FrontPosingItem[3].Activated += (sender, e) => PoseMode(4);
            FrontPosingItem[4].Activated += (sender, e) => PoseMode(5);
            FrontPosingItem[5].Activated += (sender, e) => PoseMode(6);
            FrontPosingItem[6].Activated += (sender, e) =>
            {
                UpdateFront(gunFrontPos, gunFrontRot, true, forNPC);
                if (forNPC) NPC.Reset(1);
            };
            FrontPosingMenu.Closed += (sender, e) => UpdateFront(frontPos, frontRot, false, false);

            //Hip Submenu (Right)
            RHipPoseItem[0].Activated += (sender, e) => PoseMode(19);
            RHipPoseItem[1].Activated += (sender, e) => PoseMode(20);
            RHipPoseItem[2].Activated += (sender, e) => PoseMode(21);
            RHipPoseItem[3].Activated += (sender, e) => PoseMode(7);
            RHipPoseItem[4].Activated += (sender, e) => PoseMode(8);
            RHipPoseItem[5].Activated += (sender, e) => PoseMode(9);
            RHipPoseItem[6].Activated += (sender, e) =>
            {
                UpdateHipR(gunHipPos, gunHipRot, true, forNPC);
                if (forNPC) NPC.Reset(2);
            };
            RHipPoseMenu.Closed += (sender, e) => UpdateHipR(hipR_Pos, hipR_Rot, false, false);

            //Hip Submenu (Left)
            LHipPoseItem[0].Activated += (sender, e) => PoseMode(22);
            LHipPoseItem[1].Activated += (sender, e) => PoseMode(23);
            LHipPoseItem[2].Activated += (sender, e) => PoseMode(24);
            LHipPoseItem[3].Activated += (sender, e) => PoseMode(10);
            LHipPoseItem[4].Activated += (sender, e) => PoseMode(11);
            LHipPoseItem[5].Activated += (sender, e) => PoseMode(12);
            LHipPoseItem[6].Activated += (sender, e) =>
            {
                UpdateHipL(miscHipPos, miscHipRot, true, forNPC);
                if (forNPC) NPC.Reset(3);
            };
            LHipPoseMenu.Closed += (sender, e) => UpdateHipL(hipL_Pos, hipL_Rot, false, false);

            //Swap Slot Submenu
            SwapSlotItems[0].Activated += (sender, e) => EditSlot("Back_Slot");
            SwapSlotItems[1].Activated += (sender, e) => EditSlot("Front_Slot");
            SwapSlotItems[2].Activated += (sender, e) => EditSlot("RightHip_Slot");
            SwapSlotItems[3].Activated += (sender, e) => EditSlot("LeftHip_Slot");
            SwapSlotItems[4].Activated += (sender, e) => EditSlot("LHip_StunGun_Slot");
            SwapOffsetItems[0].Activated += (sender, e) => EditOffsets("Back_Slot");
            SwapOffsetItems[1].Activated += (sender, e) => EditOffsets("Front_Slot");
            SwapOffsetItems[2].Activated += (sender, e) => EditOffsets("RightHip_Slot");
            SwapOffsetItems[3].Activated += (sender, e) => EditOffsets("LeftHip_Slot");
            SwapOffsetItems[4].Activated += (sender, e) => EditOffsets("LHip_StunGun_Slot");
            NativeCheckboxItem onlyUseSlotSwap = SwapSlotMiscItems[0] as NativeCheckboxItem;
            NativeListItem<int> slotApplyItem = SwapSlotMiscItems[1] as NativeListItem<int>;
            slotApplyItem.SelectedItem = applySwapMode;
            slotApplyItem.ItemChanged += (sender, e) =>
            {
                // Map the selected string to the enum
                int selectedMode = slotApplyItem.SelectedItem;
                SaveInt("SlotSwapMode", selectedMode);
                Load();
                NPC.Reset(1);
                NPC.Reset(2);
                NPC.Reset(3);
            };
            onlyUseSlotSwap.CheckboxChanged += (sender, e) =>
            {
                SaveBool("OnlyUseWeaponsInSwapSlot", onlyUseSlotSwap.Checked);
                if (onlyUseSlotSwap.Checked)
                    GTA.UI.Screen.ShowSubtitle("Visible Weapons will now only use weapons you set on the Swap Slot", 5000);
                Load();
            };
        }

        private void DisableViWe()
        {
            Main.Mode = 0;
            SaveInt("VisibleWeapons_Mode", 0);
            GTA.UI.Screen.ShowSubtitle("Visible Weapons ~r~is Disabled.\n ~w~Enable it by choosing the desired mode.", 5000);
        }
        private void EnableViWe1()
        {
            if (Main.Mode != 0)
                Main.CleanAll();
            Main.Mode = 1;
            SaveInt("VisibleWeapons_Mode", 1);
            GTA.UI.Screen.ShowSubtitle("~r~1st mode ~w~is selected and saved.\n Rifle/Carbine/SMG on ~g~back.", 5000);
        }
        private void EnableViWe2()
        {
            if (Main.Mode != 0)
                Main.CleanAll();
            Main.Mode = 2;
            SaveInt("VisibleWeapons_Mode", 2);
            GTA.UI.Screen.ShowSubtitle("~r~2nd mode ~w~is selected and saved.\n Rifle/Carbine/SMG on ~g~front-chest. \n ~w~Sniper & Heavy Guns on ~g~back.", 5000);
        }

        private void EnableViWe3()
        {
            if (noMelee || noPistol)
            {
                GTA.UI.Screen.ShowSubtitle("~r~No Pistol/No Melee ~w~option is on.\n Disable those in Misc Settings", 5000);
                return;
            }
            if (Main.Mode != 0)
                Main.CleanAll();
            Main.Mode = 3;
            SaveInt("VisibleWeapons_Mode", 3);
            GTA.UI.Screen.ShowSubtitle("~r~3rd mode ~w~is selected and saved.\n Only sidearms/meeles ~g~on hip ~w~is visible.", 5000);
        }

        private void NPC_PlayerMode(NativeItem item)
        {
            if (item is NativeListItem<string> listItem)
            {
                listItem.ItemChanged += (sender, e) =>
                {
                    switch (listItem.SelectedItem)
                    {
                        case "Player":
                            GTA.UI.Screen.ShowSubtitle("Gun Adjustment is set for ~y~Player");
                            forNPC = false;
                            break;
                        case "NPC":
                            GTA.UI.Screen.ShowSubtitle("Gun Adjustment is set for ~y~NPC");
                            forNPC = true;
                            break;
                    }
                };
            }
        }

        private void PoseMode(int mode)
        {
            if (mode >= 1 && mode <= 24)
            {
                camCheck = false;
                poseMode = mode;
            }
        }

        private void Posing()
        {
            Vector3 posValue = Vector3.Zero;
            PosingButtonGFX.Visible = false;
            BackPosingMenu.AcceptsInput = BackPosingMenu.Visible;
            FrontPosingMenu.AcceptsInput = FrontPosingMenu.Visible;
            RHipPoseMenu.AcceptsInput = RHipPoseMenu.Visible;
            LHipPoseMenu.AcceptsInput = LHipPoseMenu.Visible;
            //Posing Start
            if (poseMode == 0)
                return;
            BackPosingMenu.AcceptsInput = false;
            FrontPosingMenu.AcceptsInput = false;
            RHipPoseMenu.AcceptsInput = false;
            LHipPoseMenu.AcceptsInput = false;
            PosingButtonGFX.Visible = true;
            PosingButtonGFX.Draw();
            PosingHelper();
            //Indicator
            if (poseMode <= 3)
                posValue = gunBackPos;
            else if (poseMode <= 6)
                posValue = gunFrontPos;
            else if (poseMode <= 9)
                posValue = gunHipPos;
            else if (poseMode <= 12)
                posValue = miscHipPos;
            else if (poseMode <= 15)
                posValue = gunBackRot;
            else if (poseMode <= 18)
                posValue = gunFrontRot;
            else if (poseMode <= 21)
                posValue = gunHipRot;
            else if (poseMode <= 24)
                posValue = miscHipRot;
            GTA.UI.Screen.ShowSubtitle("Visible Weapons is on ~y~Posing Mode.\n ~w~current XYZ value is set to: ~g~\n" + posValue);
            //Adjustment Call by Key
            if (Game.IsControlPressed(Control.PhoneLeft) || Game.IsControlPressed(Control.PhoneRight))
            {
                if (!poseKeyPress)
                {
                    poseKeyStart = DateTime.Now;
                    poseKeyPress = true;
                }
                TimeSpan timer = DateTime.Now - poseKeyStart;
                bool faster = timer.TotalSeconds > 1;
                float posDelta = Game.IsControlPressed(Control.PhoneLeft) ? -0.0001f : 0.0001f;
                float rotDelta = Game.IsControlPressed(Control.PhoneLeft) ? -0.05f : 0.05f;
                if (faster)
                {
                    posDelta *= 15;
                    rotDelta *= 15;
                }
                if (poseMode >= 1 && poseMode <= 12)
                {
                    if (poseMode <= 3)
                    {
                        gunBackPos = UpdatePos(gunBackPos, poseMode, posDelta);
                        UpdateBack(gunBackPos, gunBackRot, false, forNPC);
                    }
                    else if (poseMode <= 6)
                    {
                        gunFrontPos = UpdatePos(gunFrontPos, poseMode - 3, posDelta);
                        UpdateFront(gunFrontPos, gunFrontRot, false, forNPC);
                    }
                    else if (poseMode <= 9)
                    {
                        gunHipPos = UpdatePos(gunHipPos, poseMode - 6, posDelta);
                        UpdateHipR(gunHipPos, gunHipRot, false, forNPC);
                    }
                    else
                    {
                        miscHipPos = UpdatePos(miscHipPos, poseMode - 9, posDelta);
                        UpdateHipL(miscHipPos, miscHipRot, false, forNPC);
                    }
                }
                else if (poseMode >= 13 && poseMode <= 24)
                {
                    if (poseMode <= 15)
                    {
                        gunBackRot = UpdateRot(gunBackRot, poseMode - 12, rotDelta);
                        UpdateBack(gunBackPos, gunBackRot, false, forNPC);
                    }
                    else if (poseMode <= 18)
                    {
                        gunFrontRot = UpdateRot(gunFrontRot, poseMode - 15, rotDelta);
                        UpdateFront(gunFrontPos, gunFrontRot, false, forNPC);
                    }
                    else if (poseMode <= 21)
                    {
                        gunHipRot = UpdateRot(gunHipRot, poseMode - 18, rotDelta);
                        UpdateHipR(gunHipPos, gunHipRot, false, forNPC);
                    }
                    else
                    {
                        miscHipRot = UpdateRot(miscHipRot, poseMode - 21, rotDelta);
                        UpdateHipL(miscHipPos, miscHipRot, false, forNPC);
                    }
                }
            }
            else
            {
                poseKeyPress = false;
            }
            Vector3 UpdatePos(Vector3 pos, int mode, float delta)
            {
                switch (mode)
                {
                    case 1: pos.X += delta; break;
                    case 2: pos.Y += delta; break;
                    case 3: pos.Z += delta; break;
                }
                return pos;
            }
            Vector3 UpdateRot(Vector3 rot, int mode, float delta)
            {
                switch (mode)
                {
                    case 1: rot.X += delta; break;
                    case 2: rot.Y += delta; break;
                    case 3: rot.Z += delta; break;
                }
                return rot;
            }
            //Exit Posing Mode
            if (Game.IsControlJustPressed(Control.PhoneCancel))
            {
                if (Main.MC.IsPlayingAnimation(posingAnim))
                    Main.MC.StopAnimation(posingAnim, AnimationBlendDelta.InstantBlendOut);
                poseMode = 0;
            }
        }

        private void EditSlot(string slotName)
        {
            string currentValue = iniFile.GetValue("SLOT_SWAP", slotName, "");
            GTA.UI.Screen.ShowSubtitle($"Enter weapons for ~y~{slotName}, ~w~separated by comma ~n~example: ~g~WT_PIST~w~, ~b~WT_SMG ~w~~n~Use ~r~only ~w~HumanNameHash from weapons.meta (WT_)", 15000);
            string newValue = Utils.ShowKeyboardInput(currentValue, 500);

            if (newValue != null)
            {
                iniFile.SetValue("SLOT_SWAP", slotName, newValue);
                iniFile.Save();
                Load();
                NPC.Reset(1);
                NPC.Reset(2);
                NPC.Reset(3);
                Main.CleanAll();
                GTA.UI.Screen.ShowSubtitle($"~g~{slotName} updated", 5000);
            }
        }

        private void EditOffsets(string slotName)
        {
            string currentValue = iniFile.GetValue("SLOT_SWAP_OFFSET", slotName, "");
            GTA.UI.Screen.ShowSubtitle($"Enter offsets for ~y~{slotName}, ~r~match the order ~w~with the weapon ~n~Format: ~g~(x,y,z),~b~(x,y,z)~w~; ~g~(x,y,z),~b~(x,y,z) ~n~~g~1st () = Position ~b~2nd () = Rotation ~w~; is separator per weapon", 20000);
            string newValue = Utils.ShowKeyboardInput(currentValue, 500);

            if (newValue != null)
            {
                iniFile.SetValue("SLOT_SWAP_OFFSET", slotName, newValue);
                iniFile.Save();
                Load();
                NPC.Reset(1);
                NPC.Reset(2);
                NPC.Reset(3);
                Main.CleanAll();
                GTA.UI.Screen.ShowSubtitle($"~g~{slotName} offsets updated", 5000);
            }
        }

        private void UpdateBack(Vector3 Pos, Vector3 Rot, bool save, bool forNPC)
        {
            if (Main.DoesExists(Main.WpnOnBack))
            {
                if (save)
                {
                    if (!forNPC)
                    {
                        SaveFloat("Back_X_Position", Pos.X);
                        SaveFloat("Back_Y_Position", Pos.Y);
                        SaveFloat("Back_Z_Position", Pos.Z);
                        SaveFloat("Back_X_Rotation", Rot.X);
                        SaveFloat("Back_Y_Rotation", Rot.Y);
                        SaveFloat("Back_Z_Rotation", Rot.Z);
                    }
                    else
                    {
                        SaveFloatNPC("Back_X_Position", Pos.X);
                        SaveFloatNPC("Back_Y_Position", Pos.Y);
                        SaveFloatNPC("Back_Z_Position", Pos.Z);
                        SaveFloatNPC("Back_X_Rotation", Rot.X);
                        SaveFloatNPC("Back_Y_Rotation", Rot.Y);
                        SaveFloatNPC("Back_Z_Rotation", Rot.Z);
                    }
                    Load();
                    string npcAdj = forNPC ? "~r~NPC" : "~r~Player";
                    GTA.UI.Screen.ShowSubtitle("Changes to the " + npcAdj + " ~y~BackSlot ~w~have been ~g~saved", 5000);
                }
                Main.WpnOnBack.AttachTo(Main.MC.Bones[Bone.SkelSpine3], Pos, Rot);
            }
        }

        private void UpdateFront(Vector3 Pos, Vector3 Rot, bool save, bool forNPC)
        {
            if (Main.DoesExists(Main.WpnOnFront))
            {
                if (save)
                {
                    if (!forNPC)
                    {
                        SaveFloat("Front_X_Position", Pos.X);
                        SaveFloat("Front_Y_Position", Pos.Y);
                        SaveFloat("Front_Z_Position", Pos.Z);
                        SaveFloat("Front_X_Rotation", Rot.X);
                        SaveFloat("Front_Y_Rotation", Rot.Y);
                        SaveFloat("Front_Z_Rotation", Rot.Z);
                    }
                    else
                    {
                        SaveFloatNPC("Front_X_Position", Pos.X);
                        SaveFloatNPC("Front_Y_Position", Pos.Y);
                        SaveFloatNPC("Front_Z_Position", Pos.Z);
                        SaveFloatNPC("Front_X_Rotation", Rot.X);
                        SaveFloatNPC("Front_Y_Rotation", Rot.Y);
                        SaveFloatNPC("Front_Z_Rotation", Rot.Z);
                    }
                    Load();
                    string npcAdj = forNPC ? "~r~NPC" : "~r~Player";
                    GTA.UI.Screen.ShowSubtitle("Changes to the " + npcAdj + " ~y~FrontSlot ~w~have been ~g~saved", 5000);
                }
                Main.WpnOnFront.AttachTo(Main.MC.Bones[Bone.SkelSpine3], Pos, Rot);
            }
        }

        private void UpdateHipR(Vector3 Pos, Vector3 Rot, bool save, bool forNPC)
        {
            if (Main.DoesExists(Main.GunHipR))
            {
                if (save)
                {
                    if (!forNPC)
                    {
                        SaveFloat("RightHip_X_Position", Pos.X);
                        SaveFloat("RightHip_Y_Position", Pos.Y);
                        SaveFloat("RightHip_Z_Position", Pos.Z);
                        SaveFloat("RightHip_X_Rotation", Rot.X);
                        SaveFloat("RightHip_Y_Rotation", Rot.Y);
                        SaveFloat("RightHip_Z_Rotation", Rot.Z);
                    }
                    else
                    {
                        SaveFloatNPC("RightHip_X_Position", Pos.X);
                        SaveFloatNPC("RightHip_Y_Position", Pos.Y);
                        SaveFloatNPC("RightHip_Z_Position", Pos.Z);
                        SaveFloatNPC("RightHip_X_Rotation", Rot.X);
                        SaveFloatNPC("RightHip_Y_Rotation", Rot.Y);
                        SaveFloatNPC("RightHip_Z_Rotation", Rot.Z);
                    }
                    Load();
                    string npcAdj = forNPC ? "~r~NPC" : "~r~Player";
                    GTA.UI.Screen.ShowSubtitle("Changes to the " + npcAdj + " ~y~RightHipSlot ~w~have been ~g~saved", 5000);
                }
                Main.GunHipR.AttachTo(Main.MC.Bones[Bone.SkelPelvis], Pos, Rot);
            }
        }

        private void UpdateHipL(Vector3 Pos, Vector3 Rot, bool save, bool forNPC)
        {
            if (Main.DoesExists(Main.ItemHipL))
            {
                if (save)
                {
                    if (!forNPC)
                    {
                        SaveFloat("LeftHip_X_Position", Pos.X);
                        SaveFloat("LeftHip_Y_Position", Pos.Y);
                        SaveFloat("LeftHip_Z_Position", Pos.Z);
                        SaveFloat("LeftHip_X_Rotation", Rot.X);
                        SaveFloat("LeftHip_Y_Rotation", Rot.Y);
                        SaveFloat("LeftHip_Z_Rotation", Rot.Z);
                    }
                    else
                    {
                        SaveFloatNPC("LeftHip_X_Position", Pos.X);
                        SaveFloatNPC("LeftHip_Y_Position", Pos.Y);
                        SaveFloatNPC("LeftHip_Z_Position", Pos.Z);
                        SaveFloatNPC("LeftHip_X_Rotation", Rot.X);
                        SaveFloatNPC("LeftHip_Y_Rotation", Rot.Y);
                        SaveFloatNPC("LeftHip_Z_Rotation", Rot.Z);
                    }
                    Load();
                    string npcAdj = forNPC ? "~r~NPC" : "~r~Player";
                    GTA.UI.Screen.ShowSubtitle("Changes to the " + npcAdj + " ~y~LeftHipSlot ~w~have been ~g~saved", 4500);
                }
                Main.ItemHipL.AttachTo(Main.MC.Bones[Bone.SkelPelvis], Pos, Rot);
            }
        }

        private void PosingHelper()
        {
            Game.DisableAllControlsThisFrame();
            Game.EnableControlThisFrame(Control.MoveUpOnly);
            Game.EnableControlThisFrame(Control.MoveDownOnly);
            Game.EnableControlThisFrame(Control.MoveLeftOnly);
            Game.EnableControlThisFrame(Control.MoveRightOnly);
            Function.Call(Hash.SET_EVERYONE_IGNORE_PLAYER, Game.Player, true);
            if (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, posingAnim.ClipDictionary.ToString()))
                Function.Call(Hash.REQUEST_ANIM_DICT, posingAnim.ClipDictionary.ToString());
            else if (!Main.MC.IsPlayingAnimation(posingAnim))
                Main.MC.Task.PlayAnimation(posingAnim, AnimationBlendDelta.FastBlendIn, AnimationBlendDelta.FastBlendOut, -1, AnimationFlags.Loop | AnimationFlags.NotInterruptable, 0f);
            if (!camCheck)
            {
                GameplayCamera.RelativePitch = 0f;
                if ((poseMode >= 1 && poseMode <= 3) || (poseMode >= 13 && poseMode <= 15))
                    GameplayCamera.RelativeHeading = 0f;
                else if ((poseMode >= 4 && poseMode <= 6) || (poseMode >= 16 && poseMode <= 18))
                    GameplayCamera.RelativeHeading = 180f;
                else if ((poseMode >= 7 && poseMode <= 9) || (poseMode >= 19 && poseMode <= 21))
                    GameplayCamera.RelativeHeading = 120f;
                else if ((poseMode >= 10 && poseMode <= 12) || (poseMode >= 22 && poseMode <= 24))
                    GameplayCamera.RelativeHeading = -120f;
                camCheck = true;
            }
            if (Game.IsControlPressed(Control.MoveLeftOnly))
                Main.MC.Rotation += new Vector3(0f, 0f, 1f);
            if (Game.IsControlPressed(Control.MoveRightOnly))
                Main.MC.Rotation -= new Vector3(0f, 0f, 1f);
            if (Game.IsControlPressed(Control.MoveUpOnly))
                Main.MC.Rotation -= new Vector3(1f, 0f, 0f);
            if (Game.IsControlPressed(Control.MoveDownOnly))
                Main.MC.Rotation += new Vector3(1f, 0f, 0f);
            if (Game.IsControlPressed(Control.MoveUpOnly) && Game.IsControlPressed(Control.MoveRightOnly))
                Main.MC.Rotation -= new Vector3(1f, -1f, 0f);
            if (Game.IsControlPressed(Control.MoveUpOnly) && Game.IsControlPressed(Control.MoveLeftOnly))
                Main.MC.Rotation -= new Vector3(1f, 1f, 0f);
            if (Game.IsControlPressed(Control.MoveDownOnly) && Game.IsControlPressed(Control.MoveRightOnly))
                Main.MC.Rotation += new Vector3(-1f, 1f, 0f);
            if (Game.IsControlPressed(Control.MoveDownOnly) && Game.IsControlPressed(Control.MoveLeftOnly))
                Main.MC.Rotation += new Vector3(-1f, -1f, 0f);
        }

        private void BannerTxtConfig(NativeMenu menu)
        {
            menu.BannerText.Font = GTA.UI.Font.ChaletComprimeCologne;
            menu.BannerText.Color = Color.FromArgb(255, 39, 96, 36);
            menu.BannerText.Scale = 1.35f;
            menu.BannerText.Outline = true;
            menu.NameFont = GTA.UI.Font.RockstarTag;
        }
    }
}
