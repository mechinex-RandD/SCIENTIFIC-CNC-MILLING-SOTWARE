using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using HSMAdvisorDatabase.MainDataBase;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor
{
	// Token: 0x0200014C RID: 332
	[LicenseProvider(typeof(Class41))]
	internal static class TLIB_Actions
	{
		// Token: 0x06000EE6 RID: 3814 RVA: 0x00099DE0 File Offset: 0x00097FE0
		public static double Get_Custom_SFM(Enums.ToolTypes ToolType_id, int Material_id, string brand_name, string series_name, string insert_name)
		{
			new DataTable();
			double num = TLIB_Actions.Get_SFM_By_Material_ID(ToolType_id, Material_id, brand_name, series_name, insert_name);
			if (num > 0.0)
			{
				return num;
			}
			return TLIB_Actions.Get_Group_SFM_By_Material_ID(ToolType_id, Material_id, brand_name, series_name, insert_name);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00099E20 File Offset: 0x00098020
		public static double Get_SFM_By_Material_ID(Enums.ToolTypes ToolType_id, int Material_id, string brand_name, string series_name, string insert_name)
		{
			TLIB_Actions.<>c__DisplayClass1_0 CS$<>8__locals1 = new TLIB_Actions.<>c__DisplayClass1_0();
			CS$<>8__locals1.toolTypes_0 = ToolType_id;
			CS$<>8__locals1.string_0 = brand_name;
			CS$<>8__locals1.string_1 = series_name;
			CS$<>8__locals1.string_2 = insert_name;
			CS$<>8__locals1.int_0 = Material_id;
			CustomSFM customSFM = GlobalVariables.TL.db.CustomSFM.FirstOrDefault(new Func<CustomSFM, bool>(CS$<>8__locals1.method_0));
			double result = -1.0;
			if (customSFM != null)
			{
				result = customSFM.SFM;
			}
			return result;
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00099E9C File Offset: 0x0009809C
		public static double Get_Group_SFM_By_Material_ID(Enums.ToolTypes ToolType_id, int Material_id, string brand_name, string series_name, string insert_name)
		{
			new DataTable();
			double result = -1.0;
			Material materialParent = GlobalVariables.MainDB.GetMaterialParent(GlobalVariables.MainDB.GetMaterial(Material_id));
			if (materialParent != null && materialParent.Id > 0)
			{
				result = TLIB_Actions.Get_SFM_By_Material_ID(ToolType_id, materialParent.Id, brand_name, series_name, insert_name);
			}
			return result;
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00099EF4 File Offset: 0x000980F4
		public static double Get_Group_IPT_By_Material_ID(Enums.ToolTypes ToolType_id, int Material_id, string brand_name, string series_name, string insert_name, double dia)
		{
			new DataTable();
			double result = -1.0;
			Material materialParent = GlobalVariables.MainDB.GetMaterialParent(GlobalVariables.MainDB.GetMaterial(Material_id));
			if (materialParent != null && materialParent.Id > 0)
			{
				result = TLIB_Actions.Get_IPT_By_Material_ID(ToolType_id, materialParent.Id, brand_name, series_name, insert_name, dia);
			}
			return result;
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00099F50 File Offset: 0x00098150
		public static List<int> Get_Custom_SF_Material_IDs(IEnumerable<CustomSFM> sfms, Enums.ToolTypes ToolType_id, string brand_name, string series_name, string insert_name)
		{
			TLIB_Actions.<>c__DisplayClass4_0 CS$<>8__locals1 = new TLIB_Actions.<>c__DisplayClass4_0();
			CS$<>8__locals1.toolTypes_0 = ToolType_id;
			CS$<>8__locals1.string_0 = brand_name;
			CS$<>8__locals1.string_1 = series_name;
			CS$<>8__locals1.string_2 = insert_name;
			List<int> result;
			try
			{
				result = sfms.Where(new Func<CustomSFM, bool>(CS$<>8__locals1.method_0)).Select(new Func<CustomSFM, int>(TLIB_Actions.<>c.<>c_0.method_0)).Distinct<int>().ToList<int>();
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00099FE4 File Offset: 0x000981E4
		public static double Get_IPT_By_Material_ID(Enums.ToolTypes ToolType_id, int Material_id, string brand_name, string series_name, string insert_name, double dia)
		{
			TLIB_Actions.<>c__DisplayClass5_0 CS$<>8__locals1 = new TLIB_Actions.<>c__DisplayClass5_0();
			CS$<>8__locals1.toolTypes_0 = ToolType_id;
			CS$<>8__locals1.string_0 = brand_name;
			CS$<>8__locals1.string_1 = series_name;
			CS$<>8__locals1.string_2 = insert_name;
			CS$<>8__locals1.int_0 = Material_id;
			CustomSFM customSFM = GlobalVariables.TL.db.CustomSFM.FirstOrDefault(new Func<CustomSFM, bool>(CS$<>8__locals1.method_0));
			double result = -1.0;
			if (customSFM != null)
			{
				result = TLIB_Actions.smethod_0(customSFM, CS$<>8__locals1.toolTypes_0, CS$<>8__locals1.int_0, CS$<>8__locals1.string_0, CS$<>8__locals1.string_1, CS$<>8__locals1.string_2, dia);
			}
			return result;
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0009A084 File Offset: 0x00098284
		private static double smethod_0(CustomSFM customSFM_0, Enums.ToolTypes toolTypes_0, int int_0, string string_0, string string_1, string string_2, double double_0)
		{
			TLIB_Actions.<>c__DisplayClass6_0 CS$<>8__locals1 = new TLIB_Actions.<>c__DisplayClass6_0();
			CS$<>8__locals1.double_0 = double_0;
			CustomIPT customIPT = customSFM_0.CustomIPTs.OrderBy(new Func<CustomIPT, double>(TLIB_Actions.<>c.<>c_0.method_1)).FirstOrDefault(new Func<CustomIPT, bool>(CS$<>8__locals1.method_0));
			CustomIPT customIPT2 = customSFM_0.CustomIPTs.OrderByDescending(new Func<CustomIPT, double>(TLIB_Actions.<>c.<>c_0.method_2)).FirstOrDefault(new Func<CustomIPT, bool>(CS$<>8__locals1.method_1));
			if (!(customIPT != null & customIPT2 != null))
			{
				return -1.0;
			}
			return Module1.X_Y_Delta(customIPT.Dia, customIPT2.Dia, customIPT.Ipt, customIPT2.Ipt, CS$<>8__locals1.double_0);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0009A15C File Offset: 0x0009835C
		static TLIB_Actions()
		{
			LicenseManager.Validate(typeof(TLIB_Actions));
		}
	}
}
