using System;
using System.ComponentModel;
using HSMAdvisor.Interfaces;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor.Calculators
{
	// Token: 0x020001AF RID: 431
	[LicenseProvider(typeof(Class41))]
	public static class ChamferMillEngagementCalculator
	{
		// Token: 0x06001364 RID: 4964 RVA: 0x000A4DF8 File Offset: 0x000A2FF8
		private static double smethod_0(GInterface3 ginterface3_0, double double_0)
		{
			if (double_0 <= 0.0)
			{
				return ginterface3_0.Diameter;
			}
			if (Math.Abs(ginterface3_0.LeadAngle - 90.0) >= 1E-09)
			{
				double a = (90.0 - ginterface3_0.LeadAngle) * 3.141592653589793 / 180.0;
				double num = ginterface3_0.Diameter + 2.0 * double_0 * Math.Tan(a);
				if (num <= 0.0)
				{
					num = 0.0001;
				}
				return num;
			}
			return ginterface3_0.Diameter;
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x00008F22 File Offset: 0x00007122
		private static double smethod_1(double double_0, double double_1, double double_2)
		{
			return Math.Min(Math.Max(double_0, double_1), double_2);
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x000A4E9C File Offset: 0x000A309C
		private static double smethod_2(GInterface3 ginterface3_0, double double_0, double double_1)
		{
			if (!ginterface3_0.Slotting)
			{
				return Math.Max(0.0, double_1);
			}
			double diameter = ginterface3_0.Diameter;
			double num = ChamferMillEngagementCalculator.smethod_0(ginterface3_0, double_0);
			return Math.Max(0.0, (diameter + num) * 0.5 * Math.Max(0.0, double_0));
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x000A4F00 File Offset: 0x000A3100
		public static void ComputeIdealCut(GInterface3 cut, double requestedWOC = 0.0, double requestedDOC = 0.0, double engagement_override = 1.0)
		{
			if (cut == null)
			{
				throw new ArgumentNullException("cut");
			}
			if (cut.Tool_Type == null)
			{
				throw new ArgumentNullException("Tool_Type");
			}
			if (cut.Tool_Type.Type != Enums.ToolTypeNames.chamfermill)
			{
				throw new ArgumentException("ComputeIdealCut is only applicable to chamfermill.");
			}
			double diameter = cut.Diameter;
			double num = Math.Max(0.0, cut.Flute_Len);
			double num2 = Math.Max(0.0, (cut.TopFluteDiameter - diameter) / 2.0);
			double num3 = Math.Max(0.0, ChamferMillEngagementCalculator.smethod_0(cut, num));
			cut.Ideal_Side_DOC = cut.Tool_Type.Side_doc * cut.Flute_Len;
			cut.Ideal_Side_WOC = ChamferMillEngagementCalculator.smethod_1(cut.Tool_Type.Side_woc * num2, 0.0, num2);
			cut.Ideal_Slot_DOC = cut.Tool_Type.Slot_doc * diameter;
			double num4;
			double double_;
			if (cut.Slotting)
			{
				num4 = ChamferMillEngagementCalculator.smethod_1(cut.Ideal_Slot_DOC, 0.0, num);
				double_ = ChamferMillEngagementCalculator.smethod_0(cut, num4);
			}
			else
			{
				num4 = ChamferMillEngagementCalculator.smethod_1(cut.Ideal_Side_DOC, 0.0, num);
				double_ = ChamferMillEngagementCalculator.smethod_1(cut.Ideal_Side_WOC, 0.0, num2);
			}
			engagement_override = Math.Max(1E-06, engagement_override);
			double num5 = ChamferMillEngagementCalculator.smethod_2(cut, num4, double_) * engagement_override;
			if (num5 <= 0.0)
			{
				num5 = 1E-06;
			}
			bool flag = requestedDOC > 0.0;
			bool flag2 = requestedWOC > 0.0;
			double num6 = num4;
			double num7;
			if (!cut.Slotting)
			{
				if (flag)
				{
					num6 = ChamferMillEngagementCalculator.smethod_1(requestedDOC, 0.0, num);
				}
				if (!flag2)
				{
					num7 = ChamferMillEngagementCalculator.smethod_1(num5, 0.0, num2);
				}
				else
				{
					num7 = ChamferMillEngagementCalculator.smethod_1(requestedWOC, 0.0, num2);
				}
			}
			else
			{
				if (flag)
				{
					num6 = ChamferMillEngagementCalculator.smethod_1(requestedDOC, 0.0, num);
				}
				num7 = ChamferMillEngagementCalculator.smethod_0(cut, num6);
				if (num7 > num3)
				{
					num7 = num3;
				}
			}
			double num8 = ChamferMillEngagementCalculator.smethod_2(cut, num6, num7);
			if (num8 <= 0.0)
			{
				num8 = 1E-06;
			}
			cut.tool_load_feed_factor = 1.0;
			if (flag && flag2)
			{
				cut.tool_load_feed_factor = num5 / num8;
			}
			cut.Ideal_DOC = num6;
			cut.Ideal_WOC = num7;
			if (cut.Slotting)
			{
				cut._WOC = num7;
				cut.Effective_Dia = num7;
			}
			if (cut.Def.DOC)
			{
				cut.DOC = cut.Ideal_DOC;
			}
			if (cut.Def.WOC)
			{
				cut._WOC = cut.Ideal_WOC;
			}
			cut.Effective_Dia = ChamferMillEngagementCalculator.smethod_0(cut, cut.DOC);
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x000A51D4 File Offset: 0x000A33D4
		static ChamferMillEngagementCalculator()
		{
			LicenseManager.Validate(typeof(ChamferMillEngagementCalculator));
		}
	}
}
