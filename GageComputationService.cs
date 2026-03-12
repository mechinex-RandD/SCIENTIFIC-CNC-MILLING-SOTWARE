using System;
using System.ComponentModel;

namespace HSMAdvisor
{
	// Token: 0x0200003C RID: 60
	[LicenseProvider(typeof(Class41))]
	internal static class GageComputationService
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x0001E370 File Offset: 0x0001C570
		public static void UpdatePercentages(Calculation c)
		{
			double num = c.Machine.Max_HP;
			double num2 = c.Machine.Max_Torque;
			if (c.Machine.Use_Curve)
			{
				num = Module1.DT_Curve_Power_Point(c.Machine, (double)c.RPM, false);
				if (num > c.Machine.Max_HP)
				{
					num = c.Machine.Max_HP;
				}
				num2 = num * 63030.0 / (double)c.RPM / 12.0;
			}
			c.Gages.Power_PC = Math.Round((num <= 0.0) ? 0.0 : (c.Gages.Power / num * 100.0));
			c.Gages.Torque_PC = Math.Round((num2 > 0.0) ? (c.Gages.Torque / num2 * 100.0) : 0.0);
			c.Gages.Tool_Torque_PC = Math.Round(c.Gages.Torque / c.Gages.Tool_Max_Torque * 100.0);
			double num3 = (!c.Machine.isMetric) ? c.Machine.Max_Force : Module1.u_convert(c.Machine.Max_Force, "KG");
			c.Gages.Machine_Force_PC = Math.Round(c.Gages.Tool_Force / num3 * 100.0);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001E500 File Offset: 0x0001C700
		public static void ConvertForUnits(Calculation c)
		{
			if (c.Max_HP_m)
			{
				c.Gages.Power = Module1.u_convert(c.Gages.Power, "HP");
			}
			if (c.Max_Torque_m)
			{
				c.Gages.Torque = Module1.u_convert(c.Gages.Torque, "FT-LB");
			}
			if (c.Input_Units_m)
			{
				c.Gages.MRR = Module1.u_convert(c.Gages.MRR, "IN^3");
				c.Gages.Tool_Max_Torque = Module1.u_convert(c.Gages.Tool_Max_Torque, "FT-LB");
				c.Gages.Tool_Deflection = c.Gages.Tool_Deflection * 25.4;
				c.Gages.Tool_Max_Deflection = c.Gages.Tool_Max_Deflection * 25.4;
				c.Gages.Tool_Force = Module1.u_convert(c.Gages.Tool_Force, "LB");
				c.Chip_Thickness = Module1.u_convert(c.Chip_Thickness, "IN");
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001E620 File Offset: 0x0001C820
		static GageComputationService()
		{
			LicenseManager.Validate(typeof(GageComputationService));
		}
	}
}
