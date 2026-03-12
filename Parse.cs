using System;
using System.Globalization;

namespace HSMAdvisorDatabase
{
	// Token: 0x02000009 RID: 9
	public static class Parse
	{
		// Token: 0x0600001A RID: 26 RVA: 0x000026DB File Offset: 0x000008DB
		public static bool ToBoolean(string val)
		{
			return !string.IsNullOrEmpty(val) && !(val == "0") && !(val.ToLower() == "false");
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002708 File Offset: 0x00000908
		public static double ToDouble(string val, double defaultValue = 0.0)
		{
			double result = defaultValue;
			double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000272C File Offset: 0x0000092C
		public static int ToInteger(string val, int defaultValue = 0)
		{
			int result = defaultValue;
			int.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
			return result;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000274F File Offset: 0x0000094F
		public static string ToString(double val)
		{
			return val.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000275D File Offset: 0x0000095D
		public static string ToString(int val)
		{
			return val.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000276B File Offset: 0x0000096B
		public static string ToString(bool val)
		{
			if (!val)
			{
				return "0";
			}
			return "1";
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000277C File Offset: 0x0000097C
		public static T StringToEnum<T>(string val, T defaultValue) where T : struct
		{
			T result;
			if (Enum.TryParse<T>(val, true, out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002798 File Offset: 0x00000998
		public static T StringToEnum<T>(string val) where T : struct
		{
			T result;
			if (Enum.TryParse<T>(val, true, out result))
			{
				return result;
			}
			return default(T);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000027BB File Offset: 0x000009BB
		public static T IntToEnum<T>(int val, T defaultValue) where T : struct
		{
			if (Enum.IsDefined(typeof(T), val))
			{
				return (T)((object)Enum.ToObject(typeof(T), val));
			}
			return defaultValue;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000027EC File Offset: 0x000009EC
		public static T IntToEnum<T>(int val) where T : struct
		{
			if (Enum.IsDefined(typeof(T), val))
			{
				return (T)((object)Enum.ToObject(typeof(T), val));
			}
			return default(T);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000282F File Offset: 0x00000A2F
		public static int EnumToInt(Enum val)
		{
			return Convert.ToInt32(val);
		}
	}
}
