using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

namespace Landfall.AI
{
    public class Evolver
	{
		// Token: 0x06000B70 RID: 2928 RVA: 0x000394AC File Offset: 0x000376AC
		public Population Evolve(Population population)
		{
			Population population2 = new Population(population.Size, false);
			int num = 0;
			if (this.m_elitism)
			{
				num = population2.Size / 2;
				population.Sort();
				for (int i = 0; i < num; i++)
				{
					Genome genome = population.GetGenome(i);
					population2.SetGenome(i, genome);
					genome.Fitness = 0f;
				}
				for (int j = 0; j < population2.Size / 2; j++)
				{
					population2.SetGenome(j + num, new Genome(population.GetGenome(j)));
				}
			}
			else
			{
				for (int k = num; k < population2.Size; k++)
				{
					Genome parentA = this.Selection(population);
					Genome parentB = this.Selection(population);
					Genome g = this.Crossover(parentA, parentB);
					population2.SetGenome(k, g);
				}
			}
			for (int l = num; l < population2.Size; l++)
			{
				population2.GetGenome(l).Mutate(this.m_mutationRate);
			}
			return population2;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0003959C File Offset: 0x0003779C
		public Genome Crossover(Genome parentA, Genome parentB)
		{
			Genome genome = new Genome();
			int num = UnityEngine.Random.Range(0, parentA.Size - 1);
			int num2 = UnityEngine.Random.Range(0, parentA.Size - 1);
			for (int i = 0; i < genome.Size; i++)
			{
				if (num < num2 && i > num && i < num2)
				{
					genome.SetGene(i, parentA.GetGene(i));
				}
				else if (num > num2 && (i >= num || i <= num2))
				{
					genome.SetGene(i, parentA.GetGene(i));
				}
				else
				{
					genome.SetGene(i, parentB.GetGene(i));
				}
			}
			return genome;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00039628 File Offset: 0x00037828
		public Genome Selection(Population population)
		{
			List<Genome> list = new List<Genome>(this.m_selectionSize);
			for (int i = 0; i < this.m_selectionSize; i++)
			{
				list.Add(population.GetGenome(i));
			}
			Genome genome = list[0];
			for (int j = 0; j < this.m_selectionSize; j++)
			{
				Genome genome2 = population.GetGenome(j);
				if (genome2.Fitness > genome.Fitness)
				{
					genome = genome2;
				}
			}
			return genome;
		}

		// Token: 0x04000BFF RID: 3071
		private float m_mutationRate = 0.1f;

		// Token: 0x04000C00 RID: 3072
		private int m_selectionSize = 5;

		// Token: 0x04000C01 RID: 3073
		private bool m_elitism = true;
	}
}
