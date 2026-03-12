using System;
using System.ComponentModel;
using HSMAdvisor.Interfaces;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor
{
	// Token: 0x020000DE RID: 222
	[LicenseProvider(typeof(Class41))]
	internal static class MachFormulas
	{
		// Token: 0x06000AFB RID: 2811 RVA: 0x00006360 File Offset: 0x00004560
		public static double calculatePSI(double HB, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			if (unit == MachFormulas.Unit.inch)
			{
				return 475.0 * HB;
			}
			return 0.006894759 * (475.0 * HB);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00006386 File Offset: 0x00004586
		public static double calculateKP(double uts, double mc)
		{
			return uts / 252230.0 * mc;
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00069EF0 File Offset: 0x000680F0
		public static double calculateEMSpindleSpeed(double diameter, double cuttingSpeed, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			double result;
			if (unit == MachFormulas.Unit.inch)
			{
				result = 12.0 / (3.141592653589793 * (cuttingSpeed / diameter));
			}
			else
			{
				result = 1000.0 * (cuttingSpeed / (3.141592653589793 / diameter));
			}
			return result;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00006395 File Offset: 0x00004595
		public static double calculateCrossSectional(double axialDepth, double requiredFeedTooth, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			return axialDepth * requiredFeedTooth;
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0000639A File Offset: 0x0000459A
		public static double calculateTangentialForce(double psi, double CrossSectional, double numInsertsCut, double machinability, double toolWear, int rounding)
		{
			return psi * CrossSectional * numInsertsCut * machinability * toolWear;
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x000063A6 File Offset: 0x000045A6
		public static double calculateTangentialForceII(double depthofCut, double feedRate, double powerConstant, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			if (unit != MachFormulas.Unit.inch)
			{
				return 60000.0 * depthofCut * feedRate * powerConstant;
			}
			return 396000.0 * depthofCut * feedRate * powerConstant;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00069F44 File Offset: 0x00068144
		public static double calculatePowerMotor(double powerCutter, double machineEfficiency, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			if (machineEfficiency >= 1.0)
			{
				machineEfficiency /= 100.0;
			}
			return powerCutter * machineEfficiency;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x000063CA File Offset: 0x000045CA
		public static double calculatePowerCutter(double tangentialForce, double cuttingSpeed, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			if (unit != MachFormulas.Unit.inch)
			{
				return tangentialForce * cuttingSpeed / 60000.0;
			}
			return tangentialForce * cuttingSpeed / 33000.0;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x000063EA File Offset: 0x000045EA
		public static double calculateFeedRate(double numInserts, double spindlespeed, double requiredFeedTooth, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			return numInserts * spindlespeed * requiredFeedTooth;
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x000063F1 File Offset: 0x000045F1
		public static double calculateReducedFeedTooth(double diameter, double numInserts, double spindlespeed, double radialWidth, double requiredFeedTooth, double feedRate)
		{
			if (radialWidth < diameter / 2.0)
			{
				return Math.Sqrt((diameter - radialWidth) * radialWidth) / (diameter * 2.0) * (feedRate / spindlespeed / numInserts);
			}
			return requiredFeedTooth;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00006421 File Offset: 0x00004621
		public static double calculateFeedRateWProd(double diameter, double numInserts, double Spindlespeed, double radialWidth, double RequiredFeedTooth, double FeedRate)
		{
			if (radialWidth < diameter / 2.0)
			{
				return numInserts * (Spindlespeed * RequiredFeedTooth) / (Math.Sqrt((diameter - radialWidth) * radialWidth) / (diameter * 2.0));
			}
			return FeedRate;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00069F70 File Offset: 0x00068170
		public static double calculateHB(double RockwellValue, MachFormulas.Rockwell RCScale = MachFormulas.Rockwell.c)
		{
			if (RCScale == MachFormulas.Rockwell.b)
			{
				if (RockwellValue < 40.0)
				{
					return 0.0;
				}
				if (RockwellValue < 55.0)
				{
					return 0.806 * RockwellValue + 48.0;
				}
				if (RockwellValue < 70.0)
				{
					return 1.646 * RockwellValue + 9.0;
				}
				if (RockwellValue < 85.0)
				{
					return 2.625 * RockwellValue - 60.0;
				}
				if (RockwellValue < 96.0)
				{
					return 4.555 * RockwellValue - 224.0;
				}
				if (RockwellValue < 121.0)
				{
					return 6.9 * RockwellValue - 447.0;
				}
			}
			else
			{
				if (RockwellValue < 20.0)
				{
					return 0.0;
				}
				if (RockwellValue < 31.0)
				{
					return 5.791 * RockwellValue + 109.5;
				}
				if (RockwellValue < 41.0)
				{
					return 8.57 * RockwellValue + 28.0;
				}
				if (RockwellValue < 51.0)
				{
					return 11.158 * RockwellValue - 80.0;
				}
				if (RockwellValue < 61.0)
				{
					return 17.57 * RockwellValue - 404.0;
				}
				if (RockwellValue < 66.0)
				{
					return 17.2 * RockwellValue - 379.0;
				}
			}
			return 0.0;
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00006451 File Offset: 0x00004651
		public static double calculateNumInsertsInCut(double diameter, int numInserts, double WOC)
		{
			return (double)numInserts * (Math.Asin((2.0 * WOC - diameter) / diameter) + Math.Asin(1.0)) / 2.0 / 3.141592653589793;
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0000648D File Offset: 0x0000468D
		public static double calculateTorque(double tangentialForce, double diameter, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			if (unit != MachFormulas.Unit.inch)
			{
				return tangentialForce * (diameter / 2.0) / 1000.0;
			}
			return tangentialForce * (diameter / 2.0);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x000064B7 File Offset: 0x000046B7
		public static double calculateSpindleSpeed(double diameter, double cuttingspeed, MachFormulas.Unit unit = MachFormulas.Unit.inch)
		{
			if (unit != MachFormulas.Unit.inch)
			{
				return 1000.0 * (cuttingspeed / (3.141592653589793 / diameter));
			}
			return 12.0 * (cuttingspeed / (3.141592653589793 / diameter));
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0006A110 File Offset: 0x00068310
		internal static double calculate_engagement_dia_at_doc(double TipDiameter, double LeadAngle, double DOC)
		{
			if (!(LeadAngle > 0.0 & LeadAngle != 90.0))
			{
				return TipDiameter;
			}
			return TipDiameter + Math.Tan((90.0 - LeadAngle) * MachFormulas.PI()) * DOC * 2.0;
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x000064EB File Offset: 0x000046EB
		internal static double calculate_engagement_dia_min_at_doc(double TipDiameter, double LeadAngle, double DOC)
		{
			return Math.Min(MachFormulas.calculate_engagement_dia_at_doc(TipDiameter, LeadAngle, DOC), TipDiameter);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x000064FB File Offset: 0x000046FB
		internal static double calculate_engagement_dia_max_at_doc(double TipDiameter, double LeadAngle, double DOC)
		{
			return Math.Max(MachFormulas.calculate_engagement_dia_at_doc(TipDiameter, LeadAngle, DOC), TipDiameter);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0006A164 File Offset: 0x00068364
		internal static double get_effective_dia_chamfer(double dia, double leadangle, double doc, double woc)
		{
			double num = MachFormulas.calculate_engagement_dia_at_doc(dia, leadangle, doc) - woc * 2.0;
			if (num < dia)
			{
				num = dia;
			}
			return num;
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0006A194 File Offset: 0x00068394
		internal static double get_helical_pitch(double dia, double circle_dia, double ramp_angle, bool external = false)
		{
			double num = 0.0;
			if (!external)
			{
				num = circle_dia - dia;
			}
			else if (external)
			{
				num = circle_dia + dia;
			}
			return Math.Tan(ramp_angle * MachFormulas.PI()) * 3.141592653589793 * num;
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0000650B File Offset: 0x0000470B
		internal static double get_linear_pitch(double line_length, double ramp_angle)
		{
			return Math.Tan(ramp_angle * MachFormulas.PI()) * line_length;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0006A1D8 File Offset: 0x000683D8
		internal static double get_MachiningHPower(double MRR, double kP, Enums.ToolTypeNames ToolTypeName)
		{
			int num = 1;
			double num2;
			switch (ToolTypeName)
			{
			case Enums.ToolTypeNames.drill:
				num2 = MRR * kP * 2.0;
				goto IL_67;
			case Enums.ToolTypeNames.endmill:
			case Enums.ToolTypeNames.chamfermill:
			case Enums.ToolTypeNames.threadmill:
			case Enums.ToolTypeNames.turn:
				num2 = MRR * kP;
				goto IL_67;
			case Enums.ToolTypeNames.tap:
				num2 = MRR * kP / 6.0;
				goto IL_67;
			}
			num2 = MRR * kP;
			IL_67:
			return num2 * (double)num;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0006A254 File Offset: 0x00068454
		public static double calc_base_chipload_HSS(double hb)
		{
			double num = 0.0;
			double num2 = 1.1;
			return (0.0137 * Math.Pow(2.71828183, -0.00338 * hb) * num2 + num) * 0.375;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0006A2AC File Offset: 0x000684AC
		public static double calc_base_chipload_Carbide(double hb)
		{
			double num = 0.0019;
			double num2 = 0.837;
			return (0.0137 * Math.Pow(2.71828183, -0.00338 * hb) * num2 + num) * 0.375;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0006A304 File Offset: 0x00068504
		public static double CalculateCutterCoreArea(double Diameter, int N)
		{
			double num = MachFormulas.CalculateFluteDiameter(Diameter, N);
			return 3.141592653589793 * Math.Pow(Diameter / 2.0, 2.0) - (double)N * (3.141592653589793 * Math.Pow(num / 2.0, 2.0));
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0006A368 File Offset: 0x00068568
		public static double CalculateFluteDiameter(double Diameter, int N)
		{
			if (N > 1)
			{
				return Diameter * Math.Sin(3.141592653589793 / (double)N) / (1.0 + Math.Sin(3.141592653589793 / (double)N));
			}
			return Diameter * 0.75;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0006A3B4 File Offset: 0x000685B4
		public static int CalculateRotatingToolCriticalRPM(double diameter, double length, double modulusOfElasticity_ksi, double density_lb_in3)
		{
			double num = 3.141592653589793;
			double num2 = num * Math.Pow(diameter, 4.0) / 64.0;
			double num3 = num * Math.Pow(diameter, 2.0) / 4.0;
			double num4 = modulusOfElasticity_ksi * 1000.0;
			double num5 = num3 * density_lb_in3;
			int num6 = 80;
			if (num5 == 0.0 | length == 0.0)
			{
				return 0;
			}
			double num7 = 0.56 * Math.Sqrt(num4 * num2 / num5) / Math.Pow(length, 2.0) * (double)num6;
			int result;
			try
			{
				result = Convert.ToInt32(num7 * 60.0 / (2.0 * num));
			}
			catch (Exception)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0006A4A0 File Offset: 0x000686A0
		public static double CalculateShaftMaxTorque(double diameter, double yeld_ksi)
		{
			double num = yeld_ksi * 1000.0;
			return 0.19634954084936207 * num * Math.Pow(diameter, 3.0);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0006A4D8 File Offset: 0x000686D8
		internal static double Calculate_Radial_Chip_Thinning(double Diameter, double WOC)
		{
			double num = 1.0;
			if (WOC * 2.0 < Diameter & WOC > 0.0)
			{
				num = 1.0 / Math.Sqrt(1.0 - Math.Pow(1.0 - 2.0 * WOC / Diameter, 2.0));
				if (num == 0.0)
				{
					num = 1.0;
				}
				if (num > 3.0)
				{
					num = 3.0;
				}
			}
			return num;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0006A580 File Offset: 0x00068780
		public static double Calculate_Ball_Roughness(double Step_Over, double Corner_Rad, bool mm = false)
		{
			int num = mm ? 1000 : 1;
			double num2 = 1.5;
			return MachFormulas.Calculate_Ball_Scallop(Step_Over, Corner_Rad) / 2.0 / num2 * 1000000.0 / (double)num;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0006A5C8 File Offset: 0x000687C8
		public static double Calculate_StepOver_Roughness(double Roughness, double Corner_Rad, bool mm = false)
		{
			int num = (!mm) ? 1 : 1000;
			double num2 = 1.5;
			return MachFormulas.Calculate_StepOver_Scallop(Roughness * 2.0 * num2 / 1000000.0 * (double)num, Corner_Rad);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0000651B File Offset: 0x0000471B
		public static double Calculate_StepOver_Scallop(double Scallop, double Corner_Rad)
		{
			return Math.Sqrt(Math.Pow(Corner_Rad, 2.0) - Math.Pow(Corner_Rad - Scallop, 2.0)) * 2.0;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0000654D File Offset: 0x0000474D
		public static double Calculate_Ball_Scallop(double StepOver, double Corner_Rad)
		{
			return Corner_Rad - Math.Sqrt(Math.Pow(Corner_Rad, 2.0) - Math.Pow(StepOver / 2.0, 2.0));
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00006451 File Offset: 0x00004651
		public static double Calculate_NumInCut(double diameter, int numInserts, double radialWidth)
		{
			return (double)numInserts * (Math.Asin((2.0 * radialWidth - diameter) / diameter) + Math.Asin(1.0)) / 2.0 / 3.141592653589793;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0000657F File Offset: 0x0000477F
		public static double Calculate_KP(double HB, double mach_factor = 1.25)
		{
			return HB / 507.0 * mach_factor;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0006A610 File Offset: 0x00068810
		public static double Calculate_UTS(double HB, bool metric = false)
		{
			double result;
			if (!metric)
			{
				result = 500.0 * HB;
			}
			else
			{
				result = 3.4473795000000003 * HB;
			}
			return result;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0000658E File Offset: 0x0000478E
		public static double Calculate_WOC_by_eng_angle(double Dia, double a)
		{
			return Dia / 2.0 - Math.Cos(a * MachFormulas.PI()) * (Dia / 2.0);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x000065B4 File Offset: 0x000047B4
		public static double PI()
		{
			return Math.Atan(1.0) * 4.0 / 180.0;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000065D8 File Offset: 0x000047D8
		public static double Rad2Deg(double val)
		{
			return 57.29577951308232 * val;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x000065E5 File Offset: 0x000047E5
		public static double Deg2Rad(double val)
		{
			return val / 57.29577951308232;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000065F2 File Offset: 0x000047F2
		public static double Calculate_eng_angle(double Dia, double Woc)
		{
			if (Woc > Dia)
			{
				return 180.0;
			}
			return Math.Acos((Dia / 2.0 - Woc) / (Dia / 2.0)) / MachFormulas.PI();
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00006626 File Offset: 0x00004826
		public static double Calculate_drill_point_length(double dia, double angle)
		{
			return Math.Tan(angle * MachFormulas.PI()) / 2.0 * dia;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0006A64C File Offset: 0x0006884C
		public static double Calculate_drill_point_dia(double depth, double angle)
		{
			double num = depth / (Math.Tan(angle * MachFormulas.PI()) / 2.0);
			if (double.IsNaN(num))
			{
				num = -1.0;
			}
			return num;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0006A68C File Offset: 0x0006888C
		public static double Calculate_RC2HB(double RockwellValue, bool HRB = false)
		{
			double result = 0.0;
			if (HRB)
			{
				if (RockwellValue >= 40.0)
				{
					if (RockwellValue < 55.0)
					{
						result = 0.806 * RockwellValue + 48.0;
					}
					else if (RockwellValue < 70.0)
					{
						result = 1.646 * RockwellValue + 9.0;
					}
					else if (RockwellValue >= 85.0)
					{
						if (RockwellValue >= 96.0)
						{
							if (RockwellValue < 121.0)
							{
								result = 6.9 * RockwellValue - 447.0;
							}
						}
						else
						{
							result = 4.555 * RockwellValue - 224.0;
						}
					}
					else
					{
						result = 2.625 * RockwellValue - 60.0;
					}
				}
				else
				{
					result = 0.0;
				}
			}
			else if (RockwellValue < 20.0)
			{
				result = 0.0;
			}
			else if (RockwellValue < 31.0)
			{
				result = 5.791 * RockwellValue + 109.5;
			}
			else if (RockwellValue < 41.0)
			{
				result = 8.57 * RockwellValue + 28.0;
			}
			else if (RockwellValue < 51.0)
			{
				result = 11.158 * RockwellValue - 80.0;
			}
			else if (RockwellValue < 61.0)
			{
				result = 17.57 * RockwellValue - 404.0;
			}
			else if (RockwellValue < 66.0)
			{
				result = 17.2 * RockwellValue - 379.0;
			}
			return result;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00006640 File Offset: 0x00004840
		public static double NotZeroElse1(double val)
		{
			if (val == 0.0)
			{
				return 1.0;
			}
			return val;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0006A86C File Offset: 0x00068A6C
		public static double CornerStrength(double leadAngleDeg)
		{
			double a = leadAngleDeg * 3.141592653589793 / 180.0;
			double num;
			if (leadAngleDeg <= 90.0)
			{
				num = 1.0 / Math.Sin(a);
			}
			else
			{
				num = Math.Sin(a);
			}
			if (num > 6.0)
			{
				num = 6.0;
			}
			if (num < 0.4)
			{
				num = 0.4;
			}
			return num;
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0006A8EC File Offset: 0x00068AEC
		internal static double get_top_of_flute_diameter(GInterface3 c)
		{
			if (c.Tool_Type.Subtype == Enums.ToolSubTypeNames.feedmill)
			{
				return c.Diameter;
			}
			double num = 0.0;
			double num2 = 0.0;
			if (Module1.rnd(c.Corner_Rad) > 0)
			{
				num = c.Corner_Rad - Math.Cos((90.0 - c.LeadAngle) * MachFormulas.PI()) * c.Corner_Rad;
				num2 = Math.Sin((90.0 - c.LeadAngle) * MachFormulas.PI()) * c.Corner_Rad;
			}
			return c.Diameter - num * 2.0 + Math.Tan((90.0 - c.LeadAngle) * MachFormulas.PI()) * (c.Flute_Len - (c.Corner_Rad - num2)) * 2.0;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0006A9CC File Offset: 0x00068BCC
		static MachFormulas()
		{
			LicenseManager.Validate(typeof(MachFormulas));
		}

		// Token: 0x020000DF RID: 223
		[LicenseProvider(typeof(Class41))]
		public enum Unit
		{
			// Token: 0x040007F1 RID: 2033
			inch,
			// Token: 0x040007F2 RID: 2034
			metric
		}

		// Token: 0x020000E0 RID: 224
		[LicenseProvider(typeof(Class41))]
		public enum Rockwell
		{
			// Token: 0x040007F4 RID: 2036
			c,
			// Token: 0x040007F5 RID: 2037
			b
		}
	}
}
