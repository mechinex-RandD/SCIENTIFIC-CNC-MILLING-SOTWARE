using System;
using System.ComponentModel;

namespace HSMAdvisor.Modules.Calculators
{
	// Token: 0x020001A7 RID: 423
	[LicenseProvider(typeof(Class41))]
	internal static class GumminessModel
	{
		// Token: 0x06001344 RID: 4932 RVA: 0x000A208C File Offset: 0x000A028C
		public static double GetGumminessFactor(double group, double hb)
		{
			hb = Math.Max(0.0, hb);
			double num;
			if (!GumminessModel.Near(group, 30.0))
			{
				if (!GumminessModel.Near(group, 30.1))
				{
					if (!GumminessModel.Near(group, 30.2))
					{
						if (GumminessModel.Near(group, 16.0))
						{
							num = 0.7;
						}
						else if (!GumminessModel.Near(group, 16.1))
						{
							if (!GumminessModel.Near(group, 18.0))
							{
								if (!GumminessModel.Near(group, 18.1))
								{
									if (!GumminessModel.Near(group, 18.2))
									{
										if (!GumminessModel.Near(group, 13.0))
										{
											if (!GumminessModel.Near(group, 1.0))
											{
												if (!GumminessModel.Near(group, 2.0))
												{
													if (!GumminessModel.Near(group, 3.0))
													{
														if (!GumminessModel.Near(group, 3.1))
														{
															if (!GumminessModel.Near(group, 3.2))
															{
																if (!GumminessModel.Near(group, 3.5))
																{
																	if (!GumminessModel.Near(group, 4.0))
																	{
																		if (GumminessModel.Near(group, 4.1))
																		{
																			num = 0.35;
																		}
																		else if (!GumminessModel.Near(group, 5.0))
																		{
																			if (!GumminessModel.Near(group, 5.1))
																			{
																				if (!GumminessModel.Near(group, 6.0))
																				{
																					if (!GumminessModel.Near(group, 7.0))
																					{
																						if (!GumminessModel.Near(group, 7.1))
																						{
																							if (!GumminessModel.Near(group, 7.2))
																							{
																								if (GumminessModel.Near(group, 8.0))
																								{
																									num = 0.65;
																								}
																								else if (!GumminessModel.Near(group, 9.0))
																								{
																									if (!GumminessModel.Near(group, 10.0))
																									{
																										if (GumminessModel.Near(group, 20.0))
																										{
																											num = 0.65;
																										}
																										else if (GumminessModel.Near(group, 21.0))
																										{
																											num = 0.6;
																										}
																										else if (!GumminessModel.Near(group, 22.0))
																										{
																											if (GumminessModel.Near(group, 22.1))
																											{
																												num = 0.55;
																											}
																											else if (GumminessModel.Near(group, 22.2))
																											{
																												num = 0.55;
																											}
																											else
																											{
																												num = GumminessModel.GumminessFromHardnessFallback(hb);
																											}
																										}
																										else
																										{
																											num = 0.6;
																										}
																									}
																									else
																									{
																										num = 0.9;
																									}
																								}
																								else
																								{
																									num = 0.8;
																								}
																							}
																							else
																							{
																								num = 0.25;
																							}
																						}
																						else
																						{
																							num = 0.3;
																						}
																					}
																					else
																					{
																						num = 0.25;
																					}
																				}
																				else
																				{
																					num = 0.3;
																				}
																			}
																			else
																			{
																				num = 0.4;
																			}
																		}
																		else
																		{
																			num = 0.4;
																		}
																	}
																	else
																	{
																		num = 0.45;
																	}
																}
																else
																{
																	num = 0.55;
																}
															}
															else
															{
																num = 0.55;
															}
														}
														else
														{
															num = 0.55;
														}
													}
													else
													{
														num = 0.6;
													}
												}
												else
												{
													num = 0.4;
												}
											}
											else
											{
												num = 0.7;
											}
										}
										else
										{
											num = 0.2;
										}
									}
									else
									{
										num = 0.55;
									}
								}
								else
								{
									num = 0.7;
								}
							}
							else
							{
								num = 0.8;
							}
						}
						else
						{
							num = 0.75;
						}
					}
					else
					{
						num = 0.65;
					}
				}
				else
				{
					num = 0.75;
				}
			}
			else
			{
				num = 0.95;
			}
			if (hb > 0.0 && group < 30.0)
			{
				double t = GumminessModel.Clamp01((hb - 100.0) / 400.0);
				double num2 = GumminessModel.Lerp(0.08, -0.08, t);
				num = GumminessModel.Clamp01(num + num2);
			}
			return GumminessModel.Clamp01(num);
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x000A2540 File Offset: 0x000A0740
		public static double GetFlutePenalty(int flutes, double gumminess)
		{
			flutes = Math.Max(1, flutes);
			gumminess = GumminessModel.Clamp01(gumminess);
			double y = 0.5 + 1.5 * gumminess;
			return GumminessModel.Clamp(Math.Pow(4.0 / (double)flutes, y), 0.35, 1.75);
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x00008EEA File Offset: 0x000070EA
		public static bool Near(double a, double b, double eps)
		{
			return Math.Abs(a - b) < eps;
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00008EF7 File Offset: 0x000070F7
		public static bool Near(double a, double b)
		{
			return GumminessModel.Near(a, b, 0.0001);
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x000A25A0 File Offset: 0x000A07A0
		public static double GumminessFromHardnessFallback(double hb)
		{
			if (hb <= 0.0)
			{
				return 0.7;
			}
			if (hb < 150.0)
			{
				return 0.75;
			}
			if (hb < 250.0)
			{
				return 0.55;
			}
			if (hb < 350.0)
			{
				return 0.4;
			}
			if (hb < 450.0)
			{
				return 0.3;
			}
			return 0.25;
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x000A2624 File Offset: 0x000A0824
		public static double Clamp01(double x)
		{
			if (x < 0.0)
			{
				return 0.0;
			}
			if (x > 1.0)
			{
				return 1.0;
			}
			return x;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x000A2660 File Offset: 0x000A0860
		public static double Clamp(double x, double lo, double hi)
		{
			if (x < lo)
			{
				return lo;
			}
			if (x > hi)
			{
				return hi;
			}
			return x;
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00008F09 File Offset: 0x00007109
		public static double Lerp(double a, double b, double t)
		{
			return a + (b - a) * t;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x000A267C File Offset: 0x000A087C
		static GumminessModel()
		{
			LicenseManager.Validate(typeof(GumminessModel));
		}
	}
}
