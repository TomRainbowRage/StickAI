using BepInEx;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using InControl;
using System.Drawing;
using System.Linq;
using HarmonyLib;
using LevelEditor;
using System.Reflection;
using System;
using System.Globalization;

namespace StickAI
{
    public class UI_Menu : MonoBehaviour
    {
        public bool EnableAISpawnMenu = true;

        public bool showWeaponSelect = false;
        public bool showSpawnMenu = true;
        public string chosenWeapon = "Null";

        public Character_AI_Stats current_build_stats = new Character_AI_Stats();

        public string forceMul = "3000";
        public string jumpForce = "25";
        public bool fly = false;
        public string reactionTime = "0.4";
        public bool goForGuns = false;
        public string targetingSmoothness = "0";
        public bool dontAImWhenAttacking = false;
        public bool infAmmo = false;
        public string punchForce = "100000";
        public string punchCooldown = "0.15";
        public string movementMulti = "1";
        public string blockForce = "1";
        public bool infBlock = false;
        public string health = "100";
        public string maxHealth = "100";
        public bool healthBar = false;
        public string AICharacterColor = "";

        //public Rect windowRect = new Rect(20, 20, 120, 50);
        public Rect AIWindowRect = new Rect(Screen.width - 300, 0, 300, 500);
        public Rect WeaponChooseWindowRect = new Rect(0, 0, 300, 700);
        public Vector2 scrollPosition;

        GUIStyle HeaderStyle;
        GUIStyle ButtonStyle;

        void Awake()
        {
            //NavMeshSurface
            
        }

        void Update()
        {
            if(Input.GetKeyDown(KeyCode.F10))
            {
                showSpawnMenu = !showSpawnMenu;
            }
        }

        void OnGUI()
        {
            /*

            GUI.BeginGroup(new Rect(1620, 0, 300, 500), "Spawn AI", "window");

            float groupWidth = 300;
            float groupHeight = 500;
            float groupWidthMid = groupWidth / 2;
            float groupHeightMid = groupHeight / 2;

            GUI.Box(new Rect(0, 0, 300, 500), "");

            GUI.Button(new Rect(groupWidthMid - (150 / 2), 450, 150, 35), "Spawn AI");



            GUI.EndGroup();

            */
            

            if(HeaderStyle == null)
            {
                HeaderStyle = new GUIStyle(GUI.skin.label);
                HeaderStyle.fontSize = 24;
                HeaderStyle.fontStyle = UnityEngine.FontStyle.Bold;
                HeaderStyle.alignment = TextAnchor.MiddleCenter;
            }
            if(ButtonStyle == null)
            {
                ButtonStyle = new GUIStyle();
                ButtonStyle.normal.textColor = UnityEngine.Color.white;
                ButtonStyle.alignment = TextAnchor.MiddleLeft;
            }

            if(showSpawnMenu)
            {
                AIWindowRect = GUI.Window(0, AIWindowRect, SpawnAIWindow, "Spawn AI");

                if (showWeaponSelect)
                {
                    WeaponChooseWindowRect = GUI.Window(1, WeaponChooseWindowRect, ChooseWeaponWindow, "Weapon Select");
                }
            }


            



        }

