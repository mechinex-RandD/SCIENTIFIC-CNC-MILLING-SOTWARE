using System;
using System.ComponentModel;

namespace HSMAdvisor
{
	// Token: 0x0200009D RID: 157
	[LicenseProvider(typeof(Class41))]
	internal class Deflection
	{
		// Token: 0x060007A6 RID: 1958 RVA: 0x00032B3C File Offset: 0x00030D3C
		internal static double deflection_complex(double len, double flute, double shoulder, double shoulderdia, bool shouldertapered, int flute_n, double flute_angle, double dia, double shank_dia, double doc, double F, double double_0)
		{
			double num = (dia + flute * Math.Tan((90.0 - flute_angle) * MachFormulas.PI()) * 2.0 + dia) / 2.0;
			double x = (((!shouldertapered || shoulderdia >= shank_dia) ? shoulderdia : shank_dia) + shoulderdia) / 2.0;
			double num2 = shoulder - flute;
			double l = len - shoulder;
			double m = F * (num2 + flute);
			double m2 = F * flute;
			double i = 3.14 * Math.Pow(num * 0.8, 4.0) / 64.0;
			double i2 = 3.14 * Math.Pow(x, 4.0) / 64.0;
			double i3 = 3.14 * Math.Pow(shank_dia, 4.0) / 64.0;
			double e = double_0 * 1000.0;
			double num3 = Deflection.def_Vp(F, l, e, i3);
			double num4 = Deflection.def_Vm(m, l, e, i3);
			double num5 = Deflection.def_Vw(F, flute, doc, e, i);
			double num6 = Deflection.def_Op(F, l, e, i3) * (num2 + flute);
			double num7 = Deflection.def_Om(m, l, e, i3) * (num2 + flute);
			double num8 = Deflection.def_Vp(F, num2, e, i2);
			double num9 = Deflection.def_Vm(m2, num2, e, i2);
			double num10 = Deflection.def_Op(F, num2, e, i2) * flute;
			double num11 = Deflection.def_Om(m2, num2, e, i2) * flute;
			return num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00032CF4 File Offset: 0x00030EF4
		internal static double deflection_turn(double Stickout, double Width, double Height, double flute_angle, double f, double modulusOfElasticity_ksi)
		{
			double num = modulusOfElasticity_ksi * 1000.0;
			double num2 = 0.08333333333333333 * Width * Math.Pow(Height, 3.0);
			return f * Math.Pow(Stickout, 3.0) / (3.0 * num * num2);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00032D50 File Offset: 0x00030F50
		internal static double def_Vw(double P, double L, double L1, double E, double I)
		{
			double num = P / L1;
			double x = L - L1;
			return num * (3.0 * Math.Pow(L, 4.0) - 4.0 * Math.Pow(x, 3.0) * L + Math.Pow(x, 4.0)) / (24.0 * E * I);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00032DBC File Offset: 0x00030FBC
		internal static double def_Ow(double P, double L, double L1, double E, double I)
		{
			double num = P / L1;
			double x = L - L1;
			return num * (Math.Pow(L, 3.0) - Math.Pow(x, 3.0)) / (6.0 * E * I);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00004CE9 File Offset: 0x00002EE9
		internal static double def_Vp(double P, double L, double E, double I)
		{
			return P * Math.Pow(L, 3.0) / (3.0 * E * I);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00004D0A File Offset: 0x00002F0A
		internal static double def_Op(double P, double L, double E, double I)
		{
			return P * Math.Pow(L, 2.0) / (2.0 * E * I);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00004D2B File Offset: 0x00002F2B
		internal static double def_Om(double M, double L, double E, double I)
		{
			return M * L / (E * I);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00004D0A File Offset: 0x00002F0A
		internal static double def_Vm(double M, double L, double E, double I)
		{
			return M * Math.Pow(L, 2.0) / (2.0 * E * I);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00032E04 File Offset: 0x00031004
		static Deflection()
		{
			LicenseManager.Validate(typeof(Deflection));
		}
	}
}
