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
using System.CodeDom;

namespace StickAI
{
    public class Main : MonoBehaviour
    {
        #region StaticSetup
        internal static Main Instance { get; private set; }

        internal static void Setup()
        {
            GameObject gameObject = new GameObject("Main Object");
            UnityEngine.Object.DontDestroyOnLoad(gameObject);
            //gameObject.hideFlags = (HideFlags)61;
            Main.Instance = gameObject.AddComponent<Main>();
        }
        #endregion


        void Start()
        {
            Debug.Log("Harmony Init");
            var instance = new Harmony("tester");
            instance.PatchAll(typeof(Patch1));
            instance.PatchAll(typeof(TakeDamageSimple));
            //instance.PatchAll(typeof(WeaponSpawning));

            gameManager = FindObjectOfType<GameManager>();

            gameObject.AddComponent<UI_Menu>();
        }

        void Update()
        {
            
        }


        /* OldCreateAiMethod
        public GameObject CreateAI(Character_AI_Stats ai_stats = default(Character_AI_Stats))
        {
            Controller c = CreatePlayer(null, false);
            c.isAI = true;
            
            AI_New ai_new = c.gameObject.AddComponent<AI_New>();
            //ai_new.goForGuns = false;

            //ai_new.targetingSmoothing = 0;

            //ai_new.preferredRange = Mathf.Infinity; //How close to go before fighting

            // need to fix going for player with gun (range = Infinity with gun range = 0 without gun)
            // need ai to auto pickup

            return c.gameObject;
        }

        */

        public GameObject CreateAI(Character_AI_Stats ai_stats)
        {
            GameObject AI = CreatePlayer(null, false).gameObject;

            if(ai_stats == null) { ai_stats = new Character_AI_Stats(); }

            //ai_stats.fly = true;
            //ai_stats.forceMul = 20;
            //ai_stats.blockCooldown = 20;

            if(ai_stats == null)
            {
                Debug.Log("NULL");
            }
            else if(ai_stats != null)
            {
                Debug.Log("NOT NULL");
            }

            StartCoroutine(SetupAIComp(ai_stats, AI.GetComponent<Controller>()));

            return AI;
        }

