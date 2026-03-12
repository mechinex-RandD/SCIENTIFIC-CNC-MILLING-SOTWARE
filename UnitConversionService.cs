using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace HSMAdvisor
{
	// Token: 0x0200003B RID: 59
	[LicenseProvider(typeof(Class41))]
	internal static class UnitConversionService
	{
		// Token: 0x060003FA RID: 1018 RVA: 0x0001D694 File Offset: 0x0001B894
		public static void SetMetric(Calculation c, bool f)
		{
			UnitConversionService.ImperialValues(c);
			c.Diameter_m = f;
			c.Tip_Diameter_m = f;
			c.Shank_Dia_m = f;
			c.Flute_Len_m = f;
			c.Stickout_m = f;
			c.Shoulder_Len_m = f;
			c.Shoulder_Dia_m = f;
			c.Corner_Rad_m = f;
			c.StepOver_m = f;
			c.OAL_Len_m = f;
			c.Input_Units_m = f;
			c.Thread_Pitch_m = f;
			c.Result_Units_m = f;
			c.WOC_m = f;
			c.DOC_m = f;
			c.Depth_m = f;
			c.Peck_m = f;
			c.Effective_Dia_m = f;
			c.Pilot_Hole_m = f;
			c.SFM_m = f;
			c.IPT_m = f;
			c.FEED_m = f;
			c.Ideal_IPT_m = f;
			c.Ideal_SFM_m = f;
			c.Circle_Dia_m = f;
			UnitConversionService.NormalValues(c);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001D75C File Offset: 0x0001B95C
		public static void CutStructureMetric(Calculation c)
		{
			if (!c.Diameter_m)
			{
				c.Diameter *= 25.4;
			}
			if (!c.Shank_Dia_m)
			{
				c.Shank_Dia *= 25.4;
			}
			if (!c.Flute_Len_m)
			{
				c.Flute_Len *= 25.4;
			}
			if (!c.Stickout_m)
			{
				c.Stickout *= 25.4;
			}
			if (!c.Shoulder_Len_m)
			{
				c.Shoulder_Len *= 25.4;
			}
			if (!c.Shoulder_Dia_m)
			{
				c.Shoulder_Dia *= 25.4;
			}
			if (!c.OAL_Len_m)
			{
				c.OAL_Len *= 25.4;
			}
			if (!c.Corner_Rad_m)
			{
				c.Corner_Rad *= 25.4;
			}
			if (!c.DOC_m)
			{
				c.DOC *= 25.4;
			}
			if (!c.WOC_m)
			{
				c.WOC *= 25.4;
			}
			if (!c.StepOver_m)
			{
				c.StepOver *= 25.4;
			}
			if (!c.Max_Feed_m)
			{
				c.Machine.Max_Feed = c.Machine.Max_Feed * 25.4;
			}
			if (!c.Max_Torque_m)
			{
				c.Machine.Max_Torque = Module1.u_convert(c.Machine.Max_Torque, "ft-lb");
			}
			if (!c.Max_HP_m)
			{
				c.Machine.Max_Torque = Module1.u_convert(c.Machine.Max_HP, "HP");
			}
			if (!c.Peck_m)
			{
				c.Peck *= 25.4;
			}
			if (!c.IPT_m)
			{
				c.IPT *= 25.4;
			}
			if (!c.FEED_m)
			{
				c.FEED *= 25.4;
			}
			if (!c.Pilot_Hole_m)
			{
				c.Pilot_Hole *= 25.4;
			}
			if (!c.SFM_m)
			{
				c.SFM *= 0.3048;
			}
			if (!c.Ideal_IPT_m)
			{
				c.Ideal_IPT *= 25.4;
			}
			if (!c.Ideal_SFM_m)
			{
				c.Ideal_SFM *= 0.3048;
			}
			if (!c.Circle_Dia_m)
			{
				c.Circle_Dia *= 25.4;
			}
			if (!c.Depth_m)
			{
				c.Depth *= 25.4;
			}
			if (!c.Effective_Dia_m)
			{
				c.Effective_Dia *= 25.4;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001DA58 File Offset: 0x0001BC58
		public static void SetToolMmFlag(Calculation c, bool f)
		{
			c.Diameter_m = f;
			c.Shank_Dia_m = f;
			c.Flute_Len_m = f;
			c.Stickout_m = f;
			c.Shoulder_Len_m = f;
			c.Shoulder_Dia_m = f;
			c.Corner_Rad_m = f;
			c.StepOver_m = f;
			c.OAL_Len_m = f;
			c.Input_Units_m = f;
			c.Thread_Pitch_m = f;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001DAB4 File Offset: 0x0001BCB4
		public static void SetCutMmFlag(Calculation c, bool f)
		{
			c.Result_Units_m = f;
			c.WOC_m = f;
			c.DOC_m = f;
			c.Depth_m = f;
			c.Peck_m = f;
			c.Effective_Dia_m = f;
			c.SFM_m = f;
			c.IPT_m = f;
			c.FEED_m = f;
			c.Ideal_IPT_m = f;
			c.Ideal_SFM_m = f;
			c.Circle_Dia_m = f;
			c.Pilot_Hole_m = f;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001DB1C File Offset: 0x0001BD1C
		public static double ReturnInches(Calculation c, double field, bool field_m)
		{
			if (c.InchesOnly)
			{
				return field;
			}
			if (field_m)
			{
				return Math.Round(field / 25.4, 4);
			}
			return Math.Round(field, 4);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001DB50 File Offset: 0x0001BD50
		public static double ReturnUnits(Calculation c, double field, bool field_m, bool to_Metric)
		{
			if (c.InchesOnly)
			{
				return field;
			}
			if (field_m & !to_Metric)
			{
				return field / 25.4;
			}
			if (field_m == to_Metric)
			{
				return field;
			}
			if (!field_m && to_Metric)
			{
				return field * 25.4;
			}
			return field;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001DB98 File Offset: 0x0001BD98
		public static double ReturnSfmUnits(Calculation c, double field, bool field_m, bool to_Metric)
		{
			if (c.InchesOnly)
			{
				return field;
			}
			if (field_m & !to_Metric)
			{
				return Math.Round(field * 3.281, 4);
			}
			if (field_m == to_Metric)
			{
				return Math.Round(field, 4);
			}
			if (field_m || !to_Metric)
			{
				return Math.Round(field, 4);
			}
			return Math.Round(field / 3.281, 4);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001DBF8 File Offset: 0x0001BDF8
		public static void ToggleUnits(ref double Field, ref bool Field_m, Label Control_ = null, string imperial_text = "", string metric_text = "", double to_metric_factor = 1.0)
		{
			if (!Field_m)
			{
				if (Control_ != null)
				{
					Control_.Text = metric_text;
				}
				Field *= to_metric_factor;
				Field_m = true;
				return;
			}
			if (Control_ != null)
			{
				Control_.Text = imperial_text;
			}
			Field /= to_metric_factor;
			Field_m = false;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001DC34 File Offset: 0x0001BE34
		public static void ImperialValues(Calculation c)
		{
			if (c.Diameter_m)
			{
				c.Diameter /= 25.4;
			}
			if (c.Stickout_m)
			{
				c.Stickout /= 25.4;
			}
			if (c.Shoulder_Len_m)
			{
				c.Shoulder_Len /= 25.4;
			}
			if (c.Shoulder_Dia_m)
			{
				c.Shoulder_Dia /= 25.4;
			}
			if (c.Flute_Len_m)
			{
				c.Flute_Len /= 25.4;
			}
			if (c.Corner_Rad_m)
			{
				c.Corner_Rad /= 25.4;
			}
			if (c.Shank_Dia_m)
			{
				c.Shank_Dia /= 25.4;
			}
			if (c.DOC_m)
			{
				c.DOC /= 25.4;
			}
			if (c.WOC_m)
			{
				c.WOC /= 25.4;
			}
			if (c.StepOver_m)
			{
				c.StepOver /= 25.4;
			}
			if (c.Max_Feed_m)
			{
				c.Machine.Max_Feed = c.Machine.Max_Feed / 25.4;
			}
			if (c.Peck_m)
			{
				c.Peck /= 25.4;
			}
			if (c.Pilot_Hole_m)
			{
				c.Pilot_Hole /= 25.4;
			}
			if (c.Max_HP_m)
			{
				c.Machine.Max_HP = Module1.u_convert(c.Machine.Max_HP, "kW");
			}
			if (c.Max_Torque_m)
			{
				c.Machine.Max_Torque = Module1.u_convert(c.Machine.Max_Torque, "N-M");
			}
			if (c.IPT_m)
			{
				c.IPT /= 25.4;
				c.Real_IPT /= 25.4;
			}
			if (c.SFM_m)
			{
				c.SFM /= 0.3048;
				c.Real_SFM /= 0.3048;
			}
			if (c.FEED_m)
			{
				c.FEED /= 25.4;
			}
			if (c.FEED_m)
			{
				c.FEED_Plunge /= 25.4;
			}
			if (c.Ideal_SFM_m)
			{
				c.Ideal_SFM /= 0.3048;
			}
			if (c.Ideal_IPT_m)
			{
				c.Ideal_IPT /= 25.4;
			}
			if (c.Circle_Dia_m)
			{
				c.Circle_Dia /= 25.4;
			}
			if (c.Depth_m)
			{
				c.Depth /= 25.4;
			}
			if (c.Effective_Dia_m)
			{
				c.Effective_Dia /= 25.4;
			}
			if (c.Thread_Drill_Dia_m)
			{
				c.Thread_Drill_Dia /= 25.4;
			}
			if (c.Thread_Pitch_m)
			{
				c.Thread_Pitch /= 25.4;
			}
			if (c.Input_Units_m)
			{
				c.Chip_Thickness = Module1.u_convert(c.Chip_Thickness, "MM");
			}
			c.InchesOnly = true;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001DFBC File Offset: 0x0001C1BC
		public static void NormalValues(Calculation c)
		{
			GageComputationService.UpdatePercentages(c);
			if (c.Diameter_m)
			{
				c.Diameter *= 25.4;
			}
			if (c.Tip_Diameter_m)
			{
				c.Tip_Diameter *= 25.4;
			}
			if (c.Stickout_m)
			{
				c.Stickout *= 25.4;
			}
			if (c.Shoulder_Len_m)
			{
				c.Shoulder_Len *= 25.4;
			}
			if (c.Flute_Len_m)
			{
				c.Flute_Len *= 25.4;
			}
			if (c.Corner_Rad_m)
			{
				c.Corner_Rad *= 25.4;
			}
			if (c.Shank_Dia_m)
			{
				c.Shank_Dia *= 25.4;
			}
			if (c.Shoulder_Dia_m)
			{
				c.Shoulder_Dia *= 25.4;
			}
			if (c.DOC_m)
			{
				c.DOC *= 25.4;
			}
			if (c.WOC_m)
			{
				c._WOC *= 25.4;
			}
			if (c.StepOver_m)
			{
				c.StepOver *= 25.4;
			}
			if (c.Max_Feed_m)
			{
				c.Machine.Max_Feed = c.Machine.Max_Feed * 25.4;
			}
			if (c.Peck_m)
			{
				c.Peck *= 25.4;
			}
			if (c.Pilot_Hole_m)
			{
				c.Pilot_Hole *= 25.4;
			}
			if (c.Max_HP_m)
			{
				c.Machine.Max_HP = Module1.u_convert(c.Machine.Max_HP, "HP");
			}
			if (c.Max_Torque_m)
			{
				c.Machine.Max_Torque = Module1.u_convert(c.Machine.Max_Torque, "FT-LB");
			}
			if (c.IPT_m)
			{
				c.IPT *= 25.4;
				c.Real_IPT *= 25.4;
			}
			if (c.SFM_m)
			{
				c.SFM *= 0.3048;
				c.Real_SFM *= 0.3048;
			}
			if (c.FEED_m)
			{
				c.FEED *= 25.4;
			}
			if (c.FEED_m)
			{
				c.FEED_Plunge *= 25.4;
			}
			if (c.Ideal_SFM_m)
			{
				c.Ideal_SFM *= 0.3048;
			}
			if (c.Ideal_IPT_m)
			{
				c.Ideal_IPT *= 25.4;
			}
			if (c.Circle_Dia_m)
			{
				c.Circle_Dia *= 25.4;
			}
			if (c.Depth_m)
			{
				c.Depth *= 25.4;
			}
			if (c.Effective_Dia_m)
			{
				c.Effective_Dia *= 25.4;
			}
			if (c.Thread_Drill_Dia_m)
			{
				c.Thread_Drill_Dia *= 25.4;
			}
			if (c.Thread_Pitch_m)
			{
				c.Thread_Pitch *= 25.4;
			}
			GageComputationService.ConvertForUnits(c);
			c.InchesOnly = false;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001E350 File Offset: 0x0001C550
		static UnitConversionService()
		{
			LicenseManager.Validate(typeof(UnitConversionService));
		}
	}
}
