using System.Collections;
using System.Collections.Generic;
using StickAI;
using UnityEngine;

namespace Landfall.AI
{
    public class PlayerAIDavid : MonoBehaviour
    {
        // Token: 0x06000144 RID: 324 RVA: 0x00008B40 File Offset: 0x00006D40
        /*
        private void Awake()
        {
            this.m_api = base.GetComponentInParent<PlayerAPI>();
            this.m_cachedInput = new double[2];
            this.m_neuralNet = new NeuralNet(PlayerAIDavid.topology);
            if (this.m_weightData != null && this.m_useWeights)
            {
                this.m_neuralNet.SetWeights(this.m_weightData.m_weightDatas[this.m_weightData.m_weightDatas.Count - 1].m_weights);
            }
            this.m_startTime = Time.time + 0.8f;
        }
        */

        /// ### ADDED START
        private Population m_population;
        private int m_currentGenomeIndex;
        private float m_evaluationTime = 10.0f; // Time to evaluate each genome
        public float m_elapsedTime;

        private void Awake()
        {
            // Existing initialization
            //this.m_api = base.GetComponentInParent<PlayerAPI>();
            ai_api = base.GetComponent<AI_New>();

            this.m_cachedInput = new double[2];
            this.m_neuralNet = new NeuralNet(PlayerAIDavid.topology);

            if (this.m_weightData != null && this.m_useWeights)
            {
                this.m_neuralNet.SetWeights(this.m_weightData.m_weightDatas[this.m_weightData.m_weightDatas.Count - 1].m_weights);
            }

            this.m_startTime = Time.time + 0.8f;

            // Initialize population
            int populationSize = 50; // Example population size
            this.m_population = new Population(populationSize);
            this.m_currentGenomeIndex = 0;
            this.m_elapsedTime = 0.0f;
        }

        public float CalculateFitness()
        {
            // Example fitness calculation based on distance to target
            Vector3 targetPosition = Main.GetClosestPlayer(ai_api.controller).transform.position;
            Vector3 currentPosition = this.ai_api.head.position;
            float distanceToTarget = Vector3.Distance(currentPosition, targetPosition);

            // Example: The closer to the target, the higher the fitness
            float fitness = 1.0f / (distanceToTarget + 1.0f);

            // Additional factors can be added here (e.g., successful attacks)
            // fitness += some other factors;

            return fitness;
        }

        private void Update()
        {
            if (Time.time < this.m_startTime)
            {
                return;
            }

            if (this.m_aiTimer >= 0.1f)
            {
                this.m_aiTimer -= 0.1f;
                Vector3 vector = Main.GetClosestPlayer(ai_api.controller).transform.position - this.ai_api.head.position;
                this.m_cachedInput[0] = (double)vector.x;
                this.m_cachedInput[1] = (double)vector.y;
                this.m_neuralNet.FeedForward(this.m_cachedInput, 1.0);
                double[] results = this.m_neuralNet.GetResults();
                //this.m_api.SetAimDirection(new Vector2((float)results[3], (float)results[4]));

                ai_api.aimer.rotation = Quaternion.Euler(new Vector3(Mathf.Atan2((float)results[4], (float)results[3]) * Mathf.Rad2Deg, ai_api.aimer.rotation.eulerAngles.y, ai_api.aimer.rotation.eulerAngles.z));

                if (results[0] > 0.5)
                {
                    ai_api.controller.Jump();
                }
                if (results[1] > 0.5)
                {
                    //ai_api.controller.Attack();
                }

                Vector2 zero = Vector2.zero;
                if (results[2] > 0.5)
                {
                    zero.x = 1f;
                }
                else if (results[2] < -0.5)
                {
                    zero.x = -1f;
                }

                this.m_movement = zero;
            }

            //this.m_api.Move(this.m_movement);
            ai_api.controller.Move(Mathf.Atan2(m_movement.y, m_movement.x) * Mathf.Rad2Deg);
            this.m_aiTimer += Time.deltaTime;
            this.m_elapsedTime += Time.deltaTime;

            // Evaluate fitness and evolve
            if (this.m_elapsedTime >= this.m_evaluationTime)
            {
                float fitness = this.CalculateFitness();
                this.m_population.GetGenome(this.m_currentGenomeIndex).Fitness = fitness;

                this.m_currentGenomeIndex++;
                if (this.m_currentGenomeIndex >= this.m_population.Size)
                {
                    Evolver evolver = new Evolver();
                    this.m_population = evolver.Evolve(this.m_population);
                    this.m_currentGenomeIndex = 0;
                }

                this.m_neuralNet.SetWeights(this.m_population.GetGenome(this.m_currentGenomeIndex).Genes);
                this.m_elapsedTime = 0.0f;
            }
        }

        /// ### ADDED END


        // Token: 0x06000145 RID: 325 RVA: 0x00008BCE File Offset: 0x00006DCE
        public void SetWeights(double[] weights)
        {
            this.m_neuralNet.SetWeights(new List<double>(weights));
        }

        // Token: 0x06000146 RID: 326 RVA: 0x00008BE1 File Offset: 0x00006DE1
        public void SetWeights(List<double> weights)
        {
            this.m_neuralNet.SetWeights(weights);
        }

        // Token: 0x06000147 RID: 327 RVA: 0x00008BF0 File Offset: 0x00006DF0
        /*
        private void Update()
        {
            if (Time.time < this.m_startTime)
            {
                return;
            }
            if (this.m_aiTimer >= 0.1f)
            {
                this.m_aiTimer -= 0.1f;
                Vector3 vector = this.m_api.OtherPlayerPosition() - this.m_api.PlayerPosition();
                this.m_cachedInput[0] = (double)vector.x;
                this.m_cachedInput[1] = (double)vector.y;
                this.m_neuralNet.FeedForward(this.m_cachedInput, 1.0);
                double[] results = this.m_neuralNet.GetResults();
                this.m_api.SetAimDirection(new Vector2((float)results[3], (float)results[4]));
                if (results[0] > 0.5)
                {
                    this.m_api.Jump();
                }
                if (results[1] > 0.5)
                {
                    this.m_api.Attack();
                }
                Vector2 zero = Vector2.zero;
                if (results[2] > 0.5)
                {
                    zero.x = 1f;
                }
                else if (results[2] < -0.5)
                {
                    zero.x = -1f;
                }
                this.m_movement = zero;
            }
            this.m_api.Move(this.m_movement);
            this.m_aiTimer += Time.deltaTime;
        }
        */

        // Token: 0x040001B0 RID: 432
        public static int[] topology = new int[]
        {
            2,
            10,
            16,
            5
        };

        // Token: 0x040001B1 RID: 433
        [SerializeField]
        private bool m_useWeights;

        // Token: 0x040001B2 RID: 434
        [SerializeField]
        private WeightDataAsset m_weightData;

        // Token: 0x040001B3 RID: 435
        //private PlayerAPI m_api;
        private AI_New ai_api;

        // Token: 0x040001B4 RID: 436
        private NeuralNet m_neuralNet;

        // Token: 0x040001B5 RID: 437
        private double[] m_cachedInput;

        // Token: 0x040001B6 RID: 438
        private float m_startTime;

        // Token: 0x040001B7 RID: 439
        private Vector2 m_movement = Vector2.zero;

        // Token: 0x040001B8 RID: 440
        private float m_aiTimer;
    }
}