        public IEnumerator SetupAIComp(Character_AI_Stats ai_stats, Controller AI_Controller)
        {
            yield return new WaitForSeconds(0.5f);

            AI_Controller.isAI = true;

            AI_New ai_new = AI_Controller.GetComponent<AI_New>();
            ai_new.goForGuns = true;
            ai_new.targetingSmoothing = 0;

            // classes

            Movement movementClass = AI_Controller.GetComponent<Movement>();
            AI_New aiClass = AI_Controller.GetComponent<AI_New>();
            Fighting fightingClass = AI_Controller.GetComponent<Fighting>();
            BlockHandler blockClass = AI_Controller.GetComponent<BlockHandler>();
            HealthHandler healthClass = AI_Controller.GetComponent<HealthHandler>();
            SetMovementAbility moveabilityClass = AI_Controller.GetComponent<SetMovementAbility>();

            GameObject AI = AI_Controller.gameObject;

            List<string> changedValues = GetChangedValues(ai_stats);

            Debug.Log("var number changed = " + changedValues.Count);
            Debug.Log("Being : " + MakeList(changedValues));

            // ONLY VARS WITH POINT (FLOAT)

            foreach(string var in changedValues)
            {
                //Debug.Log("Var Changed " + var);

                try
                {
                    Debug.LogWarning("varName = " + var);

                    //address = info.GetValue(ai_stats, null);
                    string varName = var;

                    if (varName == "forceMul") { movementClass.forceMultiplier = ai_stats.forceMul; }
                    if (varName == "jumpForce") { movementClass.jumpForceMultiplier = ai_stats.jumpForce; }
                    if (varName == "fly") { /*fightingClass.SetMovementAbility(0);*/ }

                    if (varName == "reactionTime") { aiClass.reactionTime = ai_stats.reactionTime; } // DOESNT DO ANYTHING, SET DYNAMICLY
                    if (varName == "goForGuns") { aiClass.goForGuns = ai_stats.goForGuns; }
                    if (varName == "targetingSmoothness") { aiClass.targetingSmoothing = ai_stats.targetingSmoothness; }
                    if (varName == "dontAImWhenAttacking") { aiClass.dontAimWhenAttacking = ai_stats.dontAImWhenAttacking; }

                    if (varName == "startWeapon")
                    {
                        Weapon[] Weapons = AI.GetComponentsInChildren<Weapon>(true);
                        Weapon weapon = null;

                        foreach(Weapon weap in Weapons)
                        {
                            float index = MakeNumber(weap.gameObject.name);
                            int i = Mathf.CeilToInt(index);

                            if(ai_stats.startWeaponIndex == i)
                            {
                                weapon = weap;
                                break;
                            }
                        }

                        PrivateRevert.RunPrivateFunction(typeof(Fighting), fightingClass, "SetWeapon", new object[] {weapon});
                    }

                    if (varName == "infAmmo")
                    {
                        // Dont want to override Attack Method Will lag Out Game
                    }
                    if (varName == "punchForce") { fightingClass.punchForce = ai_stats.punchForce; }
                    if (varName == "punchCooldown") { fightingClass.punchTime = ai_stats.punchCooldown; }
                    if (varName == "movementMulti") { fightingClass.movementMultiplier = ai_stats.movementMulti; }

                    if (varName == "blockForce")
                    {
                        // Dont want to override BlockHandler Updaten Methods Will lag Out Game
                    }
                    if (varName == "infBlock")
                    {
                        // Dont want to override BlockAnim Updaten Method Will lag Out Game
                    }

                    if (varName == "health") { healthClass.health = ai_stats.health; }
                    if (varName == "maxHealth") { healthClass.maxHealth = ai_stats.maxHealth; }
                    if (varName == "healthBar") { aiClass.hasHealthBar = ai_stats.healthBar; }
                    if(varName == "colorName")
                    {
                        try
                        {
                            string colorNameGet = ai_stats.colorName;
                            ColorUtility.DoTryParseHtmlColor(colorNameGet, out Color32 color32);
                            
                            
                            
                            UnityEngine.Color unityColor = new UnityEngine.Color
                            {
                                a = color32.a,
                                r = color32.r,
                                g = color32.g,
                                b = color32.b
                            };

                            Material newAIMat = new Material(Shader.Find("Sprites/Default"))
                            {
                                name = "CharacterAI " + AIPlayerID + " BodyMat",
                                color = unityColor
                            };

                            foreach (LineRenderer lineRenderer in AI.GetComponentsInChildren<LineRenderer>(true))
                            {
                                lineRenderer.sharedMaterial = newAIMat;
                            }
                            foreach (SpriteRenderer spriteRenderer in AI.GetComponentsInChildren<SpriteRenderer>(true))
                            {
                                if (spriteRenderer.transform.tag != "DontChangeColor")
                                {
                                    spriteRenderer.color = unityColor;
                                }
                            }
                            AI.GetComponent<CharacterInformation>().myMaterial = newAIMat;
                            
                            
                        }
                        catch
                        {
                            Debug.LogError("Cant Find Specified Color");
                        }
                    }
                    

                    Debug.Log("Changed Varible " + var);

                    


                }
                catch
                {
                    Debug.LogError("NULL REF EXEPTION  VAR : " + var);
                }
            }
            // WORKS AS INTENDED







        }

