using BepInEx;
//using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using InControl;
using System.Drawing;
using System.Linq;
//using System;
using System.IO;
using System;
using Landfall.AI;

namespace StickAI
{
    public class AI_New : MonoBehaviour
    {
        // Token: 0x06000002 RID: 2 RVA: 0x0000FE3C File Offset: 0x0000E03C
        private void Start()
        {
            this.controllerHandler = ControllerHandler.Instance;
            this.controller = base.GetComponent<Controller>();
            this.info = base.GetComponent<CharacterInformation>();
            this.movement = base.GetComponent<Movement>();
            this.fighting = base.GetComponent<Fighting>();
            this.healthHandler = base.GetComponent<HealthHandler>();
            this.head = base.GetComponentInChildren<Head>().transform;
            //this.SetStats();
            this.aimer = base.GetComponentInChildren<AimTarget>().transform.parent;
            this.torso = base.transform.GetChild(0).GetChild(8).GetComponent<Rigidbody>();

            this.gameObject.AddComponent<PlayerAIDavid>();

            //HealthStart();
        }

        // Token: 0x06000003 RID: 3 RVA: 0x00002178 File Offset: 0x00000378
        private void SetStats()
        {
            this.movement.forceMultiplier *= UnityEngine.Random.Range(0.5f, 1f);
        }

