using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

namespace Landfall.AI
{
    // Token: 0x02000221 RID: 545
	[CreateAssetMenu(fileName = "WeightDataAsset", menuName = "Landfall/AI/Weight Data")]
	public class WeightDataAsset : ScriptableObject
	{
		// Token: 0x06000B9B RID: 2971 RVA: 0x00039DD8 File Offset: 0x00037FD8
		public void Save()
		{
		}

		// Token: 0x04000C0E RID: 3086
		public List<WeightDataAsset.WeightData> m_weightDatas;

		// Token: 0x020002D8 RID: 728
		[Serializable]
		public struct WeightData
		{
			// Token: 0x04000F32 RID: 3890
			public double[] m_weights;
		}
	}
}
