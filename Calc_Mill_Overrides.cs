using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HSMAdvisor.Interfaces;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor.Calculators
{
	// Token: 0x020001AC RID: 428
	[LicenseProvider(typeof(Class41))]
	internal class Calc_Mill_Overrides
	{
		// Token: 0x0600135B RID: 4955 RVA: 0x000A3888 File Offset: 0x000A1A88
		internal static bool Calculate(GInterface3 cut, bool preset_SPEEDS = false)
		{
			cut.Feed_Override = null;
			cut.SFM_Override = null;
			List<Calculation.override_> override_Arr = new List<Calculation.override_>();
			if (cut.Override_Arr.Any(new Func<Calculation.override_, bool>(Calc_Mill_Overrides.<>c.<>c_0.method_0)))
			{
				override_Arr = cut.Override_Arr.ToList<Calculation.override_>();
			}
			cut.Override_Arr = new List<Calculation.override_>();
			bool result = false;
			if (cut.Machine.Max_RPM < cut.RPM & cut.Machine.Max_RPM > 0)
			{
				cut.Override_Arr.Add(new Calculation.override_
				{
					@override = (double)cut.Machine.Max_RPM / (double)cut.RPM,
					ErrCode = Calculation.ErrorTypes.MachineMaxRpm,
					Err = LanguageModule.Lang("ERR_MaxRPM", null),
					remedy = LanguageModule.Lang("ERR_MaxRPM_Remedy", null),
					recalc = true,
					sfm = true
				});
			}
			if (cut.Tool_Max_RPM < cut.RPM & cut.Tool_Max_RPM > 0 & cut.Override_Arr.Count == 0)
			{
				cut.Override_Arr.Add(new Calculation.override_
				{
					@override = (double)cut.Tool_Max_RPM / (double)cut.RPM,
					ErrCode = Calculation.ErrorTypes.ToolMaxRpm,
					Err = LanguageModule.Lang("ERR_Tool_MaxRPM", null),
					remedy = LanguageModule.Lang("ERR_Tool_MaxRPM_Remedy", null),
					recalc = true,
					sfm = true
				});
				result = true;
			}
			if (cut.critical_RPM < cut.RPM & cut.critical_RPM > 0 & cut.Override_Arr.Count == 0)
			{
				cut.Override_Arr.Add(new Calculation.override_
				{
					@override = (double)cut.critical_RPM / (double)cut.RPM,
					ErrCode = Calculation.ErrorTypes.ToolCriticalRPM,
					Err = LanguageModule.Lang("ERR_Tool_Length_PRM_Reduced", null),
					remedy = LanguageModule.Lang("ERR_Tool_Length_PRM_Reduced_Remedy", null),
					recalc = true,
					sfm = true
				});
				result = false;
			}
			if (cut.Machine.Max_Feed < cut.FEED & cut.Override_Arr.Count == 0 & cut.Machine.Max_Feed > 0.0 & cut.Override_Arr.Count == 0)
			{
				cut.Override_Arr.Add(new Calculation.override_
				{
					@override = cut.Machine.Max_Feed / cut.FEED * 0.999,
					ErrCode = Calculation.ErrorTypes.MachineMaxFeed,
					Err = LanguageModule.Lang("ERR_Machine_Max_Feedrate", new string[]
					{
						cut.Machine.Max_Feed.ToString()
					}),
					remedy = LanguageModule.Lang("ERR_Machine_Max_Feedrate_Remedy", null),
					recalc = true,
					feed = true
				});
				result = true;
			}
			if (cut.Machine.Min_RPM > cut.RPM & cut.RPM > 0 & cut.Override_Arr.Count == 0)
			{
				cut.Override_Arr.Add(new Calculation.override_
				{
					@override = (double)cut.Machine.Min_RPM / (double)cut.RPM,
					ErrCode = Calculation.ErrorTypes.MachineMinRpm,
					Err = LanguageModule.Lang("ERR_Machine_MinRPM_Limit", null),
					remedy = LanguageModule.Lang("ERR_Machine_MinRPM_Limit_Remedy", null),
					recalc = true,
					sfm = true
				});
				result = true;
			}
			double num = cut.Machine.ReducedByWarningAt(cut.Machine.Max_HP);
			double num2 = cut.Machine.ReducedByWarningAt(cut.Machine.Max_Torque);
			if (cut.Machine.Use_Curve & cut.Override_Arr.Count == 0)
			{
				num = Module1.DT_Curve_Power_Point(cut.Machine, (double)cut.RPM, false);
				if (num > cut.Machine.ReducedByWarningAt(cut.Machine.Max_HP))
				{
					num = cut.Machine.ReducedByWarningAt(cut.Machine.Max_HP);
				}
			}
			double num3 = cut.Machine.ReducedByWarningAt(cut.Machine.isMetric ? Module1.u_convert(cut.Machine.Max_Force, "KG") : cut.Machine.Max_Force);
			if (cut.Tool_Type.Type == Enums.ToolTypeNames.endmill && ((cut.Def.DOC | (cut.Def.WOC & !cut.Slotting)) & cut.Override_Arr.Count == 0))
			{
				double num4 = (cut.ProdFactor < 1.0) ? cut.ProdFactor : 1.0;
				if (!(num < cut.Gages.Power / num4 & num > 0.0))
				{
					if (num2 < cut.Gages.Torque / num4 & num2 > 0.0 & !cut.Machine.Use_Curve)
					{
						cut.bigLoop = true;
						cut.big_loop_cross_override = cut.big_loop_cross_override * num2 / cut.Gages.Torque * 0.99 * num4;
						cut.Override_Arr.Add(new Calculation.override_
						{
							ErrCode = Calculation.ErrorTypes.MachineMaxPowerToolEngagement
						});
						result = true;
					}
				}
				else
				{
					cut.bigLoop = true;
					cut.big_loop_cross_override = cut.big_loop_cross_override * num / cut.Gages.Power * 0.99 * num4;
					cut.Override_Arr.Add(new Calculation.override_
					{
						ErrCode = Calculation.ErrorTypes.MachineMaxPowerToolEngagement
					});
					result = true;
				}
				if ((num3 > 0.0 && num3 < cut.Gages.Tool_Force) & cut.Override_Arr.Count == 0)
				{
					cut.bigLoop = true;
					cut.big_loop_cross_override = cut.big_loop_cross_override * num3 / cut.Gages.Tool_Force;
					cut.Override_Arr.Add(new Calculation.override_
					{
						ErrCode = Calculation.ErrorTypes.MachineMaxPowerToolEngagement
					});
					result = true;
				}
			}
			else
			{
				if (num < cut.Gages.Power & num > 0.0 & cut.Override_Arr.Count == 0)
				{
					if (cut.Machine.Use_Curve)
					{
						cut.Override_Arr.Add(new Calculation.override_
						{
							@override = num / cut.Gages.Power,
							ErrCode = Calculation.ErrorTypes.MachineMaxPowerCurve,
							Err = LanguageModule.Lang("ERR_Machine_PowerCurve_Limit", null),
							remedy = LanguageModule.Lang("ERR_Machine_PowerCurve_Limit_Remedy", null),
							recalc = true,
							feed = true
						});
					}
					else
					{
						cut.Override_Arr.Add(new Calculation.override_
						{
							@override = num / cut.Gages.Power,
							ErrCode = Calculation.ErrorTypes.MachineMaxPower,
							Err = LanguageModule.Lang("ERR_Machine_Power_Limit", null),
							remedy = LanguageModule.Lang("ERR_MAchine_Power_Limit_Remedy", null),
							recalc = true,
							feed = true
						});
					}
					result = true;
				}
				if (num2 < cut.Gages.Torque & num2 > 0.0 & cut.Override_Arr.Count == 0 & cut.Gages.Torque > 0.0 & !cut.Machine.Use_Curve)
				{
					cut.Override_Arr.Add(new Calculation.override_
					{
						@override = num2 / cut.Gages.Torque * 0.99,
						ErrCode = Calculation.ErrorTypes.MachineMaxTorque,
						Err = LanguageModule.Lang("ERR_Machine_Torque_Limit", null),
						remedy = LanguageModule.Lang("ERR_Machine_Torque_Limit_Remedy", null),
						recalc = true,
						feed = true
					});
					result = true;
				}
				if ((cut.Machine.Max_Force > 0.0 && num3 < cut.Gages.Tool_Force) & cut.Gages.Tool_Force > 0.0 & cut.Override_Arr.Count == 0)
				{
					cut.Override_Arr.Add(new Calculation.override_
					{
						@override = num3 / cut.Gages.Tool_Force * 0.99,
						ErrCode = Calculation.ErrorTypes.MachineMaxCuttingForce,
						Err = LanguageModule.Lang("ERR_Machine_Max_Force_Limit", null),
						remedy = LanguageModule.Lang("ERR_Machine_Max_Force_Limit_Remedy", null),
						recalc = true,
						feed = true
					});
					result = true;
				}
			}
			if (cut.max_deflection_PC < cut.Gages.Tool_Deflection / cut.Gages.Tool_Max_Deflection * 100.0 & cut.max_deflection_PC > 0.0 & cut.Gages.Tool_Deflection > 0.0 & cut.Gages.Tool_Max_Deflection > 0.0 & cut.Override_Arr.Count == 0)
			{
				if (preset_SPEEDS)
				{
					cut.max_deflection_PC = cut.Gages.Tool_Deflection / cut.Gages.Tool_Max_Deflection * 100.0;
				}
				else
				{
					cut.Override_Arr.Add(new Calculation.override_
					{
						@override = cut.max_deflection_PC * (cut.Gages.Tool_Max_Deflection / cut.Gages.Tool_Deflection / 100.0) * 0.99,
						ErrCode = Calculation.ErrorTypes.ToolMaxDeflection,
						Err = LanguageModule.Lang("ERR_Tool_Deflection_Limit", null),
						remedy = LanguageModule.Lang("ERR_Tool_Deflection_Limit_Remedy", null),
						recalc = true,
						feed = true
					});
					result = true;
				}
			}
			if (cut.max_torque_PC < cut.Gages.Torque / cut.Gages.Tool_Max_Torque * 100.0 & cut.max_torque_PC > 0.0 & cut.Gages.Tool_Max_Torque > 0.0 & cut.Override_Arr.Count == 0)
			{
				if (preset_SPEEDS)
				{
					cut.max_torque_PC = cut.Gages.Torque / cut.Gages.Tool_Max_Torque * 100.0;
				}
				else
				{
					cut.Override_Arr.Add(new Calculation.override_
					{
						@override = cut.max_torque_PC * (cut.Gages.Tool_Max_Torque / cut.Gages.Torque / 100.0) * 0.99,
						ErrCode = Calculation.ErrorTypes.ToolMaxTorque,
						Err = LanguageModule.Lang("ERR_Tool_Torque_Limit", null),
						remedy = LanguageModule.Lang("ERR_Tool_Torque_Limit_Remedy", null),
						recalc = true,
						feed = true
					});
					result = true;
				}
			}
			if (cut.Tool_Type.Id == Enums.ToolTypes.ThreadMill && (cut.Circle_External == 0 & cut.Circle_Dia <= cut.Diameter + cut.WOC * 2.0))
			{
				cut.Override_Arr.Add(new Calculation.override_
				{
					@override = 1.0,
					ErrCode = Calculation.ErrorTypes.ThreadMillMinCircleDia,
					Err = LanguageModule.Lang("ERR_ThreadMill_Circle_Dia", null),
					remedy = LanguageModule.Lang("ERR_ThreadMill_Circle_Dia_Remedy", null),
					recalc = false,
					feed = false
				});
			}
			if (!cut.bigLoop)
			{
				int i = 0;
				int num5 = cut.Override_Arr.Count - 1;
				while (i <= num5)
				{
					if (cut.Override_Arr[i].recalc)
					{
						if (!cut.Override_Arr[i].feed)
						{
							if (cut.Override_Arr[i].sfm)
							{
								cut.SFM_Override = cut.Override_Arr[i];
							}
						}
						else
						{
							cut.Feed_Override = cut.Override_Arr[i];
						}
						result = true;
					}
					i++;
				}
			}
			if (cut.Override_Arr.Count == 0)
			{
				cut.Override_Arr = override_Arr;
			}
			return result;
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x000A448C File Offset: 0x000A268C
		static Calc_Mill_Overrides()
		{
			LicenseManager.Validate(typeof(Calc_Mill_Overrides));
		}
	}
}