        /*
        // Token: 0x06000004 RID: 4 RVA: 0x0000FEB4 File Offset: 0x0000E0B4
        private void Update()
        {
            this.startAttackDelay -= Time.deltaTime;
            Vector3 vector = Vector3.zero;
            if (this.behaviourTarget)
            {
                vector = this.behaviourTarget.position;
            }
            else if (this.target)
            {
                vector = this.target.position;
            }
            if (this.counter > 1f)
            {
                this.counter = UnityEngine.Random.Range(-0.5f, 0.5f);
                this.target = null;
            }
            if (vector != Vector3.zero && (!this.targetInformation || !this.targetInformation.isDead))
            {
                this.info.paceState = 0;
                if (!this.dontAimWhenAttacking || !this.fighting.isSwinging)
                {
                    if (this.targetingSmoothing == 0f)
                    {
                        this.aimer.rotation = Quaternion.LookRotation(vector - this.head.position);
                    }
                    else
                    {
                        this.aimer.rotation = Quaternion.Lerp(this.aimer.rotation, Quaternion.LookRotation(vector - this.head.position), Time.deltaTime * (5f / this.targetingSmoothing));
                    }
                }
                this.counter += Time.deltaTime;
                if ((Vector3.Distance(this.head.position, vector) > this.preferredRange) || true)
                {
                    if (vector.z < this.head.position.z)
                    {
                        if (this.velocitySmoothnes == 0f)
                        {
                            this.velocity = -1f;
                        }
                        else
                        {
                            this.velocity = Mathf.Lerp(this.velocity, -1f, Time.deltaTime * (5f / this.velocitySmoothnes));
                        }
                    }
                    if (vector.z > this.head.position.z)
                    {
                        if (this.velocitySmoothnes == 0f)
                        {
                            this.velocity = 1f;
                        }
                        else
                        {
                            this.velocity = Mathf.Lerp(this.velocity, 1f, Time.deltaTime * (5f / this.velocitySmoothnes));
                        }
                    }
                    this.controller.Move(this.velocity);

                    // X
                    // Z
                    

                    //Debug.Log("MOVE AI");

                    // ### +

                    bool jumpBool = false;

                    this.reactionCounterPUNCH += Time.deltaTime;
                    if (this.reactionCounterPUNCH > this.reactionTime)
                    {
                        this.reactionCounterPUNCH = 0f;

                        // MOVE TECH DO 

                        if(this.fighting.weapon != null)
                        {
                            if(this.fighting.weapon.name.ToLower() == "2 sword" || this.fighting.weapon.name.ToLower() == "63 spear")
                            {
                                StartCoroutine(Block(this.controller, 0.07f));
                                this.controller.Attack();

                                jumpBool = !jumpBool;

                                if (jumpBool)
                                {
                                    this.controller.Jump(false, false);
                                }
                            }
                            else
                            {
                                jumpBool = !jumpBool;

                                if (jumpBool)
                                {
                                    this.controller.Jump(false, false);
                                }
                            }
                        }
                        else
                        {
                            StartCoroutine(Block(this.controller, 0.07f));
                            this.controller.Attack();

                            jumpBool = !jumpBool;

                            if (jumpBool)
                            {
                                this.controller.Jump(false, false);
                            }
                        }

                        //Debug.Log("BLOCK ATTACK");

                        // NEED TO TEST

                        // ### +
                    }


                }
                if (vector.y > this.head.position.y + this.jumpOffset)
                {
                    this.controller.Jump(false, false);
                }
                this.attacking = false;
                if (!this.behaviourTarget && this.canAttack && this.startAttackDelay < 0f)
                {
                    this.attacking = true;
                    float num = this.range;
                    this.reactionTime = 0.4f;
                    if (this.fighting.weapon)
                    {
                        if (this.fighting.weapon.isGun)
                        {
                            num = 25f;
                            //this.reactionTime = 0.25f; // -
                            this.reactionTime = 0; // How fast it shoots // +
                            this.preferredRange = num; // +

                            // ### +

                            if(Main.ContainsAny(this.fighting.weapon.name.ToLower(), new string[] {"pistol", "revolver", "god pistol", "bouncer", "shotgun", "sawed off", "grenadelauncher", 
                                "snake", "spike", "black hole"}))
                            {
                                this.reactionTime = 0.2f;
                            }
                            else if(Main.ContainsAny(this.fighting.weapon.name.ToLower(), new string[] {"deagle", "sniper", "rpg", "snake", "flying snake", "beam", "time bubble"}))
                            {
                                this.reactionTime = 1f;
                            }
                            else if(Main.ContainsAny(this.fighting.weapon.name.ToLower(), new string[] {"uzi", "ak 47", "m16", "m1", "thruster", "spray", "laser", "ice gun", "glue gun",
                                "minigun", "flame thrower"}))
                            {
                                this.reactionTime = 0f;
                            }
                            else
                            {
                                this.reactionTime = 0.25f;
                            }

                            // ### +



                        }
                        else
                        {
                            num = 2f;
                            //this.reactionTime = 0.25f; // -
                            this.reactionTime = 0.1f; // +
                            this.preferredRange = num; // +

                            



                        }
                    }
                    else // + ###
                    {
                        num = 1;
                        this.reactionTime = 0.1f;
                        this.preferredRange = num;

                        



                    }    // + ###

                    

                    if (Vector3.Distance(this.head.position, vector) < num && vector.y - this.head.position.y < this.heightRange)
                    {
                        this.reactionCounter += Time.deltaTime;
                        if (this.reactionCounter > this.reactionTime)
                        {
                            this.reactionCounter = 0f;

                            if(fighting.weapon != null)
                            {
                                if (isHittingPlayer || (this.fighting.weapon.name.ToLower() == "2 sword" || this.fighting.weapon.name.ToLower() == "63 spear"))
                                {
                                    this.controller.EndBlock();
                                    this.controller.Attack();
                                }
                            }
                            else
                            {
                                this.controller.EndBlock();
                                this.controller.Attack();
                            }
                            
                        }
                    }
                    else if (this.reactionCounter > 0f)
                    {
                        this.reactionCounter -= Time.deltaTime;
                    }

                    
                }
            }
            else if (!this.behaviourTarget)
            {

                // ### +

                if(this.fighting.weapon != null)
                {
                    //RaycastHit2D hit = Physics2D.Raycast(fighting.weapon.transform.position, this.aimer.forward);
                    Ray ray = new Ray(fighting.weapon.transform.position, this.aimer.forward);
                    RaycastHit hit;
                    //int rayMask = 1 << 0 + 8;
                    //rayMask = ~rayMask;

                    int rayMask = (1 << 8);
                    rayMask |= (1 << 9);
                    rayMask |= (1 << 10);
                    rayMask |= (1 << 11);

                    //LayerMask rayMask = LayerMask.GetMask("player1");

                    Physics.Raycast(ray, out hit, Mathf.Infinity, rayMask);

                    //Debug.DrawRay(fighting.weapon.transform.position, this.aimer.forward, UnityEngine.Color.green);

                    Physics.SphereCast(ray, 1, out hit, Mathf.Infinity, rayMask);

                    

                    if (hit.transform)
                    {
                        //Debug.LogWarning("HIT !! " + hit.transform.gameObject.name);
                        isHittingPlayer = true;
                    }
                    else if(!hit.transform)
                    {
                        isHittingPlayer = false;

                        runToPlayer = true;
                    }

                    


                    // NO WORK, TRY DEBUGGING IN IF

                    // ADD MASK MABEY TO REDUCE LAG ?
                }
                else
                {
                    if(isHittingPlayer == true)
                    {
                        isHittingPlayer = false;
                    }

                    runToPlayer = false;
                }
                

                // ### +

                float num2 = 100f;
                WeaponPickUp weaponPickUp = null;
                
                if (this.goForGuns && this.fighting.weapon == null) // && this.fighting.weapon == null) // |
                {
                    //weaponPickUp = UnityEngine.Object.FindObjectOfType<WeaponPickUp>(); // -
                    
                    // ### +

                    if(weaponPickUp == null)
                    {
                        if(FindObjectOfType<WeaponPickUp>())
                        {
                            weaponPickUp = FindObjectsOfType<WeaponPickUp>()[UnityEngine.Random.Range(0, FindObjectsOfType<WeaponPickUp>().Length - 1)];
                        }
                        
                    }

                    // ### +
                }
                if (weaponPickUp && weaponPickUp.transform.position.y < 10f)
                {
                    // ### +

                    if (Mathf.Round(weaponPickUp.GetComponent<Rigidbody>().velocity.y) != 0f)// || Vector3.Distance(this.transform.position, weaponPickUp.transform.position) > 2.5f) // IF NOT ON GROUND AND IS FURTHER AWAY THAN 2.5
                    {
                        weaponPickUp = null;

                        foreach (Controller controller in this.controllerHandler.players)
                        {
                            if (!(controller == null))
                            {
                                
                                CharacterInformation component = controller.GetComponent<CharacterInformation>();
                                if (!component.isDead && component.gameObject.GetComponent<AI_New>() == false)
                                {
                                    Transform transform = controller.GetComponentInChildren<Torso>().transform;
                                    float num3 = Vector3.Distance(this.head.position, transform.position);
                                    if (num3 < num2)
                                    {
                                        num2 = num3;
                                        this.target = transform.GetComponent<Rigidbody>();
                                        this.targetInformation = component;
                                    }
                                }
                            }
                        }
                    }

                    // ### +

                    else // +
                    {    // +
                        this.target = weaponPickUp.GetComponent<Rigidbody>();
                    }    // +
                    
                }
                else
                {
                    foreach (Controller controller in this.controllerHandler.players)
                    {
                        if (!(controller == null))
                        {
                            
                            CharacterInformation component = controller.GetComponent<CharacterInformation>();
                            if (!component.isDead && component.gameObject.GetComponent<AI_New>() == false)
                            {
                                Transform transform = controller.GetComponentInChildren<Torso>().transform;
                                float num3 = Vector3.Distance(this.head.position, transform.position);
                                if (num3 < num2)
                                {
                                    num2 = num3;
                                    this.target = transform.GetComponent<Rigidbody>();
                                    this.targetInformation = component;
                                }
                            }
                        }
                    }
                }
            }
        }

        // + ###
        */