        public List<string> GetChangedValues(Character_AI_Stats ai_stats)
        {
            List<string> variblesChanged = new List<string>();

            Character_AI_Stats defaultValuesStats = new Character_AI_Stats();

            if (defaultValuesStats.forceMul != ai_stats.forceMul) { variblesChanged.Add("forceMul"); }
            if (defaultValuesStats.jumpForce != ai_stats.jumpForce) { variblesChanged.Add("jumpForce"); }
            if (defaultValuesStats.fly != ai_stats.fly) { variblesChanged.Add("fly"); }
            if (defaultValuesStats.reactionTime != ai_stats.reactionTime) { variblesChanged.Add("reactionTime"); }
            if (defaultValuesStats.goForGuns != ai_stats.goForGuns) { variblesChanged.Add("goForGuns"); }
            if (defaultValuesStats.targetingSmoothness != ai_stats.targetingSmoothness) { variblesChanged.Add("targetingSmoothness"); }
            if (defaultValuesStats.dontAImWhenAttacking != ai_stats.dontAImWhenAttacking) { variblesChanged.Add("dontAImWhenAttacking"); }
            if (defaultValuesStats.startWeaponIndex != ai_stats.startWeaponIndex) { variblesChanged.Add("startWeapon"); }
            if (defaultValuesStats.infAmmo != ai_stats.infAmmo) { variblesChanged.Add("infAmmo"); }
            if (defaultValuesStats.punchForce != ai_stats.punchForce) { variblesChanged.Add("punchForce"); }
            if (defaultValuesStats.punchCooldown != ai_stats.punchCooldown) { variblesChanged.Add("punchCooldown"); }
            if (defaultValuesStats.movementMulti != ai_stats.movementMulti) { variblesChanged.Add("movementMulti"); }
            if (defaultValuesStats.blockForce != ai_stats.blockForce) { variblesChanged.Add("blockForce"); }
            if (defaultValuesStats.infBlock != ai_stats.infBlock) { variblesChanged.Add("infBlock"); }
            if (defaultValuesStats.health != ai_stats.health) { variblesChanged.Add("health"); }
            if (defaultValuesStats.maxHealth != ai_stats.maxHealth) { variblesChanged.Add("maxHealth"); }
            if (defaultValuesStats.healthBar != ai_stats.healthBar) { variblesChanged.Add("healthBar"); }
            if (defaultValuesStats.colorName != ai_stats.colorName) { variblesChanged.Add("colorName"); }

            return variblesChanged;

        }

        // ----------------------------------------------------------------------------------------------------------------------------------------
        // Remade Functions

        public Controller CreatePlayer(InputDevice inputDevice, bool keyBoard = false)
        {
            Debug.Log(string.Concat(new object[]
            {
            "Input dev = ",
            inputDevice,
            " Keyboard = ",
            keyBoard.ToString()
            }));
            if (true)
            {
                //Custom

                ControllerHandler controllerHandler = FindObjectOfType<ControllerHandler>();
                GameManager gameManager = FindObjectOfType<GameManager>();

                //controllerHandler.mPlayers.AddRange(new Controller[1 - controllerHandler.mPlayers.Count]);
                //Debug.Log("Length MPlayers = " + controllerHandler.mPlayers.Count);

                //Custom

                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(controllerHandler.playerPrefab, Vector3.up * 8f, Quaternion.identity);
                Controller component = gameObject.GetComponent<Controller>();
                component.AssignNewDevice(inputDevice, keyBoard);

                /*
                int num = 0;
                using (List<Controller>.Enumerator enumerator = controllerHandler.players.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        if (enumerator.Current.playerID == num)
                        {
                            num++;
                        }
                    }
                }
                component.playerID = num;
                Debug.Log("Num = " + num);
                */

                component.playerID = -1;//AIPlayerID;

                AIPlayerID += 1;
                

                int num = UnityEngine.Random.Range(0, (controllerHandler.colors.Length - 1));

                component.SetCollision(true);
                LineRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<LineRenderer>();
                for (int i = 0; i < componentsInChildren.Length; i++)
                {
                    componentsInChildren[i].sharedMaterial = controllerHandler.colors[num];
                }
                foreach (SpriteRenderer spriteRenderer in gameObject.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (spriteRenderer.transform.tag != "DontChangeColor")
                    {
                        spriteRenderer.color = controllerHandler.colors[num].color;
                    }
                }
                foreach (MeshRenderer meshRenderer in gameObject.GetComponentsInChildren<MeshRenderer>())
                {
                }
                component.GetComponent<CharacterInformation>().myMaterial = controllerHandler.colors[num];
                controllerHandler.players.Add(component);

                //component.isAI = true;

                //component.gameObject.GetComponent<AI>().enabled = true;
                //component.gameObject.GetComponent<AI>().goForGuns = false;


                AI_New ai_new = component.gameObject.AddComponent<AI_New>();

                ai_new.goForGuns = false;



                gameManager.RevivePlayer(component, true);

                component.gameObject.name = ("AI " + AIPlayerID);

                return component;
            }
        }

