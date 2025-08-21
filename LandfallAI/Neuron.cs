using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

namespace Landfall.AI
{
    public class Neuron
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00039BCD File Offset: 0x00037DCD
		// (set) Token: 0x06000B90 RID: 2960 RVA: 0x00039BD5 File Offset: 0x00037DD5
		public double OutputValue
		{
			get
			{
				return this.m_outputValue;
			}
			set
			{
				this.m_outputValue = value;
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00039BDE File Offset: 0x00037DDE
		public Neuron(int numOutputs, int index, Neuron[] prevLayer) : this(numOutputs, index)
		{
			this.m_prevLayer = prevLayer;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00039BF0 File Offset: 0x00037DF0
		public Neuron(int numOutputs, int index)
		{
			this.m_index = index;
			for (int i = 0; i < numOutputs; i++)
			{
				Neuron.Connection connection = new Neuron.Connection();
				connection.m_weight = (double)UnityEngine.Random.Range(-0.5f, 0.5f);
				this.m_outputWeights.Add(i, connection);
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00039C4C File Offset: 0x00037E4C
		public void FeedForward()
		{
			double prevLayerSum = this.GetPrevLayerSum();
			this.m_outputValue = Neuron.TransferFunction(prevLayerSum);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00039C6C File Offset: 0x00037E6C
		public void FeedForward(double bonusInput)
		{
			double num = this.GetPrevLayerSum();
			num += bonusInput;
			this.m_outputValue = Neuron.TransferFunction(num);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00039C90 File Offset: 0x00037E90
		private double GetPrevLayerSum()
		{
			double num = 0.0;
			if (this.m_prevLayer != null)
			{
				for (int i = 0; i < this.m_prevLayer.Length; i++)
				{
					Neuron neuron = this.m_prevLayer[i];
					num += neuron.OutputValue * neuron.m_outputWeights[this.m_index].m_weight;
				}
			}
			return num;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00039CEC File Offset: 0x00037EEC
		public List<double> GetWeights()
		{
			List<double> list = new List<double>();
			List<int> list2 = new List<int>(this.m_outputWeights.Keys);
			list2.Sort();
			for (int i = 0; i < list2.Count; i++)
			{
				list.Add(this.m_outputWeights[list2[i]].m_weight);
			}
			return list;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00039D48 File Offset: 0x00037F48
		public int SetWeights(List<double> weights, int offset)
		{
			List<int> list = new List<int>(this.m_outputWeights.Keys);
			list.Sort();
			for (int i = 0; i < list.Count; i++)
			{
				this.m_outputWeights[list[i]].m_weight = weights[offset + i];
			}
			return list.Count;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00039DA3 File Offset: 0x00037FA3
		private static double TransferFunction(double x)
		{
			return Math.Tanh(x);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00039DAB File Offset: 0x00037FAB
		private static double TransferFunctionDerivative(double x)
		{
			return 1.0 - x * x;
		}

		// Token: 0x04000C07 RID: 3079
		private static double _ETA = 0.15;

		// Token: 0x04000C08 RID: 3080
		private static double _ALPHA = 0.5;

		// Token: 0x04000C09 RID: 3081
		private double m_outputValue;

		// Token: 0x04000C0A RID: 3082
		private double m_gradient;

		// Token: 0x04000C0B RID: 3083
		private int m_index;

		// Token: 0x04000C0C RID: 3084
		private Dictionary<int, Neuron.Connection> m_outputWeights = new Dictionary<int, Neuron.Connection>();

		// Token: 0x04000C0D RID: 3085
		private Neuron[] m_prevLayer;

		// Token: 0x020002D7 RID: 727
		private class Connection
		{
			// Token: 0x04000F30 RID: 3888
			public double m_weight;

			// Token: 0x04000F31 RID: 3889
			public double m_deltaWeight;
		}
	}
}
