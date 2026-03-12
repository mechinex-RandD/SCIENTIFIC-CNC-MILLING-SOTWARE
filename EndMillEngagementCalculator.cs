using System;
using System.Collections.Generic;
using System.ComponentModel;
using HSMAdvisor.Interfaces;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor.Calculators
{
	// Token: 0x020001B0 RID: 432
	[LicenseProvider(typeof(Class41))]
	public static class EndMillEngagementCalculator
	{
		// Token: 0x06001369 RID: 4969 RVA: 0x000A51F4 File Offset: 0x000A33F4
		private static double smethod_0(GInterface3 ginterface3_0, double double_0)
		{
			if (double_0 > 0.0)
			{
				if (ginterface3_0.Tool_Type.Subtype != Enums.ToolSubTypeNames.feedmill)
				{
					if (double_0 >= ginterface3_0.Corner_Rad)
					{
						double a = (90.0 - ginterface3_0.LeadAngle) * 3.141592653589793 / 180.0;
						double num = ginterface3_0.Diameter + 2.0 * double_0 * Math.Tan(a);
						if (num <= 0.0)
						{
							num = 0.0001;
						}
						return num;
					}
					if (ginterface3_0.Tool_Type.Subtype == Enums.ToolSubTypeNames.lensmill)
					{
						return Math.Min(2.0 * Math.Sqrt(Math.Pow(ginterface3_0.Corner_Rad, 2.0) - Math.Pow(ginterface3_0.Corner_Rad - double_0, 2.0)), ginterface3_0.Diameter);
					}
					return Math.Min(ginterface3_0.Diameter - 2.0 * ginterface3_0.Corner_Rad + 2.0 * Math.Sqrt(Math.Pow(ginterface3_0.Corner_Rad, 2.0) - Math.Pow(ginterface3_0.Corner_Rad - double_0, 2.0)), ginterface3_0.Diameter);
				}
			}
			return ginterface3_0.Diameter;
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x000A5348 File Offset: 0x000A3548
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
			if (!new List<Enums.ToolTypeNames>
			{
				Enums.ToolTypeNames.endmill,
				Enums.ToolTypeNames.threadmill
			}.Contains(cut.Tool_Type.Type) && cut.Tool_Type.Subtype != Enums.ToolSubTypeNames.vbit)
			{
				throw new ArgumentException("EndMillEngagementCalculator.ComputeIdealCut is only applicable to endmills.");
			}
			double num = Math.Max(0.0, cut.Flute_Len);
			double num2 = cut.Diameter;
			if (cut.LeadAngle > 90.0 && cut.Flute_Len > 0.0)
			{
				num2 = EndMillEngagementCalculator.smethod_0(cut, cut.Flute_Len);
			}
			if (cut.Slotting)
			{
				requestedWOC = num2;
				cut._WOC = requestedWOC;
			}
			double num3 = Math.Max(0.0, cut.Slotting ? EndMillEngagementCalculator.smethod_0(cut, num) : num2);
			cut.Ideal_Side_DOC = cut.Tool_Type.Side_doc * num2;
			cut.Ideal_Side_WOC = cut.Tool_Type.Side_woc * num2;
			cut.Ideal_Slot_DOC = cut.Tool_Type.Slot_doc * num2;
			double num4;
			double num5;
			if (cut.Slotting)
			{
				num4 = cut.Ideal_Slot_DOC * engagement_override;
				num5 = EndMillEngagementCalculator.smethod_0(cut, num4);
				if (num5 > num2)
				{
					num4 = cut.Tool_Type.Slot_doc * num2 * num2 / num5;
				}
			}
			else
			{
				num4 = cut.Ideal_Side_DOC * ((engagement_override > 1.0) ? engagement_override : 1.0);
				num5 = cut.Ideal_Side_WOC * ((engagement_override <= 1.0) ? engagement_override : 1.0);
			}
			double num6 = num4 * num5;
			double num7;
			double num8;
			if (requestedDOC > 0.0 && requestedWOC > 0.0)
			{
				num7 = num4;
				num8 = num5;
			}
			else if (requestedDOC > 0.0)
			{
				num7 = requestedDOC;
				if (!cut.Slotting)
				{
					num8 = ((num6 > 0.0) ? (num6 / num7) : num5);
				}
				else
				{
					num8 = EndMillEngagementCalculator.smethod_0(cut, num7);
				}
			}
			else if (requestedWOC > 0.0 && !cut.Slotting)
			{
				num8 = requestedWOC;
				num7 = ((num6 > 0.0) ? (num6 / num8) : num4);
			}
			else
			{
				num7 = num4;
				num8 = ((!cut.Slotting) ? (num6 / num7) : EndMillEngagementCalculator.smethod_0(cut, num7));
			}
			if (cut.Slotting)
			{
				num8 = EndMillEngagementCalculator.smethod_0(cut, num7);
			}
			double num9 = num7 * num8;
			if (cut.Slotting)
			{
				num9 = (num8 + cut.Diameter) / 2.0 * num7;
			}
			if (num9 <= 0.0 || num <= 0.0 || num3 <= 0.0)
			{
				num7 = Math.Min(Math.Max(0.0, num7), num);
				num8 = Math.Min(Math.Max(0.0, num8), num3);
				if (cut.Slotting)
				{
					num8 = EndMillEngagementCalculator.smethod_0(cut, num7);
					cut._WOC = num8;
					cut.Effective_Dia = num8;
				}
			}
			if (num7 > num)
			{
				num7 = num;
				if (cut.Slotting)
				{
					num8 = EndMillEngagementCalculator.smethod_0(cut, num7);
				}
				else
				{
					num8 = num9 / num7;
				}
			}
			if (num8 > num3)
			{
				if (!cut.Slotting)
				{
					num8 = num3;
					num7 = num9 / num8;
					if (num7 > num)
					{
						num7 = num;
						num8 = num3;
					}
				}
				else
				{
					num8 = num3;
				}
			}
			num7 = Math.Min(Math.Max(0.0, num7), num);
			num8 = Math.Min(Math.Max(0.0, num8), num3);
			if (cut.Slotting)
			{
				num8 = EndMillEngagementCalculator.smethod_0(cut, num7);
				if (!cut.Def.DOC)
				{
					cut._WOC = EndMillEngagementCalculator.smethod_0(cut, cut.DOC);
				}
				else
				{
					cut._WOC = EndMillEngagementCalculator.smethod_0(cut, num7);
				}
				cut.Effective_Dia = cut._WOC;
			}
			cut.Ideal_DOC = num7;
			cut.Ideal_WOC = num8;
			if (cut.Def.DOC)
			{
				cut.DOC = cut.Ideal_DOC;
			}
			if (cut.Def.WOC)
			{
				cut._WOC = cut.Ideal_WOC;
			}
			double num10 = num4 * num5;
			if (cut.DOC > 0.0 && cut._WOC > 0.0)
			{
				cut.tool_load_feed_factor = num10 / (cut.DOC * cut._WOC);
			}
			else
			{
				cut.tool_load_feed_factor = 1.0;
			}
			if (cut.DOC > 0.0)
			{
				cut.Effective_Dia = EndMillEngagementCalculator.smethod_0(cut, cut.DOC);
			}
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x000A57E8 File Offset: 0x000A39E8
		static EndMillEngagementCalculator()
		{
			LicenseManager.Validate(typeof(EndMillEngagementCalculator));
		}
	}
}