        public static bool Percentage(float percent)
        {
            // test if 10 percent

            float randNum = UnityEngine.Random.Range(0, 100);

            if(randNum <= percent)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool ContainsAny(string haystack, string[] needles)
        {
            foreach (string needle in needles)
            {
                if (haystack.Contains(needle))
                    return true;
            }

            return false;
        }

        public static float MakeNumber(string numQuestion)
        {
            char[] conditions = {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '.'};
            string builtStringOut = "";


            foreach(char c in numQuestion)
            {
                if(conditions.Contains(c))
                {
                    builtStringOut += c;
                }
            }

            float.TryParse(builtStringOut, out float numFloatOut);

            return numFloatOut;
        }

        public static string MakeList(List<string> list)
        {
            string constructOutput = "{ ";

            foreach(object o in list)
            {
                constructOutput += o + ", ";
            }

            constructOutput.Remove(constructOutput.Length - 2);

            constructOutput += "}";

            return constructOutput;
        }

        
        public static Transform GetClosestWeapon(Vector3 currentPos)
        {
            List<Rigidbody> weapons = Main.mSpawnedWeapons;

            Transform tMin = null;
            float minDist = Mathf.Infinity;
            foreach (Rigidbody r in weapons)
            {
                float dist = Vector3.Distance(r.transform.position, currentPos);
                if (dist < minDist)
                {
                    tMin = r.transform;
                    minDist = dist;
                }
            }
            return tMin;
        }

        public static Rigidbody GetClosestPlayer(Controller ai)
        {
            Rigidbody aiSelect = null;
            float maxDist = 0;

            foreach (Controller controller in ControllerHandler.Instance.players)
            {
                if (!(controller == null))
                {
                    
                    CharacterInformation component = controller.GetComponent<CharacterInformation>();
                    if (!component.isDead && component.gameObject.GetComponent<AI_New>() == false)
                    {
                        Transform transform = controller.GetComponentInChildren<Torso>().transform;
                        float distance = Vector3.Distance(ai.GetComponent<AI_New>().head.position, transform.position);
                        if (distance > maxDist)
                        {
                            maxDist = distance;
                            aiSelect = transform.GetComponent<Rigidbody>();
                        }
                    }
                }
            }

            return aiSelect;
        }




        // -----------------------------------------------------------------------------------


        public WeaponPickUp FindWeaponPostfixInstance(float yVal)
        {
            WeaponPickUp[] weapons = FindObjectsOfType<WeaponPickUp>();

            WeaponPickUp JustSpawnedWeapon = null;

            foreach(WeaponPickUp weapon in weapons)
            {
                if((weapon.transform.position.y - 1) <= yVal)
                {
                    JustSpawnedWeapon = weapon;
                }
            }

            return JustSpawnedWeapon;
        }

        public int AIPlayerID = 1;

        public GameManager gameManager;

        public static List<Rigidbody> mSpawnedWeapons = new List<Rigidbody>();
    }

    public class Character_AI_Stats
    {
        // MOVEMENT CLASS

        public float forceMul = 3000;
        public float jumpForce = 25;
        public bool fly = false;

        // AI_NEW

        public float reactionTime = 0.4f;
        public bool goForGuns = false;
        public float targetingSmoothness = 0;
        public bool dontAImWhenAttacking = false;

        // FIGHTING

        public int startWeaponIndex = -1;
        public bool infAmmo = false;

        public float punchForce = 100000;
        public float punchCooldown = 0.15f;
        public float movementMulti = 1;

        // BLOCK HANDLER
        public float blockForce = 1;
        public bool infBlock = false;

        // HEALTH HANDLER

        public float health = 100;
        public float maxHealth = 100;
        public bool healthBar = false;

        // CHARACTER CREATE METHOD

        public string colorName = "";

        // USE SetMovementAbiltity to make boss


    }


    class EditorHack
    {
        [HarmonyPatch(typeof(Application), "isEditor", MethodType.Getter)]
        public class Application_isEditor_Patch
        {
            // Token: 0x06000005 RID: 5 RVA: 0x00002090 File Offset: 0x00000290
            public static void Postfix(ref bool __result)
            {
                __result = true;
            }
        }
    }


