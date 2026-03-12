using System;
using System.ComponentModel;
using HSMAdvisor.Interfaces;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor.Calculators
{
	// Token: 0x020001B1 RID: 433
	[LicenseProvider(typeof(Class41))]
	public static class ThreadMillEngagementCalculator
	{
		// Token: 0x0600136C RID: 4972 RVA: 0x000A5808 File Offset: 0x000A3A08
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
			if (cut.Tool_Type.Type != Enums.ToolTypeNames.threadmill)
			{
				throw new ArgumentException("ThreadMillEngagementCalculator.ComputeIdealCut is only applicable to thread mills.");
			}
			double num = cut.Tool_Type.Side_doc * cut.Flute_Len;
			double num2 = ((cut.Thread_Pitch > 0.0) ? (cut.Thread_Pitch * 0.701) : 0.001) * engagement_override;
			double num3 = num * num2;
			double num4 = num;
			double num5;
			if (requestedWOC > 0.0)
			{
				num5 = num2;
			}
			else
			{
				num5 = num3 / num4;
			}
			double num6 = Math.Max(0.0, cut.Flute_Len);
			if (num4 > num6)
			{
				num4 = num6;
			}
			num4 = Math.Max(0.0, num4);
			num5 = Math.Max(0.0, num5);
			cut.Ideal_DOC = num4;
			cut.Ideal_WOC = num5;
			cut.Ideal_Side_DOC = num4;
			cut.Ideal_Side_WOC = num5;
			cut.Ideal_Slot_DOC = num4;
			if (cut.Def.DOC)
			{
				cut.DOC = ((requestedDOC > 0.0) ? requestedDOC : cut.Ideal_DOC);
			}
			if (cut.Def.WOC)
			{
				cut._WOC = ((requestedWOC > 0.0) ? requestedWOC : cut.Ideal_WOC);
			}
			double num7 = num * num2;
			if (cut.DOC > 0.0 && cut._WOC > 0.0 && num7 > 0.0)
			{
				cut.tool_load_feed_factor = num7 / (cut.DOC * cut._WOC);
				return;
			}
			cut.tool_load_feed_factor = 1.0;
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x000A59D0 File Offset: 0x000A3BD0
		static ThreadMillEngagementCalculator()
		{
			LicenseManager.Validate(typeof(ThreadMillEngagementCalculator));
		}
	}
}
