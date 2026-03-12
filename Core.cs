using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using HSMAdvisor.Analytics;
using HSMAdvisor.Logging;
using HSMAdvisor.Logging.Outputs;
using HSMAdvisorDatabase;
using HSMAdvisorDatabase.MachineDataBase;
using HSMAdvisorDatabase.MainDataBase;
using HSMAdvisorDatabase.SettingsDataBase;
using HSMAdvisorDatabase.ToolDataBase;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace HSMAdvisor
{
	// Token: 0x020000A4 RID: 164
	[LicenseProvider(typeof(Class41))]
	public static class Core
	{
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00004D8D File Offset: 0x00002F8D
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x00004D94 File Offset: 0x00002F94
		public static Tool_Library_ ToolLibrary
		{
			get
			{
				return Core._ToolLibrary;
			}
			set
			{
				Core._ToolLibrary = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00004D9C File Offset: 0x00002F9C
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x00004DA3 File Offset: 0x00002FA3
		public static MachineLibrary_ MachineLibrary
		{
			get
			{
				return Core._MachineLibrary;
			}
			set
			{
				Core._MachineLibrary = value;
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00033868 File Offset: 0x00031A68
		public static void init(string relativePluginPath = "")
		{
			if (Core.isInit)
			{
				return;
			}
			Core.isInit = true;
			Core.InitializeLogging();
			Module1.main(relativePluginPath);
			Core.DataPath = GlobalVariables.UserPath;
			Core.ToolLibrary = GlobalVariables.TL;
			Core.MachineLibrary = GlobalVariables.ML;
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.UnhandledException += Core.MYExnHandler;
			Application.ThreadException += Core.MYThreadHandler;
			currentDomain.ProcessExit += Core.<>c.<>c_0.method_0;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00004DAB File Offset: 0x00002FAB
		private static void smethod_0()
		{
			AnalyticsHelper.CommitTracking();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000338F8 File Offset: 0x00031AF8
		private static void InitializeLogging()
		{
			if (Log.IsInitialized)
			{
				return;
			}
			try
			{
				GlobalVariables.UserPath = Module1.AddEndSlash(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), GlobalVariables.AppdataFolder));
				Logger logger = new Logger();
				logger.MinimumLevel = LogLevel.Info;
				string logDirectory = Path.Combine(GlobalVariables.UserPath, "logs");
				logger.AddOutput(new FileLogOutput(logDirectory, 10, 5));
				logger.AddOutput(new EventBusLogOutput());
				if (GlobalVariables.Tracker != null)
				{
					logger.AddOutput(new AnalyticsLogOutput(GlobalVariables.Tracker));
					AnalyticsHelper.Initialize(GlobalVariables.Tracker);
				}
				Log.Instance = logger;
				Log.Info("HSMAdvisor logging system initialized");
			}
			catch (Exception ex)
			{
				Core.LogException(ex, true, true);
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00004DB2 File Offset: 0x00002FB2
		private static void MYExnHandler(object sender, UnhandledExceptionEventArgs e)
		{
			Core.LogException(e.ExceptionObject as Exception, true, true);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00004DC6 File Offset: 0x00002FC6
		private static void MYThreadHandler(object sender, ThreadExceptionEventArgs e)
		{
			Core.LogException(e.Exception, true, true);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000339B4 File Offset: 0x00031BB4
		public static void LogException(Exception ex, bool showError = false, bool showStackTrace = true)
		{
			try
			{
				Log.Error("Application exception occurred", ex);
			}
			catch
			{
			}
			if (showError)
			{
				Interaction.MsgBox(ex.Message + "\r\n" + ((!showStackTrace) ? "" : ex.StackTrace), MsgBoxStyle.Critical, "Application Error");
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00033A14 File Offset: 0x00031C14
		public static void LogError(string message, bool showError = false)
		{
			Log.Error(message, null);
			if (showError)
			{
				Interaction.MsgBox(message, MsgBoxStyle.Critical, "Application Error");
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00004DD5 File Offset: 0x00002FD5
		public static bool isLicense()
		{
			return !(GlobalVariables.HSMA_Licence.License_Level == License_Level_.EMPTY | GlobalVariables.HSMA_Licence.License_Level == License_Level_.Trial_Expired | GlobalVariables.HSMA_Licence.License_Level == License_Level_.Full_Floating_Busy);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00004E05 File Offset: 0x00003005
		public static License_Level_ GetLicenseLevel()
		{
			return GlobalVariables.HSMA_Licence.License_Level;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00004E11 File Offset: 0x00003011
		public static int GetTrialDaysNowCounter()
		{
			return GlobalVariables.HSMA_Licence.TrialDaysNow;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00004E1D File Offset: 0x0000301D
		public static int GetTrialDaysLeftCounter()
		{
			return GlobalVariables.HSMA_Licence.TrialDaysLeft;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00004E29 File Offset: 0x00003029
		public static string GetComputerID()
		{
			return GlobalVariables.HSMA_Licence.HID;
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00033A3C File Offset: 0x00031C3C
		public static void ShowLicenseDialog()
		{
			Core.init("");
			new LoginForm
			{
				Lic = GlobalVariables.HSMA_Licence
			}.ShowDialog();
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00033A6C File Offset: 0x00031C6C
		public static string ShowEditMachineDatabaseDialog(string Machine_id = "")
		{
			Core.init("");
			FRM_MachineDefinition frm_MachineDefinition = new FRM_MachineDefinition();
			frm_MachineDefinition.Machine_Id = Machine_id;
			frm_MachineDefinition.ShowDialog();
			if (frm_MachineDefinition.DialogResult == DialogResult.OK)
			{
				return frm_MachineDefinition.Machine_Id;
			}
			return "";
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00004E35 File Offset: 0x00003035
		public static void populate_material_list(ComboBox cmb, int id)
		{
			Module1.CMB_POP_W_Material_List(cmb, id, true, false, Core.GetRecentMaterialsTable(), "", null, null);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00033AB4 File Offset: 0x00031CB4
		public static Calculation ShowSelectToolCutFromDatabaseDialog(Form parent, Calculation Cut, string title, string library = "", string tool_id = null, string Cut_id = null, bool CAMOnly = false, string CAMToolpathName1 = "", string CAMToolpathName2 = "")
		{
			Core.init("");
			SelectTool_DLG selectTool_DLG = new SelectTool_DLG();
			selectTool_DLG.Title = title;
			selectTool_DLG.Library_Name = ((!string.IsNullOrEmpty(library)) ? library : GlobalVariables.AppSettings.Settings.Active_library);
			selectTool_DLG.Tool_ID = tool_id;
			selectTool_DLG.Cut_ID = Cut_id;
			if (CAMOnly)
			{
				selectTool_DLG.Control_ToolDB_Manager1.SelectedFilterTreeNode0 = Control_ToolDB_Manager.SelectedFilterTreeNodes.CAM;
				selectTool_DLG.Control_ToolDB_Manager1.SelectedFilterTreeNode1 = CAMToolpathName1;
				selectTool_DLG.Control_ToolDB_Manager1.SelectedFilterTreeNode2 = CAMToolpathName2;
			}
			else
			{
				selectTool_DLG.Control_ToolDB_Manager1.SelectedFilterTreeNode0 = Control_ToolDB_Manager.SelectedFilterTreeNodes.Tool;
			}
			selectTool_DLG.ShowDialog(parent);
			if (selectTool_DLG.DialogResult != DialogResult.OK)
			{
				return null;
			}
			Cut.Tool.isNew = true;
			Cut.Cut.isNew = true;
			if (selectTool_DLG.Tool_ID != null)
			{
				Cut.SetTool(GlobalVariables.TL.GetTool(selectTool_DLG.Tool_ID));
				Cut.Cut = null;
			}
			if (selectTool_DLG.Cut_ID != null)
			{
				Cut cut = GlobalVariables.TL.GetCut(selectTool_DLG.Cut_ID);
				Cut.SetTool(GlobalVariables.TL.GetTool(cut.Tool_guid));
				Cut.SetCut(cut, !GlobalVariables.AppSettings.Settings.Keep_machine_id);
			}
			if (selectTool_DLG.Tool_ID == null & selectTool_DLG.Cut_ID == null)
			{
				return null;
			}
			return Cut.Copy();
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00033C0C File Offset: 0x00031E0C
		public static Calculation smethod_1(Calculation cut = null, bool returnButton = true, string prompt = "")
		{
			Calculation result = null;
			Core.init("");
			HSMA_Window hsma_Window = new HSMA_Window();
			hsma_Window.Cut = cut;
			hsma_Window.DDEPanel_visible = returnButton;
			hsma_Window.DDEPanel_Prompt = prompt;
			hsma_Window.ShowDialog();
			if (hsma_Window.DialogResult == DialogResult.OK)
			{
				result = hsma_Window.Cut;
			}
			return result;
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00004E4C File Offset: 0x0000304C
		public static Calculation ShowHSMAdvisorDialogSplash(Calculation cut = null, bool returnButton = true, string prompt = "")
		{
			Core.<>c__DisplayClass29_0 CS$<>8__locals1 = new Core.<>c__DisplayClass29_0();
			CS$<>8__locals1.calculation_0 = cut;
			CS$<>8__locals1.bool_0 = returnButton;
			CS$<>8__locals1.string_0 = prompt;
			CS$<>8__locals1.calculation_1 = null;
			Core.RunBlockingActionWithSplashScreen(new Action(CS$<>8__locals1.method_0));
			return CS$<>8__locals1.calculation_1;
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00004E85 File Offset: 0x00003085
		public static void initWithSplash()
		{
			Core.initWithSplash("");
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00033C64 File Offset: 0x00031E64
		public static void initWithSplash(string relativePluginPath)
		{
			Core.<>c__DisplayClass31_0 CS$<>8__locals1 = new Core.<>c__DisplayClass31_0();
			CS$<>8__locals1.string_0 = relativePluginPath;
			if (Core.isInit)
			{
				return;
			}
			Core.RunBlockingActionWithSplashScreen(new Action(CS$<>8__locals1.method_0));
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00033C9C File Offset: 0x00031E9C
		private static void RunBlockingActionWithSplashScreen(Action action)
		{
			Core.<>c__DisplayClass32_0 CS$<>8__locals1 = new Core.<>c__DisplayClass32_0();
			CS$<>8__locals1.action_0 = action;
			Core.InitializeLogging();
			GlobalVariables.SplashScreen = new SplashScreen1();
			try
			{
				Task task = Callbacks.StartSTATask(new Action(CS$<>8__locals1.method_0));
				GlobalVariables.SplashScreen.ShowDialog();
				task.Wait();
			}
			catch (Exception ex)
			{
				Core.LogException(ex, true, false);
				throw;
			}
			finally
			{
				if (GlobalVariables.SplashScreen != null)
				{
					GlobalVariables.SplashScreen.CloseForm();
				}
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00033D24 File Offset: 0x00031F24
		public static string ShowAddToolToDatabaseDialog(Calculation cut)
		{
			Tool tool = GlobalVariables.TL.ShowCreateToolDialog(cut);
			if (tool != null)
			{
				return tool.Guid;
			}
			return null;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00004E91 File Offset: 0x00003091
		public static bool ShowEditToolInDatabaseDialog(string Tool_ID)
		{
			return GlobalVariables.TL.ShowEditToolDialog(Tool_ID) != null;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00004EA1 File Offset: 0x000030A1
		public static string ShowAddCutToDatabaseDialog(Calculation cut)
		{
			if (GlobalVariables.TL.ShowCreateCutDialog(cut) == null)
			{
				return null;
			}
			return cut.Cut.Guid;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00004EBD File Offset: 0x000030BD
		public static bool ShowEditCutInDatabaseDialog(string Cut_GUID)
		{
			return GlobalVariables.TL.ShowEditCutDialog(Cut_GUID) != null;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00004ECD File Offset: 0x000030CD
		public static List<Machine> GetMachineList()
		{
			Core.init("");
			return GlobalVariables.ML.MachineList;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00004EE3 File Offset: 0x000030E3
		public static List<ExpMaterial> GetMaterialsList()
		{
			Core.init("");
			return GlobalVariables.MainDB.Materials.Select(new Func<Material, ExpMaterial>(Core.<>c.<>c_0.method_1)).ToList<ExpMaterial>();
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00004F22 File Offset: 0x00003122
		public static List<RecentMaterials> GetRecentMaterialsTable()
		{
			Core.init("");
			return GlobalVariables.AppSettings.RecentMaterials;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00033D4C File Offset: 0x00031F4C
		public static List<ExpMaterial> FindMaterial(string name)
		{
			Core.<>c__DisplayClass40_0 CS$<>8__locals1 = new Core.<>c__DisplayClass40_0();
			CS$<>8__locals1.string_0 = name;
			return Core.GetMaterialsList().Where(new Func<ExpMaterial, bool>(CS$<>8__locals1.method_0)).ToList<ExpMaterial>();
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00004F38 File Offset: 0x00003138
		public static List<Tool> FindTools(Func<Tool, bool> where)
		{
			return GlobalVariables.TL.db.Tools.Where(where).ToList<Tool>();
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00004F54 File Offset: 0x00003154
		public static List<GuidNamePair> ToolsToDropDownItems(List<Tool> tools)
		{
			return tools.Select(new Func<Tool, GuidNamePair>(Core.<>c.<>c_0.method_2)).ToList<GuidNamePair>();
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00004F80 File Offset: 0x00003180
		public static List<IdNamePair> GetToolTypes()
		{
			return GlobalVariables.MainDB.ToolTypesDropDown(null, false).Select(new Func<ToolType, IdNamePair>(Core.<>c.<>c_0.method_3)).ToList<IdNamePair>();
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00004FB7 File Offset: 0x000031B7
		public static List<IdNamePair> GetToolMaterials()
		{
			return GlobalVariables.MainDB.ToolMaterials.Select(new Func<ToolMaterial, IdNamePair>(Core.<>c.<>c_0.method_4)).ToList<IdNamePair>();
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00004FEC File Offset: 0x000031EC
		public static List<IdNamePair> GetToolCoatings()
		{
			return GlobalVariables.MainDB.ToolCoatings.Select(new Func<ToolCoating, IdNamePair>(Core.<>c.<>c_0.method_5)).ToList<IdNamePair>();
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00033D84 File Offset: 0x00031F84
		public static DataSet smethod_2(string stri, [Optional] ref Exception err)
		{
			DataSet dataSet = new DataSet();
			try
			{
				dataSet.ReadXml(new XmlTextReader(new StringReader(stri)));
			}
			catch (Exception ex)
			{
				err = ex;
				Log.Warning("Failed to parse XML string to DataSet", ex);
			}
			return dataSet;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00033DD4 File Offset: 0x00031FD4
		public static string smethod_3(DataSet DS)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (StringWriter stringWriter = new StringWriter(stringBuilder))
				{
					DS.WriteXml(stringWriter, XmlWriteMode.WriteSchema);
					return stringBuilder.ToString();
				}
			}
			catch (Exception ex)
			{
				Log.Warning("Failed to convert DataSet to XML string", ex);
			}
			return "";
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00005021 File Offset: 0x00003221
		public static string Translate(string key, string[] Replacements = null)
		{
			return LanguageModule.Lang(key, Replacements);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00033E48 File Offset: 0x00032048
		public static double Calculate_CRTF(double Diameter, double WOC)
		{
			double num;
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
			else
			{
				num = 1.0;
			}
			return num;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00033EFC File Offset: 0x000320FC
		public static double Calculate_CATF(double LeadAngle, double CornerRad, double DOC)
		{
			double num;
			if (DOC < CornerRad)
			{
				num = 1.0 / Math.Sqrt(1.0 - Math.Pow(1.0 - DOC / CornerRad, 2.0));
				if (num == 0.0)
				{
					num = 1.0;
				}
				if (num > 10.0)
				{
					num = 10.0;
				}
			}
			else if (DOC >= CornerRad & LeadAngle > 0.0)
			{
				num = 1.0 / Math.Sin(LeadAngle * MachFormulas.PI());
				if (num == 0.0)
				{
					num = 1.0;
				}
			}
			else
			{
				num = 1.0;
			}
			return num;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00033FD8 File Offset: 0x000321D8
		public static bool in_str(string text, string search, string divider)
		{
			string text2 = "";
			int i = 1;
			int num = Strings.Len(text);
			while (i <= num)
			{
				if (!((Strings.Mid(text, i, 1) ?? "") == (divider ?? "")))
				{
					text2 += Strings.Mid(text, i, 1);
				}
				else
				{
					if ((text2 ?? "") == (search ?? ""))
					{
						return true;
					}
					text2 = "";
				}
				i++;
			}
			return (text2 ?? "") == (search ?? "");
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00034084 File Offset: 0x00032284
		public static void set_item(ref DataTable DataT, int row, string column, object value)
		{
			if (DataT == null)
			{
				Log.Warning(string.Format("DataTable not found at row {0}, column {1}", row, column), null);
				return;
			}
			if (!DataT.Columns.Contains(column))
			{
				DataT.Columns.Add(column, value.GetType());
			}
			if (row < 0 | DataT.Rows.Count <= row)
			{
				DataT.Rows.Add(Array.Empty<object>());
				row = DataT.Rows.Count - 1;
			}
			DataT.Rows[row][column] = value;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00034120 File Offset: 0x00032320
		public static void set_item_opt(bool check, ref DataTable DataT, int row, string column, object value)
		{
			if (!check)
			{
				return;
			}
			if (DataT != null)
			{
				if (!DataT.Columns.Contains(column))
				{
					DataT.Columns.Add(column, value.GetType());
				}
				if (row < 0 | DataT.Rows.Count <= row)
				{
					DataT.Rows.Add(Array.Empty<object>());
					row = DataT.Rows.Count - 1;
				}
				DataT.Rows[row][column] = value;
				return;
			}
			Log.Warning(string.Format("DataTable not found at row {0}, column {1}", row, column), null);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x000341C4 File Offset: 0x000323C4
		public static string frmt(object value, int N = -1, bool SmartRound = false)
		{
			double num = 0.0;
			if (value is string)
			{
				value = Strings.Replace(Conversions.ToString(value), ",", ".", 1, -1, CompareMethod.Binary);
				num = Module1.StD(value, -1);
			}
			else if (!(value is bool))
			{
				if (double.TryParse(Conversions.ToString(value), out num))
				{
					if (double.IsNaN(num))
					{
						num = 0.0;
					}
				}
				else
				{
					num = 0.0;
				}
			}
			else
			{
				num = (double)Module1.bool_to_Int(Conversions.ToBoolean(value));
			}
			if (N > 0 && SmartRound)
			{
				int num2 = 0;
				if (num >= 1.0 && SmartRound)
				{
					num2 = 1;
				}
				if (num < 1.0)
				{
					num2 = 2;
				}
				if (num < 0.1)
				{
					num2 = 3;
				}
				if (num < 0.01)
				{
					num2 = 4;
				}
				if (num < 0.001)
				{
					num2 = 5;
				}
				if (num < 0.0001)
				{
					num2 = 6;
				}
				if (num < 1E-05)
				{
					num2 = 7;
				}
				if (num < 1E-06)
				{
					num2 = 8;
				}
				if (num < 1E-07)
				{
					num2 = 9;
				}
				if (num < 1E-08)
				{
					num2 = 10;
				}
				if (num2 < N)
				{
					N = num2;
				}
			}
			string text;
			if (N <= 0)
			{
				text = "";
			}
			else
			{
				text = ".";
			}
			string text2;
			if (N >= 0)
			{
				text += Strings.StrDup(N, "0");
				text2 = Strings.Replace(Strings.Format(Math.Round(num, N), "#0" + text), ",", ".", 1, -1, CompareMethod.Binary);
			}
			else
			{
				text2 = Strings.LTrim(Strings.Replace(Conversion.Str(num), ",", ".", 1, -1, CompareMethod.Binary));
				if (Strings.Mid(text2, 1, 1) == ".")
				{
					text2 = "0" + text2;
				}
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "0";
			}
			return text2;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x000343D4 File Offset: 0x000325D4
		public static string ShowSelectMachineDialog()
		{
			List<Machine> machineList = Core.GetMachineList();
			return DialogsModule.Select_CMB_DLG("Select Current Machine", "Select Machine", machineList.ToDataTable<Machine>(), "id", "name", "", ComboBoxStyle.DropDownList);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00034410 File Offset: 0x00032610
		public static ExpMaterial ShowSelectMaterialDialog()
		{
			Core.<>c__DisplayClass56_0 CS$<>8__locals1 = new Core.<>c__DisplayClass56_0();
			List<ExpMaterial> materialsList = Core.GetMaterialsList();
			CS$<>8__locals1.int_0 = DialogsModule.Select_Material_DLG("Select workpiece material", "Material", materialsList.ToDataTable<ExpMaterial>(), "id", "name", 0, ComboBoxStyle.DropDownList);
			return materialsList.FirstOrDefault(new Func<ExpMaterial, bool>(CS$<>8__locals1.method_0));
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00034468 File Offset: 0x00032668
		public static string NotNullString(object val)
		{
			if (val != null && !(val is DBNull))
			{
				return val.ToString();
			}
			return "";
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0003448C File Offset: 0x0003268C
		static Core()
		{
			LicenseManager.Validate(typeof(Core));
		}

		// Token: 0x040004B7 RID: 1207
		public static bool isInit;

		// Token: 0x040004B8 RID: 1208
		private static bool is_Verified;

		// Token: 0x040004B9 RID: 1209
		private static Tool_Library_ _ToolLibrary;

		// Token: 0x040004BA RID: 1210
		private static MachineLibrary_ _MachineLibrary;

		// Token: 0x040004BB RID: 1211
		public static string DataPath;

		// Token: 0x020000A5 RID: 165
		[LicenseProvider(typeof(Class41))]
		public sealed class Tables
		{
			// Token: 0x06000804 RID: 2052 RVA: 0x0000E29C File Offset: 0x0000C49C
			private Tables()
			{
			}

			// Token: 0x06000805 RID: 2053 RVA: 0x000344AC File Offset: 0x000326AC
			static Tables()
			{
				LicenseManager.Validate(typeof(Core.Tables));
			}

			// Token: 0x040004BC RID: 1212
			public const string ToolMaterials = "skv_fswizard_tool_material";

			// Token: 0x040004BD RID: 1213
			public const string ToolTypes = "skv_fswizard_tool_type";

			// Token: 0x040004BE RID: 1214
			public const string Coatings = "skv_fswizard_tool_coating";

			// Token: 0x040004BF RID: 1215
			public const string Materials = "skv_fswizard_material";

			// Token: 0x040004C0 RID: 1216
			public const string Chipload = "skv_fswizard_chipload";

			// Token: 0x040004C1 RID: 1217
			public const string Key = "skv_fswizard_key";
		}
	}
}