        public IEnumerator Block(Controller controller, float time)
        {
            controller.StartBlock();

            yield return new WaitForSeconds(time);

            controller.EndBlock();
        }

        // + ###


        #region HealthBar


        public void OnGUI()
        {
            if(hasHealthBar)
            {
                //.GetComponent<HealthHandler>()

                float num = (float)Screen.currentResolution.width / 1920f;
                float num2 = 68f * num;

                Vector3 vector = ai_head.transform.position;
                vector = new Vector3(vector.x, -vector.y, vector.z);
                vector = Camera.main.WorldToScreenPoint(vector);



                float num3 = healthHandler.health / healthHandler.maxHealth * 100f;
                
                
                //GUI.Label(new Rect(vector.x - 50f * num, vector.y - 64f * num, 100f * num, 26f * num), num3.ToString("F2"), this.healthStyle);
                //GUI.Box(new Rect(vector.x - 50f * num, vector.y - 64f * num, 100 * num, 26f * num), "", this.newBtnBack);
                //GUI.Box(new Rect(vector.x - 50f * num, vector.y - 64f * num, num3 * num, 26f * num), "", this.newBtn);
                //GUI.BeginGroup(new Rect(vector.x - 50f * num, vector.y - 64f * num, num3 * num, 26f * num));
                //GUI.Label(new Rect(0f, 0f, 100f * num, 26f * num), num3.ToString("F2"), this.healthStyle2);
                // GUI.EndClip();
                GUI.Box(new Rect(vector.x - 50f * num, vector.y - 64f * num, 100 * num, 26f * num), "", this.newBtnBack);
                GUI.Box(new Rect(vector.x - 50f * num, vector.y - 64f * num, num3 * num, 26f * num), "", this.newBtn);
                GUI.Label(new Rect(vector.x - 50f * num, vector.y - 64f * num, 100f * num, 26f * num), num3.ToString("F2"), this.healthStyle2);

                
            }
        }