        void SpawnAIWindow(int windowID)
        {
            //GUI.Button(new Rect(10, 20, 100, 20), "Can't drag me");

            float groupWidth = 300;
            float groupHeight = 500;
            float groupWidthMid = groupWidth / 2;
            float groupHeightMid = groupHeight / 2;

            //GUI.Box(new Rect(0, 0, 300, 500), "");

            GUI.Label(new Rect(groupWidthMid - (150 / 2), 30, 150, 35), "Movement Speed"); forceMul = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 30, 50, 20), forceMul);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 50, 150, 35), "Jump Force"); jumpForce = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 50, 50, 20), jumpForce);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 70, 150, 35), "Can Fly"); fly = GUI.Toggle(new Rect((groupWidthMid - (150 / 2)) + 125, 67, 50, 20), fly, "");

            GUI.Label(new Rect(groupWidthMid - (150 / 2), 100, 150, 35), "Reaction Time"); reactionTime = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 100, 50, 20), reactionTime);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 120, 150, 35), "Go For Guns"); goForGuns = GUI.Toggle(new Rect((groupWidthMid - (150 / 2)) + 125, 120, 50, 20), goForGuns, "");
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 140, 150, 35), "Target Aim Time"); targetingSmoothness = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 140, 50, 20), targetingSmoothness);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 160, 150, 35), "No Aim Attacking"); dontAImWhenAttacking = GUI.Toggle(new Rect((groupWidthMid - (150 / 2)) + 125, 160, 50, 20), dontAImWhenAttacking, "");

            GUI.Label(new Rect(groupWidthMid - (150 / 2), 190, 150, 35), "Starting Weapon"); if (GUI.Button(new Rect((groupWidthMid - (150 / 2)) + 125, 190, 50, 20), chosenWeapon, ButtonStyle)) { showWeaponSelect = true; WeaponChooseWindowRect = new Rect(AIWindowRect.x - 350f, AIWindowRect.y, 300, 700); }
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 210, 150, 35), "Infinte Ammo"); infAmmo = GUI.Toggle(new Rect((groupWidthMid - (150 / 2)) + 125, 210, 50, 20), infAmmo, "");

            GUI.Label(new Rect(groupWidthMid - (150 / 2), 240, 150, 35), "Punch Force"); punchForce = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 240, 50, 20), punchForce);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 260, 150, 35), "Punch CD"); punchCooldown = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 260, 50, 20), punchCooldown);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 280, 150, 35), "Movement Multiplier"); movementMulti = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 280, 50, 20), movementMulti);

            GUI.Label(new Rect(groupWidthMid - (150 / 2), 310, 150, 35), "Block Force"); blockForce = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 310, 50, 20), blockForce);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 330, 150, 35), "Inf Block"); infBlock = GUI.Toggle(new Rect((groupWidthMid - (150 / 2)) + 125, 330, 50, 20), infBlock, "");

            GUI.Label(new Rect(groupWidthMid - (150 / 2), 360, 150, 35), "Health"); health = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 360, 50, 20), health);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 380, 150, 35), "MaxHealth"); maxHealth = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 380, 50, 20), maxHealth);
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 400, 150, 35), "Has Health Bar"); healthBar = GUI.Toggle(new Rect((groupWidthMid - (150 / 2)) + 125, 400, 50, 20), healthBar, "");
            GUI.Label(new Rect(groupWidthMid - (150 / 2), 420, 150, 35), "AI Color"); AICharacterColor = GUI.TextField(new Rect((groupWidthMid - (150 / 2)) + 125, 420, 50, 20), AICharacterColor);

            if (GUI.Button(new Rect(groupWidthMid - (150 / 2), 450, 150, 35), "Spawn AI"))
            {
                SpawnAIButton();
            }

            GUI.DragWindow(new Rect(0, 0, 10000, 20));
        }

        void ChooseWeaponWindow(int windowID)
        {
            /*
            GUI.skin.GetStyle("label").fontSize = 12;
            GUI.skin.GetStyle("label").fontStyle = FontStyle.Normal;
            GUI.skin.GetStyle("label").alignment = TextAnchor.UpperLeft;
            */

            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Width(290), GUILayout.Height(700));


            if (GUILayout.Button("NONE")) { chosenWeapon = "Null"; showWeaponSelect = false; }
            GUILayout.Label("Pistols", HeaderStyle);
            if (GUILayout.Button("Pistol")) { chosenWeapon = "Pistol"; showWeaponSelect = false; }
            if (GUILayout.Button("Revolver")) { chosenWeapon = "Revolver"; showWeaponSelect = false; }
            if (GUILayout.Button("Deagle")) { chosenWeapon = "Deagle"; showWeaponSelect = false; }
            if (GUILayout.Button("Uzi")) { chosenWeapon = "Uzi"; showWeaponSelect = false; }
            if (GUILayout.Button("God Pistol")) { chosenWeapon = "God Pistol"; showWeaponSelect = false; }

            GUILayout.Label("Rifles", HeaderStyle);
            if (GUILayout.Button("AK 47")) { chosenWeapon = "AK 47"; showWeaponSelect = false; }
            if (GUILayout.Button("M16")) { chosenWeapon = "M16"; showWeaponSelect = false; }
            if (GUILayout.Button("M1")) { chosenWeapon = "M1"; showWeaponSelect = false; }
            if (GUILayout.Button("Sniper")) { chosenWeapon = "Sniper"; showWeaponSelect = false; }
            if (GUILayout.Button("Sawed Off")) { chosenWeapon = "Sawed Off"; showWeaponSelect = false; }
            if (GUILayout.Button("Miltary Shotgun")) { chosenWeapon = "Military Shotgun"; showWeaponSelect = false; }
            if (GUILayout.Button("Bouncer")) { chosenWeapon = "Bouncer"; showWeaponSelect = false; }

            GUILayout.Label("Explosives", HeaderStyle);
            if (GUILayout.Button("Grenade Launcher")) { chosenWeapon = "Grenade Launcher"; showWeaponSelect = false; }
            if (GUILayout.Button("Thruster")) { chosenWeapon = "Thruster"; showWeaponSelect = false; }
            if (GUILayout.Button("RPG")) { chosenWeapon = "RPG"; showWeaponSelect = false; }

            GUILayout.Label("Snake", HeaderStyle);
            if (GUILayout.Button("Gun")) { chosenWeapon = "Gun"; showWeaponSelect = false; }
            if (GUILayout.Button("Shotgun")) { chosenWeapon = "Shotgun"; showWeaponSelect = false; }
            if (GUILayout.Button("Grenade")) { chosenWeapon = "Grenade"; showWeaponSelect = false; }
            if (GUILayout.Button("Launcher")) { chosenWeapon = "Launcher"; showWeaponSelect = false; }
            if (GUILayout.Button("Minigun")) { chosenWeapon = "Snake Minigun"; showWeaponSelect = false; }
            if (GUILayout.Button("Flying Snake")) { chosenWeapon = "Flying Snake"; showWeaponSelect = false; }

            GUILayout.Label("Lava", HeaderStyle);
            if (GUILayout.Button("Spike Ball")) { chosenWeapon = "Spike Ball"; showWeaponSelect = false; }
            if (GUILayout.Button("Beam")) { chosenWeapon = "Beam"; showWeaponSelect = false; }
            if (GUILayout.Button("Stream")) { chosenWeapon = "Stream"; showWeaponSelect = false; }
            if (GUILayout.Button("Spray")) { chosenWeapon = "Spray"; showWeaponSelect = false; }
            if (GUILayout.Button("Spike Gun")) { chosenWeapon = "Spike Gun"; showWeaponSelect = false; }

            GUILayout.Label("Melee", HeaderStyle);
            if (GUILayout.Button("Sword")) { chosenWeapon = "Sword"; showWeaponSelect = false; }
            if (GUILayout.Button("Blink Dagger")) { chosenWeapon = "Blink Dagger"; showWeaponSelect = false; }
            if (GUILayout.Button("Spear")) { chosenWeapon = "Spear"; showWeaponSelect = false; }

            GUILayout.Label("Other", HeaderStyle);
            if (GUILayout.Button("Time Bubble")) { chosenWeapon = "Time Bubble"; showWeaponSelect = false; }
            if (GUILayout.Button("Laser")) { chosenWeapon = "Laser"; showWeaponSelect = false; }
            if (GUILayout.Button("Ice Gun")) { chosenWeapon = "Ice Gun"; showWeaponSelect = false; }
            if (GUILayout.Button("Black Hole")) { chosenWeapon = "Black Hole"; showWeaponSelect = false; }
            if (GUILayout.Button("Glue Gun")) { chosenWeapon = "Glue Gun"; showWeaponSelect = false; }
            if (GUILayout.Button("Minigun")) { chosenWeapon = "Minigun"; showWeaponSelect = false; }
            if (GUILayout.Button("Flame Thrower")) { chosenWeapon = "Flame Thrower"; showWeaponSelect = false; }
            if (GUILayout.Button(" ", ButtonStyle)) { }

            GUILayout.EndScrollView();


            GUI.DragWindow(new Rect(0, 0, 10000, 20));
        }

        void SpawnAIButton()
        {
            // MAKE CLASS WITH OBJECTS THEN CALL MAIN TO SPAWN AI WITH THOSE PARAMS
            // GET A WEAPON* FROM THE WEAPON CLASS FIND THINGY

            int WeapInde;

            if(chosenWeapon != "Null")
            {
                WeaponSelectionHandler.SingleWeaponUI weaponUI = (WeaponSelectionHandler.SingleWeaponUI)PrivateRevert.RunPrivateFunction(
                typeof(WeaponSelectionHandler), FindObjectOfType<WeaponSelectionHandler>(), "FindWeaponByName", new object[] {chosenWeapon}
                );
                WeapInde = weaponUI.WeaponIndex;
            }
            else
            {
                WeapInde = -1;
            }
            

            


            current_build_stats.forceMul = Main.MakeNumber(forceMul);
            current_build_stats.jumpForce = Main.MakeNumber(jumpForce);
            current_build_stats.fly = fly;
            current_build_stats.reactionTime = Main.MakeNumber(reactionTime);
            current_build_stats.goForGuns = goForGuns;
            current_build_stats.targetingSmoothness = Main.MakeNumber(targetingSmoothness);
            current_build_stats.dontAImWhenAttacking = dontAImWhenAttacking;
            current_build_stats.startWeaponIndex = WeapInde;
            current_build_stats.infAmmo = infAmmo;
            current_build_stats.punchForce = Main.MakeNumber(punchForce);
            current_build_stats.punchCooldown = Main.MakeNumber(punchCooldown);
            current_build_stats.movementMulti = Main.MakeNumber(movementMulti);
            current_build_stats.blockForce = Main.MakeNumber(blockForce);
            current_build_stats.infBlock = infBlock;
            current_build_stats.health = Main.MakeNumber(health);
            current_build_stats.maxHealth = Main.MakeNumber(maxHealth);
            current_build_stats.healthBar = healthBar;
            current_build_stats.colorName = AICharacterColor;

            Main.Instance.CreateAI(current_build_stats);


            


        }
    }
}