    class WeaponSpawning
    {
        [HarmonyPatch(typeof(GameManager), "SpawnRandomWeapon")]
        [HarmonyPostfix]
        static void SpawnRandomWeaponPostfix(ref GameManager __instance)
        {
            float Y = 11f;
            if (GameManager.Instance)
            {
                Y *= GameManager.Instance.LastAppliedScale;
            }

            Vector3 vecCheck = Vector3.up * Y; // = (0.0, 11.0, 0.0)

            WeaponPickUp weaponPick = Main.Instance.FindWeaponPostfixInstance(Y);

            if(weaponPick != null)
            {
                Main.mSpawnedWeapons.Add(weaponPick.GetComponent<Rigidbody>());

                //Debug.Log("ADDED WEAPON TO MAIN!!");
            }
            else
            {
                //Debug.Log("CANNOT FIND WEAPON NOT ADDING");
            }

        }

        [HarmonyPatch(typeof(GameManager), "AllButOnePlayersDied")]
        [HarmonyPrefix]
        static bool AllButOnePlayersDiedPrefix()
        {
            Main.mSpawnedWeapons.Clear();

            //Runs original
            return true;
        }
    }

    
    
    class TakeDamageSimple
    {
        [HarmonyPatch(typeof(HealthHandler), "TakeDamage", new[] { typeof(float), typeof(Controller), typeof(DamageType), typeof(bool), typeof(Vector3), typeof(Vector3) })]
        [HarmonyPrefix]
        static bool TakeDamagePrefix(ref HealthHandler __instance, float damage, Controller damager, DamageType dmgType = DamageType.Other, bool playParticles = false, Vector3 position = default(Vector3), Vector3 direction = default(Vector3))
        {
            //Debug.Log("---------------");
            /*
            if (damager == null)
            {
                Debug.Log("HealthHandler.TakeDamage() PREFIX");
                Debug.Log("PARAMS { damager = " + "NULL" + ", Instance = " + __instance + " }");
            }
            else
            {
                //Debug.Log("HealthHandler.TakeDamage() PREFIX");
                Debug.Log("PARAMS { damager = " + damager.gameObject.name + ", Instance = " + __instance + " }");
            }
            */



            Controller InstanceController = __instance.GetComponent<Controller>();

            if (InstanceController.isAI == true)
            {
                InstanceController.isAI = false;
            }


            //Runs original
            return true;
        }



        [HarmonyPatch(typeof(HealthHandler), "TakeDamage", new[] { typeof(float), typeof(Controller), typeof(DamageType), typeof(bool), typeof(Vector3), typeof(Vector3) })]
        [HarmonyPostfix]
        static void TakeDamagePostfix(ref HealthHandler __instance, ref bool __result, float damage, Controller damager, DamageType dmgType = DamageType.Other, bool playParticles = false)
        {
            //Debug.Log("---------------");

            //Debug.Log("HealthHandler.TakeDamage() POSTFIX");
            //Debug.Log("PARAMS { result = " + __result + " }");

            Controller InstanceController = __instance.GetComponent<Controller>();

            if (InstanceController.GetComponent<AI_New>() && InstanceController.isAI == false)
            {
                InstanceController.isAI = true;

                AI_New ai = InstanceController.GetComponent<AI_New>();
                if(ai.reactionHitReset != 0f)
                {
                    InstanceController.GetComponent<Fighting>().counter = ai.reactionHitReset;
                }
            }



        }
    }
    
    class Patch1
    {
        [HarmonyPatch(typeof(HealthHandler), "Die")]
        [HarmonyPrefix]
        static bool DiePrefix()
        {
            //Debug.Log("Health Handle DIE");




            // Runs original
            return true;
        }



        [HarmonyPatch(typeof(Controller), "Start")]
        [HarmonyPostfix]
        static void StartPostfix(ref Controller __instance)
        {
            Debug.Log("postfix Controller");

            if (__instance.isAI)
            {
                __instance.GetComponent<AI>().enabled = false;
            }
        }

    }

    /*
        - Get a character to spawn in (TICK)
        
        - Add most of AI (TICK)
        
        - FIX THE BUGS (TICK)

        - Make AI BETTER (TICK)

        - Make more Modulear (TICK) [Character Stats]
        
        - Make GUI [GET DEFAULT VALUES]
        
        

        - Add new features


           
        BUGS : 

        - AI does not die (or take damage) [FIX : harmony the damage function?] (TICK)
        
        
    */
}