        public void HealthStart()
        {
            GameObject MainObj = this.gameObject;
            GameObject Rbs = MainObj.transform.GetChild(0).gameObject;
            ai_head = Rbs.transform.GetChild(0).gameObject;

            float num = (float)Screen.currentResolution.width / 1920f;

            this.healthStyle = new GUIStyle();
            this.healthStyle.fontSize = 20 * (int)Math.Round((double)num);
            this.healthStyle.alignment = (TextAnchor)4;
            this.healthStyle.normal.textColor = UnityEngine.Color.white;
            this.healthStyle2 = new GUIStyle();
            this.healthStyle2.fontSize = 20 * (int)Math.Round((double)num);
            this.healthStyle2.alignment = (TextAnchor)4;
            this.healthStyle2.normal.textColor = UnityEngine.Color.black;

            this.newBtn = new GUIStyle();
            this.newBtn.alignment = (TextAnchor)4;
            this.newBtn.normal.background = this.h_MakeTex(1, 1, UnityEngine.Color.green);
            this.newBtn.fontSize = 21 * (int)Math.Round((double)num);
            this.newBtn.normal.textColor = UnityEngine.Color.black;
            this.newBtn.clipping = (TextClipping)1;

            this.newBtnBack = new GUIStyle();
            this.newBtnBack.alignment = (TextAnchor)4;
            this.newBtnBack.normal.background = this.h_MakeTex(1, 1, UnityEngine.Color.red);
            this.newBtnBack.fontSize = 21 * (int)Math.Round((double)num);
            this.newBtnBack.normal.textColor = UnityEngine.Color.black;
            this.newBtnBack.clipping = (TextClipping)1;
        }

        public Texture2D h_MakeTex(int width, int height, UnityEngine.Color col)
        {
            UnityEngine.Color[] array = new UnityEngine.Color[width * height];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = col;
            }
            Texture2D texture2D = new Texture2D(width, height);
            texture2D.SetPixels(array);
            texture2D.Apply();
            return texture2D;
        }

        GameObject ai_head = null;

        GUIStyle healthStyle = null;
        GUIStyle healthStyle2 = null;
        GUIStyle newBtn = null;
        GUIStyle newBtnBack = null;


        #endregion


        // PERFECTED GUN (SHOOT ONLY WHEN SEEING)
        // NEXT : TRY TO MAKE IT THROW A GUN WHEN GOT IF HITTING PLAYER

        // Script Editing : 

        // + (line added)
        // | (line modified) (comment before is code added / removed)
        // - (line removed)
        // ### (comment blocks)


        // TODO AI

        // If near out of ammo / mag AND Near other weapon   50% to throw weapon at character.
        // Make character navigate better with punching air and blocking (TICK)
        // If bullets near try to block (DONT WANT TO)
        // Jump around player when meleeing
        // 25% chance when picking up weapon to spew some bullets out then drop and find new weapon
        // 10 % Make run away from player / near to gun if no gun
        // Go for player until weapon arrives (TICK)
        // Burst fire guns / Control shots (TICK)
        // Point down when using recoil shots
        // Improve Navigation
        // DONT GO FOR GUN IF VELOCITY Y IS NEG AND IS BELOW HEAD LEVEL (TICK)
        // Force Jump if stuck on wall (TICK)

        // Raycast at player (if not hitting move closer)

        // OPT : Make proper navagition path so doesnt get stuck


        // Token: 0x04000001 RID: 1
        public Controller controller;

        // Token: 0x04000002 RID: 2
        public Rigidbody target;

        public Rigidbody torso; // +

        // Token: 0x04000003 RID: 3
        public Transform behaviourTarget;

        // Token: 0x04000004 RID: 4
        public CharacterInformation targetInformation;

        // Token: 0x04000005 RID: 5
        public CharacterInformation info;

        // Token: 0x04000006 RID: 6
        public Transform head;

        // Token: 0x04000007 RID: 7
        public Movement movement;

        public HealthHandler healthHandler; // +

        // Token: 0x04000008 RID: 8
        private float reactionCounter;

        private float reactionCounterPUNCH; // +

        // Token: 0x04000009 RID: 9
        public float reactionTime = 0.4f;

        // Token: 0x0400000A RID: 10
        public float reactionHitReset = -0.5f;

        // Token: 0x0400000B RID: 11
        public float range = 1f;

        // Token: 0x0400000C RID: 12
        public bool canAttack = true;

        // Token: 0x0400000D RID: 13
        public float heightRange = float.PositiveInfinity;

        // Token: 0x0400000E RID: 14
        public float preferredRange;

        // Token: 0x0400000F RID: 15
        public Transform aimer;

        // Token: 0x04000010 RID: 16
        public Fighting fighting;

        // Token: 0x04000011 RID: 17
        public float jumpOffset = 1f;

        // Token: 0x04000012 RID: 18
        private float counter;

        // Token: 0x04000013 RID: 19
        public float targetingSmoothing;

        // Token: 0x04000014 RID: 20
        public float velocitySmoothnes = 2f;

        // Token: 0x04000015 RID: 21
        private float velocity;

        // Token: 0x04000016 RID: 22
        public ControllerHandler controllerHandler;

        // Token: 0x04000017 RID: 23
        public bool goForGuns = true;

        // Token: 0x04000018 RID: 24
        public bool attacking;

        // Token: 0x04000019 RID: 25
        public bool dontAimWhenAttacking;

        // Token: 0x0400001A RID: 26
        public float startAttackDelay;

        public bool isHittingPlayer;
        public bool runToPlayer;

        public bool hasHealthBar = false; // +
    }
}
