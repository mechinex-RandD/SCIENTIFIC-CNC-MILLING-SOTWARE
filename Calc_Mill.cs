using System;
using System.ComponentModel;
using HSMAdvisor.Interfaces;
using HSMAdvisor.Modules.Calculators;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor.Calculators
{
	// Token: 0x020001B3 RID: 435
	[LicenseProvider(typeof(Class41))]
	internal static class Calc_Mill
	{
		// Token: 0x06001370 RID: 4976 RVA: 0x000A67CC File Offset: 0x000A49CC
		internal static void Calculate(GInterface3 cut, bool preset_SPEEDS = false)
		{
			int rpm = cut.RPM;
			double feed = cut.FEED;
			double num = (cut.Tool_Type.Diameter != 0.0) ? Math.Abs(cut.Tool_Type.Diameter) : cut.Tool_Type.Diameter;
			if (!cut.Def.Diameter && cut.Diameter > 0.0)
			{
				if (Module1.RoundedEquals(cut.Diameter, num))
				{
					cut.Def.Diameter = true;
				}
			}
			else
			{
				cut.Diameter = num;
				cut.Def.Diameter = true;
			}
			if (cut.Machine.Max_RPM <= 0)
			{
				cut.Machine.Max_RPM = 1000000;
			}
			cut.Ideal_Len = cut.Diameter * cut.Tool_Type.Tool_len;
			cut.Ideal_Flute_Len = ((cut.Tool_Type.Flute_len >= 0.0) ? (cut.Diameter * cut.Tool_Type.Flute_len) : Math.Abs(cut.Tool_Type.Flute_len));
			if (cut.Ideal_Flute_Len < cut.Tool_Type.Flute_len_min)
			{
				cut.Ideal_Flute_Len = cut.Tool_Type.Flute_len_min;
			}
			if (cut.Ideal_Flute_Len > cut.Tool_Type.Flute_len_max && cut.Tool_Type.Flute_len_max > 0.0)
			{
				cut.Ideal_Flute_Len = cut.Tool_Type.Flute_len_max;
			}
			double num2 = (cut.Tool_Type.Shank_dia == 0.0) ? cut.Diameter : ((cut.Tool_Type.Shank_dia > 0.0) ? (cut.Tool_Type.Shank_dia * cut.Diameter) : Math.Abs(cut.Tool_Type.Shank_dia));
			if (!cut.Def.Shank_Dia && cut.Shank_Dia > 0.0)
			{
				if (Module1.RoundedEquals(cut.Shank_Dia, num2))
				{
					cut.Def.Shank_Dia = true;
				}
			}
			else
			{
				cut.Shank_Dia = num2;
				cut.Def.Shank_Dia = true;
			}
			int num3 = cut.Tool_Type.Flutes;
			ValueTuple<int, int> recommendedFluteRange = FluteRecommendation.GetRecommendedFluteRange(cut.Tool_Type.Id, cut.Material.Group);
			if (recommendedFluteRange.Item1 > 0)
			{
				num3 = Math.Max(cut.Tool_Type.Flutes, recommendedFluteRange.Item1);
			}
			if (recommendedFluteRange.Item2 > 0)
			{
				num3 = Math.Min(num3, recommendedFluteRange.Item2);
			}
			if (!cut.Def.Flute_N && cut.Flute_N > 0)
			{
				if (cut.Flute_N == num3)
				{
					cut.Def.Flute_N = true;
				}
			}
			else
			{
				cut.Flute_N = num3;
				cut.Def.Flute_N = true;
			}
			if (recommendedFluteRange.Item1 > 0 && cut.Flute_N < recommendedFluteRange.Item1)
			{
				cut.warning.Add(new FieldWarning("Flute_N", string.Format("Flute count {0} is below recommended minimum {1} for this Tool Type and Material combination", cut.Flute_N, recommendedFluteRange.Item1)));
			}
			else if (recommendedFluteRange.Item2 > 0 && cut.Flute_N > recommendedFluteRange.Item2)
			{
				cut.warning.Add(new FieldWarning("Flute_N", string.Format("Flute count {0} is above recommended maximum {1} for this Tool Type and Material combination", cut.Flute_N, recommendedFluteRange.Item2)));
			}
			double num4 = (cut.Tool_Type.Corner_radius < 0.0) ? Math.Abs(cut.Tool_Type.Corner_radius) : (cut.Tool_Type.Corner_radius * cut.Diameter);
			if (!cut.Def.Corner_Rad)
			{
				if (cut.Corner_Rad == num4)
				{
					cut.Def.Corner_Rad = true;
				}
			}
			else
			{
				cut.Corner_Rad = num4;
				cut.Def.Corner_Rad = true;
			}
			if ((cut.Tool_Type.Corner_radius == 0.5 && cut.Tool_Type.Id == Enums.ToolTypes.IndexedBallMill) || cut.Tool_Type.Id == Enums.ToolTypes.SolidBallMill)
			{
				cut.Corner_Rad = num4;
				cut.Def.Corner_Rad = true;
			}
			if (Module1.RoundedEquals(cut.Corner_Rad, num4))
			{
				cut.Def.Corner_Rad = true;
			}
			if (!cut.Def.ToolAngle && !(cut.LeadAngle > 180.0 | cut.LeadAngle <= 0.0))
			{
				if (cut.LeadAngle == cut.Tool_Type.Leadangle)
				{
					cut.Def.ToolAngle = true;
				}
			}
			else
			{
				cut.LeadAngle = cut.Tool_Type.Leadangle;
				cut.Def.ToolAngle = true;
			}
			if (cut.Tool_Type.Subtype == Enums.ToolSubTypeNames.feedmill)
			{
				double num5 = MachFormulas.Calculate_drill_point_length(cut.Diameter, cut.LeadAngle);
				if (cut.Flute_Len > num5)
				{
					cut.Flute_Len = num5;
				}
			}
			if (!cut.Def.Stickout && cut.Stickout > 0.0)
			{
				if (cut.Stickout == ((cut.Tool_Type.Default_len != 0.0) ? ((cut.Tool_Type.Default_len < 0.0) ? Math.Abs(cut.Tool_Type.Default_len) : cut.Tool_Type.Default_len) : cut.Ideal_Len))
				{
					cut.Def.Stickout = true;
				}
			}
			else
			{
				cut.Stickout = ((cut.Tool_Type.Default_len != 0.0) ? ((cut.Tool_Type.Default_len < 0.0) ? Math.Abs(cut.Tool_Type.Default_len) : cut.Tool_Type.Default_len) : cut.Ideal_Len);
				cut.Def.Stickout = true;
			}
			if (!cut.Def.Flute_Len && cut.Flute_Len > 0.0)
			{
				if (cut.Flute_Len == ((cut.Tool_Type.Default_flute_len != 0.0) ? ((cut.Tool_Type.Default_flute_len < 0.0) ? Math.Abs(cut.Tool_Type.Default_flute_len) : cut.Tool_Type.Default_flute_len) : cut.Ideal_Flute_Len))
				{
					cut.Def.Flute_Len = true;
				}
			}
			else
			{
				cut.Flute_Len = ((cut.Tool_Type.Default_flute_len != 0.0) ? ((cut.Tool_Type.Default_flute_len < 0.0) ? Math.Abs(cut.Tool_Type.Default_flute_len) : cut.Tool_Type.Default_flute_len) : cut.Ideal_Flute_Len);
				if (cut.LeadAngle > 90.0)
				{
					cut.Flute_Len = Math.Min(cut.Flute_Len, cut.Diameter / 2.0 * 0.625 * Math.Tan((180.0 - cut.LeadAngle) * MachFormulas.PI()));
				}
				if (cut.Flute_Len > cut.Stickout)
				{
					cut.Flute_Len = cut.Stickout;
				}
				cut.Def.Flute_Len = true;
			}
			if (cut.Flute_Len > cut.Stickout)
			{
				cut.Flute_Len = cut.Stickout;
			}
			if (!(Math.Round(cut.Flute_Len, 3) > 0.0 & Math.Round(cut.Stickout, 3) <= 0.0))
			{
				if (Math.Round(cut.Flute_Len, 3) <= 0.0 & Math.Round(cut.Stickout, 3) >= 0.0)
				{
					cut.Flute_Len = cut.Stickout;
				}
			}
			else
			{
				cut.Stickout = cut.Flute_Len;
			}
			if (cut.Def.Shoulder_Len || (cut.Shoulder_Len <= 0.0 | cut.Flute_Len == cut.Shoulder_Len | cut.Flute_Len > cut.Shoulder_Len))
			{
				cut.Shoulder_Len = cut.Flute_Len;
				cut.Def.Shoulder_Len = true;
			}
			if (cut.Stickout < cut.Shoulder_Len)
			{
				cut.Shoulder_Len = cut.Stickout;
			}
			cut.TopFluteDiameter = MachFormulas.get_top_of_flute_diameter(cut);
			if ((cut.Def.Shoulder_Dia || cut.Shoulder_Dia <= 0.0) & cut.Flute_Len <= cut.Shoulder_Len)
			{
				cut.Shoulder_Dia = cut.TopFluteDiameter;
				cut.Def.Shoulder_Dia = true;
			}
			else if (cut.Flute_Len == cut.Shoulder_Len)
			{
				cut.Shoulder_Dia = cut.Shank_Dia;
				cut.Def.Shoulder_Dia = true;
			}
			else if (!(cut.Shank_Dia > cut.Diameter & cut.Shoulder_Dia == cut.Diameter))
			{
				if (cut.Shank_Dia < cut.Diameter & cut.Shoulder_Dia == cut.Shank_Dia)
				{
					cut.Def.Shoulder_Dia = true;
				}
			}
			else
			{
				cut.Def.Shoulder_Dia = true;
			}
			if (cut.Thread_Pitch <= 0.0)
			{
				cut.Thread_Pitch = 0.001;
				cut.Def.Thread_Pitch = true;
			}
			if (cut._WOC <= 0.0 || cut.Def.WOC)
			{
				cut.Def.WOC = true;
				cut._WOC = 0.0;
			}
			if (cut.DOC <= 0.0 || cut.Def.DOC)
			{
				cut.Def.DOC = true;
				cut.DOC = 0.0;
			}
			double num6 = MaterialDocAdjustmentV2.Calculate_Material_Flute_N_DOC_Adjustment_Factor(cut.Diameter, cut.Flute_N, cut.Material.Group, cut.Material.Hb);
			double num7 = MaterialDocAdjustmentV2.Calculate_Material_KP_DOC_Adjustment_Factor(cut.Material.Kp);
			if (cut.Flute_N < recommendedFluteRange.Item1 && num6 > 0.5)
			{
				num6 = 0.5;
			}
			if (cut.Tool_Type.Type == Enums.ToolTypeNames.chamfermill && cut.Tool_Type.Subtype != Enums.ToolSubTypeNames.vbit)
			{
				ChamferMillEngagementCalculator.ComputeIdealCut(cut, cut._WOC, cut.DOC, 1.0);
			}
			else if (cut.Tool_Type.Type == Enums.ToolTypeNames.threadmill)
			{
				ThreadMillEngagementCalculator.ComputeIdealCut(cut, cut._WOC, cut.DOC, 1.0);
			}
			else
			{
				EndMillEngagementCalculator.ComputeIdealCut(cut, cut._WOC, cut.DOC, 1.0);
			}
			if (!cut.Def.Helix && cut.Helix >= 0.0 && cut.Helix <= 60.0)
			{
				if (Module1.RoundedEquals(cut.Helix, cut.Tool_Type.Helix))
				{
					cut.Def.Helix = true;
				}
			}
			else
			{
				cut.Helix = cut.Tool_Type.Helix;
				cut.Def.Helix = true;
			}
			if (cut.Corner_Rad < 0.0)
			{
				cut.Corner_Rad = 0.0;
			}
			if (cut.Corner_Rad * 2.0 > cut.Diameter)
			{
				cut.Corner_Rad = cut.Diameter / 2.0;
			}
			if (cut.Circle_Dia < cut.Diameter & cut.Tool_Type.Type != Enums.ToolTypeNames.threadmill & cut.Circle_External == 0)
			{
				cut.Circle_Dia = cut.Diameter * 2.0;
			}
			if (cut.Tool_Type.Type == Enums.ToolTypeNames.threadmill & cut.Circle_External == 0 & cut.Circle_Dia < cut.Diameter)
			{
				cut.Circle_Dia = cut.Diameter;
			}
			if (cut.Circle_Dia < cut.Diameter * 0.25 & cut.Tool_Type.Type != Enums.ToolTypeNames.threadmill & cut.Circle_External == 2)
			{
				cut.Circle_Dia = cut.Diameter * 0.25;
			}
			cut.helix_factor = 1.0 + (Math.Sin(cut.Helix * MachFormulas.PI()) - Math.Sin(30.0 * MachFormulas.PI())) * 0.5;
			double num8 = 0.25 - (double)cut.Productivity / 32.0;
			cut.ProdFactor = (double)cut.Productivity / 8.0 + 0.5;
			double num9 = 1.0;
			double num10 = Deflection.deflection_complex(cut.Ideal_Len, cut.Ideal_Flute_Len, cut.Ideal_Flute_Len, cut.Diameter, false, cut.Flute_N, 90.0, cut.Diameter, cut.Diameter, cut.Diameter * 0.5, cut.Diameter * 10.0, cut.Tool_Material.Rigid);
			double num11 = Deflection.deflection_complex(cut.Stickout, cut.Flute_Len, cut.Shoulder_Len, cut.Shoulder_Dia, cut.Shoulder_Tapered, cut.Flute_N, cut.LeadAngle, cut.Diameter, cut.Shank_Dia, cut.Diameter * 0.5, cut.Diameter * 10.0, cut.Tool_Material.Rigid);
			if (num10 < num11)
			{
				cut.ProdFactor *= Math.Pow(num10 / num11, 2.0 * num8);
				num9 = Math.Pow(num10 / num11, 2.0 * num8);
			}
			Math.Cos(cut.LeadAngle * MachFormulas.PI());
			double flute_Len = cut.Flute_Len;
			double diameter = cut.Diameter;
			if (cut.DOC > cut.Flute_Len)
			{
				cut.DOC = cut.Flute_Len;
				cut.warning.Add(new FieldWarning("DOC", "Depth Of Cut is limited by the Flute Length"));
			}
			double num12 = num6 * num7;
			double num13 = cut.Ideal_WOC * cut.Ideal_DOC * num12;
			double num14 = num12 * num9 * cut.ProdFactor;
			double ideal_DOC = cut.Ideal_DOC;
			double ideal_WOC = cut.Ideal_WOC;
			cut.bigLoop = false;
			cut.big_loop_cross_override = 1.0;
			int num15 = 0;
			int num16 = 0;
			bool flag;
			do
			{
				cut.bigLoop = false;
				num15++;
				if (cut.Tool_Type.Type == Enums.ToolTypeNames.chamfermill && cut.Tool_Type.Subtype != Enums.ToolSubTypeNames.vbit)
				{
					ChamferMillEngagementCalculator.ComputeIdealCut(cut, (!cut.Def.WOC) ? cut._WOC : 0.0, cut.Def.DOC ? 0.0 : cut.DOC, cut.big_loop_cross_override * num14);
				}
				else if (cut.Tool_Type.Type == Enums.ToolTypeNames.threadmill)
				{
					ThreadMillEngagementCalculator.ComputeIdealCut(cut, cut.Def.WOC ? 0.0 : cut._WOC, cut.Def.DOC ? 0.0 : cut.DOC, cut.big_loop_cross_override * num14);
				}
				else
				{
					EndMillEngagementCalculator.ComputeIdealCut(cut, cut.Def.WOC ? 0.0 : cut._WOC, cut.Def.DOC ? 0.0 : cut.DOC, cut.big_loop_cross_override * num14);
				}
				double num17;
				if ((cut.Circle_Comp && cut.RampMilling) || cut.Tool_Type.Type == Enums.ToolTypeNames.threadmill)
				{
					if (cut.Circle_External == 1)
					{
						num17 = (Math.Pow(cut.Circle_Dia + 2.0 * cut._WOC, 2.0) - Math.Pow(cut.Circle_Dia, 2.0)) / (4.0 * (cut.Circle_Dia + cut.Diameter));
					}
					else
					{
						num17 = (Math.Pow(cut.Circle_Dia, 2.0) - Math.Pow(cut.Circle_Dia - 2.0 * cut._WOC, 2.0)) / (4.0 * (cut.Circle_Dia - cut.Diameter));
					}
				}
				else
				{
					num17 = cut._WOC;
				}
				if (cut.Stickout > 0.0)
				{
					cut.critical_RPM = MachFormulas.CalculateRotatingToolCriticalRPM(cut.Shank_Dia, cut.Stickout, (cut.Tool_Type.ShankMaterial == null) ? cut.Tool_Material.Rigid : cut.Tool_Type.ShankMaterial.Rigid, (cut.Tool_Type.ShankMaterial == null) ? cut.Tool_Material.Density : cut.Tool_Type.ShankMaterial.Density);
				}
				cut.Circle_Comp_Factor = 1.0;
				double diameter2 = MachFormulas.calculate_engagement_dia_min_at_doc(cut.Diameter, cut.LeadAngle, cut.DOC);
				cut.chip_radial_real_thinning_factor = MachFormulas.Calculate_Radial_Chip_Thinning(diameter2, num17);
				cut.chip_axial_real_thinning_factor = Calc_Mill.Calculate_Axial_Chip_Thinning(cut, cut.DOC);
				double num18 = cut.chip_radial_real_thinning_factor * Module1.X_Y_Delta(1.0, 15.0, 1.0, 2.0, cut.chip_axial_real_thinning_factor);
				if (num18 > 3.0)
				{
					num18 = 3.0;
				}
				if (!cut.HSM)
				{
					num18 = 1.0;
				}
				double x;
				if (cut.Tool_Type.Subtype == Enums.ToolSubTypeNames.feedmill)
				{
					x = cut.Diameter;
				}
				else
				{
					x = MachFormulas.calculate_engagement_dia_max_at_doc(cut.Diameter, cut.LeadAngle, cut.DOC);
				}
				double num19 = Module1.X_Y_Delta(cut.Ideal_Side_WOC, x, 1.0, cut.Tool_Type.Slot_sfm_factor, cut._WOC);
				double num20 = (cut.LeadAngle > 90.0) ? ((180.0 - cut.LeadAngle) / 90.0) : 1.0;
				cut.HSM_SFM_Factor = num18 * num19 * num20;
				if (cut.Tool_Type.Type == Enums.ToolTypeNames.threadmill)
				{
					if (cut.Circle_Dia == 0.0)
					{
						cut.Circle_Dia = cut.Diameter * 0.1;
					}
					if (cut.Circle_External == 0)
					{
						cut.Circle_Comp_Factor = 1.0 - cut.Diameter / cut.Circle_Dia;
					}
					else
					{
						cut.Circle_Comp_Factor = 1.0 + cut.Diameter / cut.Circle_Dia;
					}
					if (cut.Circle_Comp_Factor > 0.0)
					{
						num17 = cut._WOC / cut.Circle_Comp_Factor;
					}
					cut.Effective_Dia = cut.Diameter;
				}
				cut.tool_05_chipload = Module1.get_chipload(0.5, cut.Tool_Type.Type);
				double num21 = cut.Diameter;
				if (cut.Tool_Type.Type == Enums.ToolTypeNames.chamfermill && cut.Tool_Type.Subtype != Enums.ToolSubTypeNames.vbit)
				{
					num21 = MachFormulas.get_effective_dia_chamfer(cut.Diameter, cut.LeadAngle, cut.DOC, cut._WOC);
				}
				cut.tool_chipload = Module1.get_chipload(num21, cut.Tool_Type.Type);
				cut.tool_chipload *= Module1.X_Y_Delta(cut.Ideal_Side_WOC, num21, 1.0, cut.Tool_Type.Slot_ipt_factor, cut._WOC);
				if (cut.Effective_Dia <= 0.0)
				{
					cut.Effective_Dia = cut.Diameter;
				}
				cut.SetCustomSpeedsandFeeds();
				if (cut.CustomSFStatus > 0)
				{
					cut.chip_axial_real_thinning_factor = 1.0;
				}
				cut.Chip_Thinning_Factor = cut.chip_radial_real_thinning_factor * cut.chip_axial_real_thinning_factor;
				cut.Corner_Strength_Factor = MachFormulas.CornerStrength(cut.LeadAngle);
				double num22 = Module1.X_Y_Delta(0.0, 3.0, 1.375, 1.2, cut.Material.Kp) * Module1.X_Y_Delta(3.0, 1.0, 1.5, 1.0, cut.chip_radial_real_thinning_factor * cut.chip_axial_real_thinning_factor);
				if (num22 < 1.0)
				{
					num22 = 1.0;
				}
				if (num22 > 6.0)
				{
					num22 = 6.0;
				}
				if (cut.tool_load_feed_factor > num22)
				{
					cut.tool_load_feed_factor = num22;
				}
				if (cut.tool_load_feed_factor < 0.5)
				{
					cut.tool_load_feed_factor = 0.5;
				}
				if (!cut.Chip_Thinning)
				{
					cut.chip_real_thinning_factor = 1.0;
					cut.chip_radial_real_thinning_factor = 1.0;
					cut.chip_axial_real_thinning_factor = 1.0;
				}
				else
				{
					cut.chip_real_thinning_factor = cut.chip_radial_real_thinning_factor * cut.chip_axial_real_thinning_factor;
				}
				double num23 = 1.0;
				double num24 = 1.0;
				cut.Plunge_Ramp_Pitch = cut.DOC;
				double num25 = 1.0;
				if (cut.Circle_Comp)
				{
					if (!cut.RampMilling)
					{
						double num26 = cut.Diameter;
						if (cut.Circle_External == 0)
						{
							double num27 = cut.Diameter / cut.Circle_Dia;
							num26 = (cut.Circle_Dia - cut.Pilot_Hole) / 2.0;
							cut.Plunge_Ramp_Pitch = MachFormulas.get_helical_pitch(cut.Diameter, cut.Circle_Dia, cut.Ramp, false);
						}
						else if (cut.Circle_External == 1)
						{
							double num28 = cut.Diameter / cut.Circle_Dia;
							num26 = (cut.Pilot_Hole - cut.Circle_Dia) / 2.0;
							if (num26 <= 0.0)
							{
								num26 = 0.0001;
							}
							cut.Plunge_Ramp_Pitch = MachFormulas.get_helical_pitch(cut.Diameter, cut.Circle_Dia, cut.Ramp, true);
						}
						else if (cut.Circle_External == 2)
						{
							num26 = cut.Diameter;
							cut.Plunge_Ramp_Pitch = MachFormulas.get_linear_pitch(cut.Circle_Dia, cut.Ramp);
						}
						double plunge_Ramp_Pitch = cut.Plunge_Ramp_Pitch;
						double doc = cut.DOC;
						double num29 = MachFormulas.Calculate_Radial_Chip_Thinning(cut.Diameter, num26);
						double num30 = Calc_Mill.Calculate_Axial_Chip_Thinning(cut, Module1.Min(cut.Plunge_Ramp_Pitch, cut.DOC));
						if (cut.Chip_Thinning)
						{
							num23 = num29 * num30;
						}
						if (cut.HSM)
						{
							num24 = num29 * Module1.X_Y_Delta(1.0, 15.0, 1.0, 2.0, num30);
						}
						num24 *= Module1.X_Y_Delta(cut.Ideal_Side_WOC, MachFormulas.get_effective_dia_chamfer(cut.Diameter, cut.LeadAngle, cut.Plunge_Ramp_Pitch, num26), 1.0, cut.Tool_Type.Slot_sfm_factor, cut._WOC);
						num24 *= Module1.X_Y_Delta(0.0, 90.0, 1.0, 0.5, cut.Ramp);
						if (cut.Plunge_Ramp_Pitch > 0.0)
						{
							num25 = num13 / (Module1.Min(cut.Plunge_Ramp_Pitch, cut.DOC) * num26);
						}
						num25 *= Module1.X_Y_Delta(0.0, 90.0, 1.0, 1.0 / (double)(cut.Flute_N + 1), cut.Ramp);
						double num31 = 1.0 / cut.Material.Kp * 1.5;
						num31 *= Module1.X_Y_Delta(3.0, 1.0, 3.0, 1.0, num23);
						if (num31 < 1.0)
						{
							num31 = 1.0;
						}
						if (num31 > 1.5 * cut.ProdFactor)
						{
							num31 = 1.5 * cut.ProdFactor;
						}
						if (num25 > num31)
						{
							num25 = num31;
						}
						if (num25 < 0.5)
						{
						}
					}
					else
					{
						if (cut.Circle_External == 0)
						{
							cut.Circle_Comp_Factor = 1.0 - cut.Diameter / cut.Circle_Dia;
						}
						else
						{
							cut.Circle_Comp_Factor = 1.0 + cut.Diameter / cut.Circle_Dia;
						}
						if (cut.Circle_Comp_Factor > 0.0)
						{
							num17 = cut._WOC / cut.Circle_Comp_Factor;
						}
					}
				}
				else
				{
					num25 = cut.tool_load_feed_factor;
				}
				if (!(cut.Ramp > 45.0 & cut.Ramp <= 89.0 & cut.Circle_Comp))
				{
					if (!(cut.Ramp > 89.0 | !cut.Circle_Comp))
					{
						cut.Ramp_Factor = Module1.X_Y_Delta(0.0, 45.0, 1.0, 0.05, cut.Ramp);
					}
					else
					{
						cut.Ramp_Factor = 1.0;
					}
				}
				else
				{
					cut.Ramp_Factor = Module1.X_Y_Delta(45.0, 89.0, 0.05, 0.02, cut.Ramp);
				}
				cut.Ramp_Factor = 1.0;
				cut.ccf = ((cut.Tool_Type.Type == Enums.ToolTypeNames.threadmill) ? cut.Circle_Comp_Factor : ((!(cut.RampMilling & cut.Circle_Comp)) ? 1.0 : (cut.Circle_Comp_Factor * cut.Ramp_Factor)));
				cut.sync_RPM_FEED(false);
				bool use_Sticky_RPM = cut.Machine.Use_Sticky_RPM;
				cut.SFM = cut.Real_SFM;
				cut.IPT = cut.Real_IPT;
				double real_SFM = cut.Real_SFM;
				double real_IPT = cut.Real_IPT;
				double num32 = 1.0;
				double num33 = 1.0;
				int rpm2 = cut.RPM;
				double feed2 = cut.FEED;
				double num34 = 12.0 * cut.Real_SFM / cut.Effective_Dia / 3.14;
				int rpm3 = cut.RPM;
				double real_IPT2 = cut.Real_IPT;
				int flute_N = cut.Flute_N;
				double num35 = cut.Machine.Max_HP * cut.Machine.Warning_PC / 100.0;
				double num36 = cut.Machine.Max_Torque * cut.Machine.Warning_PC / 100.0;
				do
				{
					num16++;
					if (cut.SFM_Override != null)
					{
						num32 *= cut.SFM_Override.@override;
					}
					if (cut.Feed_Override != null)
					{
						num33 *= cut.Feed_Override.@override;
					}
					cut.Real_SFM = real_SFM * num32;
					cut.Real_IPT = real_IPT * num33;
					cut.RPM = Module1.StI(Math.Round(12.0 * cut.Real_SFM / cut.Effective_Dia / 3.14, 2));
					cut.FEED = Math.Round((double)cut.RPM * cut.Real_IPT * (double)cut.Flute_N, 4);
					cut.Gages.PlungeMRR = 0.0;
					double num37 = 0.0;
					int num38 = cut.RPM;
					if (!cut.RPM_Plunge_Lock)
					{
						num38 = Module1.StI(Math.Round(12.0 * cut.Ideal_SFM / cut.Effective_Dia / 3.14 * num24, 2));
						if (num38 > cut.RPM)
						{
							num38 = cut.RPM;
						}
					}
					if (!(cut.RampMilling & cut.Circle_Comp))
					{
						if (cut.Ramp > 0.0 & cut.Circle_Comp)
						{
							if (num38 > cut.RPM)
							{
								num38 = cut.RPM;
							}
							num37 = (double)num38 * cut.Ideal_IPT * (double)cut.Flute_N * cut.Ramp_Factor * cut.Feed_PC / 100.0 * num23;
							if (!(cut.Circle_External == 0 | cut.Circle_External == 1))
							{
								if (cut.Circle_External == 2)
								{
									cut.Gages.PlungeMRR = cut.Plunge_Ramp_Pitch * cut.Effective_Dia * num37;
								}
							}
							else
							{
								double num39 = 3.14 * Math.Pow(cut.Circle_Dia / 2.0, 2.0) - 3.14 * Math.Pow(cut.Pilot_Hole / 2.0, 2.0);
								cut.Gages.PlungeMRR = cut.Plunge_Ramp_Pitch * num39 * num37;
							}
							if (cut.Ramp > cut.Tool_Type.Max_ramp_angle)
							{
								cut.warning.Add(new FieldWarning("Ramp", "Warning: Ramp Angle is greater than recommended for this tool type."));
							}
						}
						else if (cut.Ramp == 0.0 | !cut.Circle_Comp)
						{
							if (!cut.RPM_Plunge_Lock)
							{
								num38 = Module1.StI(Module1.X_Y_Delta(0.0, cut.Effective_Dia, (double)cut.RPM, (double)cut.RPM / 2.0, cut._WOC));
							}
							num37 = (double)num38 * cut.Ideal_IPT * cut.Feed_PC / 100.0 * (double)cut.Flute_N * Module1.X_Y_Delta(0.0, cut.Effective_Dia, 1.0, 1.0 / (double)(cut.Flute_N + 1), cut._WOC);
							num37 /= Core.Calculate_CATF(cut.LeadAngle, 0.0, 0.0);
						}
					}
					else
					{
						num37 = (double)num38 * cut.Ideal_IPT * cut.Feed_PC / 100.0 * num33;
					}
					if (cut.Machine.Use_Sticky_RPM)
					{
						num38 = Module1.DT_Curve_RPM_Close_Point(cut.Machine, num38, false);
					}
					if (cut.RPM_Plunge <= 0 | cut.Def.RPM_Plunge | Math.Round(cut.RPM_Plunge, 0) == Math.Round(num38, 0))
					{
						cut.RPM_Plunge = num38;
						cut.Def.RPM_Plunge = true;
					}
					if (cut.FEED_Plunge <= 0.0 | cut.Def.FEED_Plunge | Math.Round(cut.FEED_Plunge, 0) == Math.Round(num37, 0))
					{
						if (num38 > 0)
						{
							cut.FEED_Plunge = num37 * ((double)cut.RPM_Plunge / (double)num38) * num25;
						}
						cut.Def.FEED_Plunge = true;
					}
					cut.Gages.MRR = cut.DOC * num17 * cut.FEED;
					if (!cut.Slotting)
					{
						cut.Gages.MRR = cut.DOC * num17 * cut.FEED;
					}
					else
					{
						cut.Gages.MRR = cut.DOC * (cut.Effective_Dia + cut.Diameter) / 2.0 * cut.FEED;
					}
					cut.Gages.Power = MachFormulas.get_MachiningHPower(cut.Gages.MRR, cut.Material.Kp, cut.Tool_Type.Type);
					cut.Gages.PlungePower = MachFormulas.get_MachiningHPower(cut.Gages.PlungeMRR, cut.Material.Kp, cut.Tool_Type.Type);
					cut.Gages.Torque = cut.Gages.Power * 63030.0 / (double)cut.RPM / 12.0;
					if (cut.Gages.Torque <= 0.0)
					{
						cut.Gages.Torque = 0.0;
					}
					cut.Gages.Tool_Force = cut.Gages.Torque / (cut.Effective_Dia / 2.0 / 12.0);
					if (cut.Gages.Tool_Force <= 0.0)
					{
						cut.Gages.Tool_Force = 0.0;
					}
					double f = cut.Gages.Tool_Force * Math.Sin(MachFormulas.Deg2Rad(cut.LeadAngle)) * Math.Cos(MachFormulas.Deg2Rad(cut.Helix));
					cut.Gages.Tool_Deflection = Deflection.deflection_complex(cut.Stickout, cut.Flute_Len, cut.Shoulder_Len, cut.Shoulder_Dia, cut.Shoulder_Tapered, cut.Flute_N, cut.LeadAngle, cut.Diameter, cut.Shank_Dia, cut.DOC, f, (cut.Tool_Type.ShankMaterial == null) ? cut.Tool_Material.Rigid : cut.Tool_Type.ShankMaterial.Rigid);
					double val = MachFormulas.CalculateShaftMaxTorque(cut.Shank_Dia, cut.Tool_Material.Yeld);
					double val2 = MachFormulas.CalculateShaftMaxTorque(cut.Shoulder_Dia, cut.Tool_Material.Yeld);
					double val3 = Math.Min(val, val2);
					double val4 = MachFormulas.CalculateShaftMaxTorque((cut.Diameter + cut.Effective_Dia) / 2.0 * cut.Tool_Type.Flute_factor, cut.Tool_Material.Yeld);
					cut.Gages.Tool_Max_Torque = Math.Min(val3, val4) / 12.0 * 0.5 / 13.0;
					cut.Gages.Tool_Max_Deflection = cut.Tool_Material.Dev_max / ((cut.Diameter < cut.Shank_Dia) ? cut.Diameter : cut.Shank_Dia) * cut.Stickout / 2.0;
					cut.Chip_Thickness = cut.Real_IPT / cut.Chip_Thinning_Factor / cut.Circle_Comp_Factor;
				}
				while (!(!(flag = Calc_Mill_Overrides.Calculate(cut, preset_SPEEDS)) | cut.bigLoop | num16 > 10));
			}
			while (num15 <= 10 && flag);
			if (cut.Real_SFM > 0.0 & cut.Chip_Thickness > 0.0)
			{
				double num40;
				if (MachFormulas.Calculate_eng_angle(cut.Effective_Dia, cut._WOC) > 0.0)
				{
					num40 = 360.0 / MachFormulas.Calculate_eng_angle(cut.Effective_Dia, cut._WOC);
				}
				else
				{
					num40 = 100000.0;
				}
				double num41 = num40 * 1.86 * Math.Pow(10.0, 6.0) * Math.Pow(cut.Real_SFM, -1.92) * Math.Pow(cut.Chip_Thickness, -0.78);
				double num42 = 3.72 * Math.Pow(10.0, 6.0) * Math.Pow(cut.Ideal_SFM * 0.8, -1.92) * Math.Pow(cut.Ideal_IPT, -0.78);
				if (num42 <= 0.0001)
				{
					num42 = 0.0001;
				}
				if (num42 > 0.0)
				{
					cut.Gages.Tool_Life_PC = num41 / num42 * 100.0;
				}
			}
			cut.Gages.Tool_Deflection_PC = Math.Round(cut.Gages.Tool_Deflection / cut.Gages.Tool_Max_Deflection * 100.0);
			cut.Effective_Dia_m = cut.Diameter_m;
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x000A8BD0 File Offset: 0x000A6DD0
		internal static double Calculate_Effective_SFM_Diameter(GInterface3 Cut, double DOC)
		{
			double result;
			if (DOC < Cut.Corner_Rad)
			{
				result = Cut.Diameter - 2.0 * Cut.Corner_Rad + 2.0 * Math.Sqrt(Math.Pow(Cut.Corner_Rad, 2.0) - Math.Pow(Cut.Corner_Rad - DOC, 2.0));
			}
			else if (DOC > Cut.Corner_Rad && Cut.LeadAngle > 0.0 && Cut.LeadAngle < 90.0)
			{
				if (Cut.Tool_Type.Subtype == Enums.ToolSubTypeNames.feedmill)
				{
					result = Cut.Diameter - Math.Tan((90.0 - Cut.LeadAngle) * MachFormulas.PI()) * (Cut.Flute_Len - DOC) * 2.0;
				}
				else
				{
					result = Cut.Diameter + Math.Tan((90.0 - Cut.LeadAngle) * MachFormulas.PI()) * DOC * 2.0;
				}
			}
			else
			{
				result = Cut.Diameter;
			}
			return result;
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x000A8CF4 File Offset: 0x000A6EF4
		internal static double Calculate_Axial_Chip_Thinning(GInterface3 Cut, double DOC)
		{
			double num;
			if (DOC < Cut.Corner_Rad)
			{
				num = 1.0 / Math.Sqrt(1.0 - Math.Pow(1.0 - DOC / Cut.Corner_Rad, 2.0));
			}
			else if ((DOC > Cut.Corner_Rad & Cut.LeadAngle > 0.0) && Cut.LeadAngle < 90.0)
			{
				num = 1.0 / Math.Sin(Cut.LeadAngle * MachFormulas.PI());
				if (num == 0.0)
				{
					num = 1.0;
				}
			}
			else
			{
				num = 1.0;
			}
			if (num == 0.0)
			{
				num = 1.0;
			}
			if (num > 10.0)
			{
				num = 10.0;
			}
			return num;
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x000A8DEC File Offset: 0x000A6FEC
		static Calc_Mill()
		{
			LicenseManager.Validate(typeof(Calc_Mill));
		}
	}
}
