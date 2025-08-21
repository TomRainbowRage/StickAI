using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

namespace Landfall.AI
{
    public class Population
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x000397B1 File Offset: 0x000379B1
		public int Size
		{
			get
			{
				return this.m_genomes.Count;
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x000397BE File Offset: 0x000379BE
		public Population(int size) : this(size, true)
		{
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x000397C8 File Offset: 0x000379C8
		public Population(int size, bool init)
		{
			for (int i = 0; i < size; i++)
			{
				this.m_genomes.Add(null);
			}
			if (init)
			{
				for (int j = 0; j < size; j++)
				{
					Genome genome = new Genome();
					genome.GenerateIndividual();
					this.m_genomes[j] = genome;
				}
			}
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00039826 File Offset: 0x00037A26
		public Genome GetGenome(int index)
		{
			return this.m_genomes[index];
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00039834 File Offset: 0x00037A34
		public Genome GetRandomGenome()
		{
			return this.m_genomes[UnityEngine.Random.Range(0, this.m_genomes.Count)];
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00039852 File Offset: 0x00037A52
		public void SetGenome(int index, Genome g)
		{
			this.m_genomes[index] = g;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x00039864 File Offset: 0x00037A64
		public Genome GetFittest()
		{
			Genome genome = this.m_genomes[0];
			for (int i = 1; i < this.m_genomes.Count; i++)
			{
				Genome genome2 = this.m_genomes[i];
				if (genome2.Fitness > genome.Fitness)
				{
					genome = genome2;
				}
			}
			return genome;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x000398B2 File Offset: 0x00037AB2
		public void Sort()
		{
			//from g in this.m_genomes orderby g.Fitness select g;
            this.m_genomes = this.m_genomes.OrderBy(g => g.Fitness).ToList();
		}

		// Token: 0x04000C04 RID: 3076
		public List<Genome> m_genomes = new List<Genome>();
	}
}
