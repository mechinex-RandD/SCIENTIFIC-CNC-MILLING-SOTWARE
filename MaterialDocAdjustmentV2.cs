using System;
using System.ComponentModel;

namespace HSMAdvisor.Modules.Calculators
{
	// Token: 0x020001A8 RID: 424
	[LicenseProvider(typeof(Class41))]
	internal static class MaterialDocAdjustmentV2
	{
		// Token: 0x0600134D RID: 4941 RVA: 0x000A269C File Offset: 0x000A089C
		public static double Calculate_Material_Flute_N_DOC_Adjustment_Factor(double toolDiameter, int fluteCount, double materialGroup, double materialHb)
		{
			fluteCount = Math.Max(1, fluteCount);
			toolDiameter = Math.Max(0.0001, toolDiameter);
			double gumminessFactor = GumminessModel.GetGumminessFactor(materialGroup, materialHb);
			double num = ChipEvacModel.ChipSpaceAreaPerMm(toolDiameter, fluteCount);
			double num2 = ChipEvacModel.ChipSpaceAreaPerMm(toolDiameter, 3);
			if (num2 > 1E-09)
			{
				double double_ = num / num2;
				double y = MaterialDocAdjustmentV2.smethod_0(0.45, 1.75, gumminessFactor);
				return MaterialDocAdjustmentV2.smethod_1(Math.Pow(MaterialDocAdjustmentV2.smethod_1(double_, 0.2, 5.0), y), 0.25, 2.5);
			}
			return 1.0;
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x000A274C File Offset: 0x000A094C
		public static double Calculate_Material_KP_DOC_Adjustment_Factor(double materialKp)
		{
			return MaterialDocAdjustmentV2.smethod_1(Module1.X_Y_Delta(0.25, 2.5, 1.3, 0.225, materialKp), 0.25, 2.5);
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x000A279C File Offset: 0x000A099C
		private static double smethod_0(double double_0, double double_1, double double_2)
		{
			if (double_2 < 0.0)
			{
				double_2 = 0.0;
			}
			if (double_2 > 1.0)
			{
				double_2 = 1.0;
			}
			return double_0 + (double_1 - double_0) * double_2;
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x000A2660 File Offset: 0x000A0860
		private static double smethod_1(double double_0, double double_1, double double_2)
		{
			if (double_0 < double_1)
			{
				return double_1;
			}
			if (double_0 > double_2)
			{
				return double_2;
			}
			return double_0;
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x000A27E0 File Offset: 0x000A09E0
		static MaterialDocAdjustmentV2()
		{
			LicenseManager.Validate(typeof(MaterialDocAdjustmentV2));
		}
	}
}
