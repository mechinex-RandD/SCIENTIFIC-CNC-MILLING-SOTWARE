using System;
using System.ComponentModel;

namespace HSMAdvisor.Modules.Calculators
{
	// Token: 0x020001A5 RID: 421
	[LicenseProvider(typeof(Class41))]
	internal static class ChipEvacModel
	{
		// Token: 0x0600133D RID: 4925 RVA: 0x000A1A38 File Offset: 0x0009FC38
		public static double ChipSpaceAreaPerMm(double D, int N)
		{
			if (D <= 0.0)
			{
				return 0.0;
			}
			N = Math.Max(1, N);
			double num = 0.52 + 0.055 * (double)N;
			num = ChipEvacModel.smethod_0(num, 0.55, 0.82);
			double num2 = D * num;
			double num3 = 0.7853981633974483 * (D * D - num2 * num2);
			double num4 = 0.7 - 0.06 * (double)(N - 2);
			num4 = ChipEvacModel.smethod_0(num4, 0.35, 0.75);
			return num3 * num4 * 0.85;
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x00008ED1 File Offset: 0x000070D1
		public static double ChipSpaceVolume(double D, int N, double axialLength)
		{
			return ChipEvacModel.ChipSpaceAreaPerMm(D, N) * Math.Max(0.0, axialLength);
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x000A1AF4 File Offset: 0x0009FCF4
		private static double smethod_0(double double_0, double double_1, double double_2)
		{
			if (double_0 < double_1)
			{
				return double_1;
			}
			if (double_0 <= double_2)
			{
				return double_0;
			}
			return double_2;
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x000A1B10 File Offset: 0x0009FD10
		static ChipEvacModel()
		{
			LicenseManager.Validate(typeof(ChipEvacModel));
		}
	}
}
