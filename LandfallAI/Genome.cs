using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

namespace Landfall.AI
{
    public class Genome
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x000396B5 File Offset: 0x000378B5
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x000396BD File Offset: 0x000378BD
		public double[] Genes
		{
			get
			{
				return this.m_genes;
			}
			set
			{
				this.m_genes = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000396C6 File Offset: 0x000378C6
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x000396CE File Offset: 0x000378CE
		public float Fitness
		{
			get
			{
				return this.m_fitness;
			}
			set
			{
				this.m_fitness = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x000396D7 File Offset: 0x000378D7
		public int Size
		{
			get
			{
				return this.m_genes.Length;
			}
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x000396E1 File Offset: 0x000378E1
		public Genome()
		{
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x000396E9 File Offset: 0x000378E9
		public Genome(double[] genes)
		{
			this.SetGenes(genes);
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x000396F8 File Offset: 0x000378F8
		public Genome(Genome other)
		{
			this.m_genes = other.m_genes;
			this.m_fitness = 0f;
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00039718 File Offset: 0x00037918
		public void GenerateIndividual()
		{
			NeuralNet neuralNet = new NeuralNet(PlayerAIDavid.topology);
			this.m_genes = neuralNet.GetWeights().ToArray();
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00039744 File Offset: 0x00037944
		public void Mutate(float mutationRate)
		{
			for (int i = 0; i < this.m_genes.Length; i++)
			{
				if (UnityEngine.Random.value < mutationRate)
				{
					System.Random r = new System.Random();
					this.m_genes[i] += r.NextGaussianDouble();
				}
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00039788 File Offset: 0x00037988
		public double GetGene(int index)
		{
			return this.m_genes[index];
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00039792 File Offset: 0x00037992
		public void SetGene(int index, double value)
		{
			this.m_genes[index] = value;
			this.m_fitness = 0f;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x000397A8 File Offset: 0x000379A8
		public void SetGenes(double[] genes)
		{
			this.m_genes = genes;
		}

		// Token: 0x04000C02 RID: 3074
		private double[] m_genes;

		// Token: 0x04000C03 RID: 3075
		private float m_fitness;
	}
}