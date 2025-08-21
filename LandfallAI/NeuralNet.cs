using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

namespace Landfall.AI
{
    public class NeuralNet
	{
		// Token: 0x06000B89 RID: 2953 RVA: 0x000398E0 File Offset: 0x00037AE0
		public NeuralNet(int[] topology)
		{
			int num = topology.Length;
			this.m_layers = new Neuron[num][];
			for (int i = 0; i < num; i++)
			{
				bool flag = i == num - 1;
				int num2 = topology[i];
				if (flag)
				{
					this.m_layers[i] = new Neuron[num2];
				}
				else
				{
					this.m_layers[i] = new Neuron[num2 + 1];
				}
				int numOutputs = flag ? 0 : topology[i + 1];
				if (i < num - 1)
				{
					this.m_layers[i][num2] = new Neuron(topology[i + 1], num2);
					this.m_layers[i][num2].OutputValue = 1.0;
				}
				for (int j = 0; j < num2; j++)
				{
					if (i == 0)
					{
						this.m_layers[i][j] = new Neuron(numOutputs, j);
					}
					else
					{
						this.m_layers[i][j] = new Neuron(numOutputs, j, this.m_layers[i - 1]);
					}
				}
			}
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x000399DC File Offset: 0x00037BDC
		public void FeedForward(double[] inputValues, double bonusInput)
		{
			for (int i = 0; i < inputValues.Length; i++)
			{
				this.m_layers[0][i].OutputValue = inputValues[i];
			}
			for (int j = 1; j < this.m_layers.Length; j++)
			{
				int num = (j == this.m_layers.Length - 1) ? this.m_layers[j].Length : (this.m_layers[j].Length - 1);
				for (int k = 0; k < num; k++)
				{
					if (j == this.m_layers.Length - 1)
					{
						this.m_layers[j][k].FeedForward(bonusInput * this.m_bonusWeight);
					}
					else
					{
						this.m_layers[j][k].FeedForward();
					}
				}
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00039A84 File Offset: 0x00037C84
		public double[] GetResults()
		{
			double[] array = new double[this.m_layers[this.m_layers.Length - 1].Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.m_layers[this.m_layers.Length - 1][i].OutputValue;
			}
			return array;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00039AD4 File Offset: 0x00037CD4
		public List<double> GetWeights()
		{
			List<double> list = new List<double>();
			for (int i = 0; i < this.m_layers.Length; i++)
			{
				bool flag = i == this.m_layers.Length - 1;
				for (int j = 0; j < this.m_layers[i].Length - (flag ? 0 : 1); j++)
				{
					list.AddRange(this.m_layers[i][j].GetWeights());
				}
			}
			list.Add(this.m_bonusWeight);
			return list;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00039B47 File Offset: 0x00037D47
		public void SetWeights(double[] weights)
		{
			this.SetWeights(new List<double>(weights));
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00039B58 File Offset: 0x00037D58
		public void SetWeights(List<double> weights)
		{
			int num = 0;
			for (int i = 0; i < this.m_layers.Length; i++)
			{
				bool flag = i == this.m_layers.Length - 1;
				int num2 = this.m_layers[i].Length - (flag ? 0 : 1);
				for (int j = 0; j < num2; j++)
				{
					num += this.m_layers[i][j].SetWeights(weights, num);
				}
			}
			this.m_bonusWeight = weights[num];
		}

		// Token: 0x04000C05 RID: 3077
		private Neuron[][] m_layers;

		// Token: 0x04000C06 RID: 3078
		private double m_bonusWeight = (double)UnityEngine.Random.Range(0.2f, 1f);
	}
}
