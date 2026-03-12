using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using HSMAdvisor.My.Resources;
using HSMAdvisor.Properties;
using HSMAdvisorDatabase;
using HSMAdvisorDatabase.MachineDataBase;
using HSMAdvisorDatabase.MainDataBase;
using HSMAdvisorDatabase.SettingsDataBase;
using HSMAdvisorDatabase.ToolDataBase;
using HSMAdvisorPlugin;
using License;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using Piwik.Tracker;

namespace HSMAdvisor
{
	// Token: 0x02000131 RID: 305
	[LicenseProvider(typeof(Class41))]
	internal static class Module1
	{
		// Token: 0x06000DEA RID: 3562 RVA: 0x000916CC File Offset: 0x0008F8CC
		internal static void main(string relativePluginPath = "")
		{
			GlobalVariables.EXEPath = Module1.AddEndSlash(Uri.UnescapeDataString(new FileInfo(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath).DirectoryName));
			GlobalVariables.UserPath = Module1.AddEndSlash(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), GlobalVariables.AppdataFolder));
			GlobalVariables.CommonAppDataPath = Module1.AddEndSlash(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), GlobalVariables.AppdataFolder));
			if (GlobalVariables.SplashScreen == null)
			{
				GlobalVariables.SplashScreen = new SplashScreen1();
			}
			GlobalVariables.SplashScreen.LoadLog("Initializing...");
			if (HSMAdvisor.Properties.Settings.Default.CallUpgrade)
			{
				HSMAdvisor.Properties.Settings.Default.Upgrade();
				HSMAdvisor.Properties.Settings.Default.CallUpgrade = false;
				HSMAdvisor.Properties.Settings.Default.Save();
			}
			if (GlobalVariables.MainDB == null)
			{
				Licence_.isDevelop = (Status.HardwareID == "####-####-####-####-####");
				GlobalVariables.MainDB = new HSMAdvisorDatabase.MainDataBase.DataBase();
				Module1.DS_Key = new DataSet();
				Module1.DS_integration = new DataSet();
				Module1.DS_threads = new DataSet();
				Module1.DS_material_db = new DataSet();
				if (Log.IsInitialized)
				{
					Log.Info("EXEPath: " + GlobalVariables.EXEPath);
				}
				if (Log.IsInitialized)
				{
					Log.Info("UserPath: " + GlobalVariables.UserPath);
				}
				if (!(File.Exists(Path.Combine(GlobalVariables.EXEPath, "material_db.xml")) & Status.HardwareID == "####-####-####-####-####"))
				{
					Module1.DS_material_db = DT_WRAPPER.DataSetReadXML(Resources.material_db);
				}
				else
				{
					GlobalVariables.SplashScreen.LoadLog("Loading Materials...");
					Module1.DS_material_db = DT_WRAPPER.smethod_0(Path.Combine(GlobalVariables.EXEPath, "material_db.xml"));
				}
				GlobalVariables.SplashScreen.LoadLogAppend("OK");
				GlobalVariables.SplashScreen.LoadLog("Loading Threads...");
				Module1.init_threads();
				GlobalVariables.SplashScreen.LoadLogAppend("OK");
				GlobalVariables.SplashScreen.LoadLog("Copy Default Files...");
				Module1.Copy_Default_Files();
				GlobalVariables.SplashScreen.LoadLogAppend("OK");
				GlobalVariables.SplashScreen.LoadLog("Loading Settings...");
				Module1.load_settings();
				GlobalVariables.SplashScreen.LoadLogAppend("OK");
				AppDomain.CurrentDomain.AssemblyResolve += Module1.CurrentDomain_AssemblyResolve;
				GlobalVariables.SplashScreen.LoadLog("Loading Plugins...");
				try
				{
					PluginsReader.OnError = new Action<string, Exception>(Module1.<>c.<>c_0.method_0);
					GlobalVariables.Plugins = PluginsReader.ReadPlugins(Path.Combine(GlobalVariables.EXEPath, "plugins"));
					GlobalVariables.SplashScreen.LoadLogAppend(GlobalVariables.Plugins.Count.ToString());
				}
				catch (Exception ex)
				{
					Core.LogException(ex, false, true);
					GlobalVariables.SplashScreen.LoadLogAppend("error");
					GlobalVariables.Plugins = new List<HSMAdvisorPluginInterface>();
				}
				LanguageModule.SetGlobalLanguageDictionary(LanguageModule.Languages_Load(GlobalVariables.AppSettings.Settings.Language, true));
				GlobalVariables.SplashScreen.LoadLog("Loading Main Database...");
				if (File.Exists(Path.Combine(GlobalVariables.EXEPath, "main_db.xml")) & Status.HardwareID == "####-####-####-####-####")
				{
					GlobalVariables.MainDB = HSMAdvisorDatabase.MainDataBase.DataBase.FromXML(File.ReadAllText(Path.Combine(GlobalVariables.EXEPath, "main_db.xml")));
				}
				else
				{
					GlobalVariables.MainDB = HSMAdvisorDatabase.MainDataBase.DataBase.FromXML(Resources.main_DB);
				}
				GlobalVariables.MainDB.TranslateCollections(LanguageModule.GetLanguageIdNameDictionary());
				GlobalVariables.SplashScreen.LoadLogAppend("OK");
				Module1.load_libraries();
				GlobalVariables.SplashScreen.LoadLog("DEBUG is ON!");
				GlobalVariables.SplashScreen.LoadLog("Reading License...");
				GlobalVariables.HSMA_Licence.PName = "HSMAdvisor";
				GlobalVariables.HSMA_Licence.Read();
				GlobalVariables.TIA_Licence.Product = "_TIAdvisor";
				GlobalVariables.TIA_Licence.PName = "Tool Inventory Advisor";
				GlobalVariables.TIA_Licence.License_Level = License_Level_.Full;
				GlobalVariables.SplashScreen.LoadLogAppend("OK");
				GlobalVariables.SplashScreen.LoadLog("Error reporting...");
				GlobalVariables.Tracker.SetUserId(Status.GetHardwareID(true, true, false, false));
				GlobalVariables.Tracker.SetCustomVariable(1, "Version", Licence_.Version(), Scopes.Visit);
				GlobalVariables.Tracker.SetCustomVariable(2, "User", GlobalVariables.HSMA_Licence.U_First_Name + " " + GlobalVariables.HSMA_Licence.U_Last_Name, Scopes.Visit);
				GlobalVariables.Tracker.SetResolution(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
				GlobalVariables.SplashScreen.LoadLogAppend("OK");
				return;
			}
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x00091B54 File Offset: 0x0008FD54
		private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs e)
		{
			Assembly result;
			try
			{
				Module1.<>c__DisplayClass11_0 CS$<>8__locals1 = new Module1.<>c__DisplayClass11_0();
				CS$<>8__locals1.string_0 = new AssemblyName(e.Name).Name;
				Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(new Func<Assembly, bool>(CS$<>8__locals1.method_0));
				if (!(assembly != null))
				{
					if (!(CS$<>8__locals1.string_0 == "HSMAdvisorCore") && !(CS$<>8__locals1.string_0 == "HSMAdvisor"))
					{
						if (!CS$<>8__locals1.string_0.EndsWith(".resources") && !CS$<>8__locals1.string_0.EndsWith(".resources.dll") && !CS$<>8__locals1.string_0.EndsWith(".XmlSerializers"))
						{
							string text = Path.Combine(GlobalVariables.EXEPath, CS$<>8__locals1.string_0 + ".dll");
							if (!File.Exists(text))
							{
								string text2 = Path.Combine(GlobalVariables.EXEPath, "plugins", CS$<>8__locals1.string_0 + ".dll");
								if (File.Exists(text2))
								{
									if (Log.IsInitialized)
									{
										Log.Debug("Assembly resolver loading '" + text2 + "'");
									}
									result = Assembly.LoadFrom(text2);
								}
								else
								{
									result = null;
								}
							}
							else
							{
								if (Log.IsInitialized)
								{
									Log.Debug("Assembly resolver loading '" + text + "'");
								}
								result = Assembly.LoadFrom(text);
							}
						}
						else
						{
							result = null;
						}
					}
					else
					{
						result = null;
					}
				}
				else
				{
					result = assembly;
				}
			}
			catch (Exception ex)
			{
				Core.LogException(ex, false, true);
				result = null;
			}
			return result;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x00091CFC File Offset: 0x0008FEFC
		public static string AddEndSlash(string path)
		{
			if (!path.EndsWith("\\"))
			{
				path += "\\";
			}
			return path;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x00091D24 File Offset: 0x0008FF24
		private static void init_threads()
		{
			Module1.DS_threads = DT_WRAPPER.DataSetReadXML(Resources.threads_xml);
			int num = 0;
			int i = 0;
			int num2 = Module1.DS_threads.Tables["thread"].Rows.Count - 1;
			while (i <= num2)
			{
				double num3 = Module1.StD(Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "allowance"), -1);
				double num4 = Module1.StD(Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "major_dia"), -1);
				double num5 = Module1.StD(Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "pitch_dia"), -1);
				DataTable dataTable = Module1.DS_threads.Tables["thread"];
				if (Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "form") == "ISO")
				{
					num = 1;
				}
				double num6;
				if (num == 1)
				{
					num6 = Module1.StD(Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "pitch"), -1);
				}
				else
				{
					num6 = 1.0 / Module1.StD(Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "pitch"), -1);
				}
				double num7 = Module1.StD(Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "major_dia_max"), -1);
				double num8 = Module1.StD(Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "pitch_dia_max"), -1);
				if (string.IsNullOrEmpty(Module1.Get_Item(Module1.DS_threads.Tables["thread"], i, "allowance")))
				{
					if (num4 > 0.0 & num7 > 0.0)
					{
						num3 = num4 - num7;
						DataTable dataTable2 = Module1.DS_threads.Tables["thread"];
						Core.set_item(ref dataTable2, i, "allowance", Core.frmt(num3, -1, false));
					}
				}
				else
				{
					if (num4 == 0.0)
					{
						num4 = num3 + num7;
						DataTable dataTable3 = Module1.DS_threads.Tables["thread"];
						Core.set_item(ref dataTable3, i, "major_dia", Core.frmt(num4, -1, false));
					}
					if (num5 == 0.0)
					{
						num5 = num3 + num8;
						DataTable dataTable4 = Module1.DS_threads.Tables["thread"];
						Core.set_item(ref dataTable4, i, "pitch_dia", Core.frmt(num5, -1, false));
					}
				}
				double num9 = num4 - 1.082532 * num6;
				DataTable dataTable5 = Module1.DS_threads.Tables["thread"];
				Core.set_item(ref dataTable5, i, "minor_dia_max", Core.frmt(num9, -1, false));
				double num10 = num4;
				if (num == 1)
				{
					num10 = Math.Round(num10, 1);
				}
				else if (num10 >= 0.1)
				{
					if (num10 >= 0.5)
					{
						if (num10 < 1.0)
						{
							num10 = Math.Round(num10, 3);
						}
						else
						{
							num10 = Math.Round(num10, 3);
						}
					}
					else
					{
						num10 = Math.Round(num10, 3);
					}
				}
				else
				{
					num10 = Math.Round(num10, 4);
				}
				i++;
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x000920F4 File Offset: 0x000902F4
		private static bool Copy_Default_Files()
		{
			bool result;
			try
			{
				Directory.CreateDirectory(GlobalVariables.UserPath);
				Directory.CreateDirectory(GlobalVariables.UserPath + GlobalVariables.BackupFolder);
				string str = "key.xml";
				if (File.Exists(GlobalVariables.CommonAppDataPath + str))
				{
					try
					{
						File.Copy(GlobalVariables.CommonAppDataPath + str, GlobalVariables.UserPath + str, true);
						File.Delete(GlobalVariables.CommonAppDataPath + str);
					}
					catch (Exception ex)
					{
						Core.LogException(ex, false, true);
					}
				}
				string str2 = "settings_v2.xml";
				if (!File.Exists(GlobalVariables.UserPath + str2))
				{
					File.WriteAllText(GlobalVariables.UserPath + str2, Resources.default_settings);
				}
				str2 = "machines.xml";
				if (!File.Exists(GlobalVariables.UserPath + str2))
				{
					File.WriteAllText(GlobalVariables.UserPath + str2, Resources.default_machines);
				}
				str = "default_user_tool_lib.tooldb2.xml";
				str2 = "user_tool_lib.tooldb2.xml";
				string str3 = "user_tool_lib.tooldb.xml";
				if (File.Exists(GlobalVariables.EXEPath + str) & !File.Exists(GlobalVariables.UserPath + str2) & !File.Exists(GlobalVariables.UserPath + str3))
				{
					File.Copy(GlobalVariables.EXEPath + str, GlobalVariables.UserPath + str2);
				}
				str = "languages\\";
				str2 = "languages\\";
				if (Directory.Exists(GlobalVariables.EXEPath + str))
				{
					FileSystemHelpers.CopyContents(GlobalVariables.EXEPath + str, GlobalVariables.UserPath + str2, (GlobalVariables.AppSettings.Settings.Version ?? "") != (Licence_.Version() ?? ""));
				}
				str = "CSVImportMappings\\";
				str2 = "CSVImportMappings\\";
				if (Directory.Exists(GlobalVariables.EXEPath + str))
				{
					FileSystemHelpers.CopyContents(GlobalVariables.EXEPath + str, GlobalVariables.UserPath + str2, (GlobalVariables.AppSettings.Settings.Version ?? "") != (Licence_.Version() ?? ""));
				}
				result = true;
			}
			catch (Exception ex2)
			{
				Core.LogException(ex2, false, true);
				result = false;
			}
			return result;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00092374 File Offset: 0x00090574
		public static void Delete_Default_Files(string filen = "")
		{
			try
			{
				string text = "settings_v2.xml";
				if (File.Exists(GlobalVariables.UserPath + text) & ((filen ?? "") == (text ?? "") | string.IsNullOrEmpty(filen)))
				{
					File.Delete(GlobalVariables.UserPath + text);
				}
				text = "machines.xml";
				if (File.Exists(GlobalVariables.UserPath + text) & ((filen ?? "") == (text ?? "") | string.IsNullOrEmpty(filen)))
				{
					File.Delete(GlobalVariables.UserPath + text);
				}
				text = "key.xml";
				if (File.Exists(GlobalVariables.UserPath + text) & ((filen ?? "") == (text ?? "") | string.IsNullOrEmpty(filen)))
				{
					File.Delete(GlobalVariables.UserPath + text);
				}
			}
			catch (Exception ex)
			{
				Log.Warning("Failed to delete default file", ex);
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00092494 File Offset: 0x00090694
		public static bool load_settings()
		{
			bool result;
			try
			{
				if (File.Exists(GlobalVariables.UserPath + "settings_v2.xml"))
				{
					GlobalVariables.AppSettings = Serializer.FromXML<HSMAdvisorDatabase.SettingsDataBase.DataBase>(File.ReadAllText(GlobalVariables.UserPath + "settings_v2.xml"), true);
					GlobalVariables.AppSettings.Settings.MyCut_ML_Path = Core.NotNullString(GlobalVariables.AppSettings.Settings.MyCut_ML_Path).Replace("{APP_DATA}", Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
					GlobalVariables.AppSettings.Settings.MyCut_DB_Path = Core.NotNullString(GlobalVariables.AppSettings.Settings.MyCut_DB_Path).Replace("{APP_DATA}", Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
					if (string.IsNullOrEmpty(GlobalVariables.AppSettings.Settings.MyCut_ML_Path))
					{
						GlobalVariables.AppSettings.Settings.MyCut_ML_Path = GlobalVariables.UserPath + "machines.xml";
					}
					if (string.IsNullOrEmpty(GlobalVariables.AppSettings.Settings.MyCut_DB_Path) && File.Exists(GlobalVariables.UserPath + "user_tool_lib.tooldb.xml"))
					{
						GlobalVariables.AppSettings.Settings.MyCut_DB_Path = GlobalVariables.UserPath + "user_tool_lib.tooldb.xml";
					}
					if (string.IsNullOrEmpty(GlobalVariables.AppSettings.Settings.MyCut_DB_Path))
					{
						GlobalVariables.AppSettings.Settings.MyCut_DB_Path = GlobalVariables.UserPath + "user_tool_lib.tooldb2.xml";
					}
					result = true;
				}
				else
				{
					GlobalVariables.SplashScreen.CloseForm();
					Interaction.MsgBox("File settings_v2.xml not found\r\nPlease make sure HSMAdvisor has read/write access rights to " + GlobalVariables.UserPath + "\r\n", MsgBoxStyle.Critical, "Fatal Error");
					Module1.EmergencyExit();
					result = false;
				}
			}
			catch (Exception)
			{
				Module1.Delete_Default_Files("settings_v2.xml");
				Module1.EmergencyExit();
				result = false;
			}
			return result;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00092664 File Offset: 0x00090864
		public static void EmergencyExit()
		{
			GlobalVariables.e_exit = true;
			Application.Exit();
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0009267C File Offset: 0x0009087C
		public static Control GetCtrlByName(ref Control parent, string name)
		{
			using (IEnumerator enumerator = parent.Controls.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control = (Control)obj;
					if ((control.Name ?? "") == (name ?? ""))
					{
						return control;
					}
					if (control.HasChildren)
					{
						Control control2 = control;
						Control ctrlByName = Module1.GetCtrlByName(ref control2, name);
						if (ctrlByName != null)
						{
							return ctrlByName;
						}
					}
				}
				goto IL_8A;
			}
			Control result;
			return result;
			IL_8A:
			return null;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x00092724 File Offset: 0x00090924
		public static List<object> GetFormChildren(Control parent, ComponentCollection Components = null)
		{
			List<object> list = new List<object>();
			foreach (object obj in parent.Controls)
			{
				Control control = (Control)obj;
				list.Add(control);
				if (control.HasChildren)
				{
					list.AddRange(Module1.GetFormChildren(control, null));
				}
			}
			if (Components != null)
			{
				foreach (object obj2 in Components)
				{
					list.Add(obj2);
					if (obj2 is ContextMenuStrip)
					{
						ContextMenuStrip contextMenuStrip = obj2 as ContextMenuStrip;
						int i = 0;
						int num = contextMenuStrip.Items.Count - 1;
						while (i <= num)
						{
							list.Add(contextMenuStrip.Items[i]);
							if (contextMenuStrip.Items[i] is ToolStripDropDownItem)
							{
								foreach (object obj3 in ((ToolStripDropDownItem)contextMenuStrip.Items[i]).DropDownItems)
								{
									ToolStripMenuItem item = (ToolStripMenuItem)obj3;
									list.Add(item);
								}
							}
							i++;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x000072C7 File Offset: 0x000054C7
		public static bool RoundedEquals(double val1, double val2)
		{
			return (Core.frmt(val1, 3, true) ?? "") == (Core.frmt(val2, 3, true) ?? "");
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x000928B0 File Offset: 0x00090AB0
		public static void Load_Cut_From_Settings(ref Calculation cut)
		{
			cut.SetTool(GlobalVariables.AppSettings.Tool);
			cut.SetCut(GlobalVariables.AppSettings.Cut, true);
			if (GlobalVariables.TL.GetTool(cut.Tool.Guid) == null)
			{
				cut.Tool.isNew = true;
				if (GlobalVariables.TL.GetCut(cut.Cut.Guid) == null)
				{
					cut.Cut.isNew = true;
				}
			}
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0009292C File Offset: 0x00090B2C
		public static double get_chipload(double dia, Enums.ToolTypeNames tool_type)
		{
			Module1.<>c__DisplayClass22_0 CS$<>8__locals1 = new Module1.<>c__DisplayClass22_0();
			CS$<>8__locals1.double_0 = dia;
			List<ChipLoad> list = GlobalVariables.MainDB.GetChiploads(tool_type).Where(new Func<ChipLoad, bool>(CS$<>8__locals1.method_0)).Sort(new Func<ChipLoad, double>(Module1.<>c.<>c_0.method_1), false).ToList<ChipLoad>();
			List<ChipLoad> list2 = GlobalVariables.MainDB.GetChiploads(tool_type).Where(new Func<ChipLoad, bool>(CS$<>8__locals1.method_1)).ToList<ChipLoad>();
			if (list.Count > 0)
			{
				double dia2 = list[0].Dia;
				double ipt = list[0].Ipt;
				if (list2.Count > 0)
				{
					double dia3 = list2[0].Dia;
					double ipt2 = list2[0].Ipt;
					return Module1.X_Y_Delta(dia2, dia3, ipt, ipt2, CS$<>8__locals1.double_0);
				}
				return ipt;
			}
			else
			{
				if (list2.Count > 0)
				{
					double dia3 = list2[0].Dia;
					return list2[0].Ipt;
				}
				return 0.0;
			}
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00092A54 File Offset: 0x00090C54
		public static void load_libraries()
		{
			GlobalVariables.SplashScreen.LoadLog("Loading Settings...");
			GlobalVariables.ML.AppPath = GlobalVariables.UserPath;
			try
			{
				GlobalVariables.ML.ReadDataBase(GlobalVariables.AppSettings.Settings.MyCut_ML_Path);
			}
			catch (Exception ex)
			{
				GlobalVariables.SplashScreen.CloseForm();
				Interaction.MsgBox("Error loading your Machine Data Base \r\n" + ex.Message + "\r\nPlease specify a valid location for your Machine Data Base", MsgBoxStyle.Critical, "Load Error");
				if (!GlobalVariables.ML.ShowSelectDataBaseDialog())
				{
					Module1.EmergencyExit();
					return;
				}
				GlobalVariables.AppSettings.Settings.MyCut_ML_Path = GlobalVariables.ML.DB_Path;
			}
			GlobalVariables.SplashScreen.LoadLogAppend("OK");
			GlobalVariables.SplashScreen.LoadLog("Loading Tool Database...");
			GlobalVariables.TL.AppPath = GlobalVariables.UserPath;
			GlobalVariables.TL.isShared = true;
			try
			{
				GlobalVariables.TL.ReadDataBase(GlobalVariables.AppSettings.Settings.MyCut_DB_Path);
			}
			catch (Exception ex2)
			{
				Core.LogException(ex2, false, true);
				GlobalVariables.SplashScreen.CloseForm();
				bool flag = false;
				try
				{
					string text = GlobalVariables.TL.TryRestoreBackupDataBase(GlobalVariables.AppSettings.Settings.MyCut_DB_Path);
					if (text == null)
					{
						flag = true;
					}
					else
					{
						GlobalVariables.TL.ReadDataBase(text);
						GlobalVariables.AppSettings.Settings.MyCut_DB_Path = text;
						Interaction.MsgBox("There was an error loading your Tool DataBase:\r\n" + ex2.Message + "\r\nBut the previous good version has been successfully restored from the backup!", MsgBoxStyle.Information, "Load Warning");
					}
				}
				catch (Exception ex3)
				{
					Core.LogException(ex3, false, true);
					flag = true;
				}
				if (flag)
				{
					Interaction.MsgBox("Error loading your Tool DataBase:\r\n" + ex2.Message + "\r\nPlease specify a valid location for your Tool Data Base", MsgBoxStyle.Critical, "Load Error");
					if (!GlobalVariables.TL.ShowSelectDataBaseDialog(null))
					{
						Module1.EmergencyExit();
						return;
					}
					GlobalVariables.AppSettings.Settings.MyCut_DB_Path = GlobalVariables.TL.DB_Path;
				}
			}
			GlobalVariables.TL.SyncCloud = true;
			GlobalVariables.TL.StartCloudRefreshTimer(300);
			GlobalVariables.TL.NotifyDBChanged();
			GlobalVariables.SplashScreen.LoadLogAppend("OK");
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x00092C8C File Offset: 0x00090E8C
		public static void DGV_PasteFromClipboard(DataGridView d)
		{
			DataObject dataObject = (DataObject)Clipboard.GetDataObject();
			if (dataObject.GetDataPresent(DataFormats.StringFormat))
			{
				IEnumerable<string> enumerable = Regex.Split(dataObject.GetData(DataFormats.StringFormat).ToString(), "\r").Select(new Func<string, string>(Module1.<>c.<>c_0.method_2));
				int num = 0;
				try
				{
					num = d.CurrentRow.Index;
				}
				catch
				{
				}
				foreach (string input in enumerable)
				{
					DataGridViewRow dataGridViewRow = new DataGridViewRow();
					string text = Regex.Replace(input, "^\\t", "");
					text = Regex.Replace(text, "\\t$", "");
					DataGridViewRow dataGridViewRow2 = dataGridViewRow;
					object[] values = text.Split(new char[]
					{
						Conversions.ToChar("\t")
					});
					dataGridViewRow2.CreateCells(d, values);
					d.Rows.Insert(num, dataGridViewRow);
					num++;
				}
			}
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00092DB8 File Offset: 0x00090FB8
		public static bool smethod_0(string path)
		{
			byte[] array = new byte[4];
			FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
			fileStream.Read(array, 0, 2);
			fileStream.Close();
			return array.Length >= 2 && array[0] == 31 && array[1] == 139;
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x00092E04 File Offset: 0x00091004
		public static string OpenImageDialog()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.FileName = "";
			openFileDialog.Filter = "All Image Type Files Files|*.png;*.jpg;*jpeg;*.bmp;*.gif|All Files (*.*)|*.*";
			if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
			{
				return openFileDialog.FileName;
			}
			return "";
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00092E58 File Offset: 0x00091058
		internal static bool Send_Tick(Licence_ lic, int Silent_Mode = 2)
		{
			if (lic.ReadOnline(Silent_Mode))
			{
				lic.Save(0);
				return true;
			}
			return false;
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x00092E7C File Offset: 0x0009107C
		private static int DGV_VisibleColumns(DataGridView DataGrid)
		{
			int num = 0;
			int i = 0;
			int num2 = DataGrid.Columns.Count - 1;
			while (i <= num2)
			{
				if (DataGrid.Columns[i].Visible)
				{
					num++;
				}
				i++;
			}
			return num - 1;
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00092ECC File Offset: 0x000910CC
		public static int time()
		{
			return Module1.StI((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds);
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00092F08 File Offset: 0x00091108
		public static Module1.Thread_ Calc_Thread_Info(string tform, string tsize, bool forming, bool return_Metric)
		{
			DataRow dataRow = null;
			Module1.Thread_ thread_ = default(Module1.Thread_);
			thread_.forming = tform;
			thread_.Size = tsize;
			thread_.Form_metric = ((return_Metric > false) ? 1 : 0);
			if (return_Metric)
			{
			}
			DataView dataView = new DataView(Module1.DS_threads.Tables["form"], "name='" + tform + "'", "", DataViewRowState.CurrentRows);
			if (dataView.ToTable().Rows.Count > 0)
			{
				dataRow = dataView.ToTable().Rows[0];
			}
			if (dataRow == null)
			{
				return default(Module1.Thread_);
			}
			DataTable dataTable = new DataView(Module1.DS_threads.Tables["thread"], string.Concat(new string[]
			{
				"form='",
				tform,
				"' AND size='",
				tsize,
				"'"
			}), "", DataViewRowState.CurrentRows).ToTable();
			if (dataTable.Rows.Count > 0)
			{
				double num;
				if (Module1.StD(dataRow["metric"], -1) == 1.0)
				{
					num = 0.03937007874015748;
				}
				else
				{
					num = 1.0;
				}
				if (Module1.StD(dataRow["metric"], -1) == 0.0)
				{
					thread_.Pitch = 1.0 / Module1.StD(Module1.Get_Item(dataTable, 0, "pitch"), -1) * num;
					thread_.Nom_Dia = Math.Round(Module1.StD(Module1.Get_Item(dataTable, 0, "Nom_Dia"), -1) * num, 6);
					thread_.MAJOR_Dia = Math.Round(Module1.StD(Module1.Get_Item(dataTable, 0, "MAJOR_Dia"), -1) * num, 6);
				}
				else
				{
					thread_.Pitch = Module1.StD(Module1.Get_Item(dataTable, 0, "pitch"), -1) * num;
					thread_.Nom_Dia = Math.Round(Module1.StD(Module1.Get_Item(dataTable, 0, "Nom_Dia"), -1) * num, 6);
					thread_.MAJOR_Dia = Math.Round(Module1.StD(Module1.Get_Item(dataTable, 0, "MAJOR_Dia"), -1) * num, 6);
				}
				if (forming)
				{
					thread_.Thread_PC_Best = Module1.StD(dataRow["drill_thread_pc_forming"], -1);
					thread_.Drill_Factor = Module1.StD(dataRow["drill_factor_forming"], -1);
				}
				else
				{
					thread_.Thread_PC_Best = Module1.StD(dataRow["drill_thread_pc_cutting"], -1);
					thread_.Drill_Factor = Module1.StD(dataRow["drill_factor_cutting"], -1);
				}
				thread_.MINOR_Dia = thread_.MAJOR_Dia - thread_.Drill_Factor * thread_.Pitch;
				thread_.Drill_Dia = Module1.X_Y_Delta(100.0, 0.0, thread_.MINOR_Dia, thread_.MAJOR_Dia, thread_.Thread_PC_Best);
				return thread_;
			}
			return default(Module1.Thread_);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00093210 File Offset: 0x00091410
		internal static Module1.Thread_ Calc_Thread_Info(string tform, double dia, double pitch, bool forming, bool return_Metric)
		{
			DataRow dataRow = null;
			Module1.Thread_ thread_ = default(Module1.Thread_);
			thread_.Nom_Dia = dia;
			thread_.MAJOR_Dia = dia;
			thread_.Pitch = pitch;
			thread_.forming = tform;
			string text;
			string text2;
			if (tform == "ISO")
			{
				text = Core.frmt(pitch * 25.4, -1, false);
				text2 = Core.frmt(dia * 25.4, 4, false);
				thread_.Nom_Dia = dia;
				thread_.MAJOR_Dia = dia;
				thread_.Size = "M" + Core.frmt(dia * 25.4, 2, false) + "x" + text;
				thread_.Form_metric = 1;
			}
			else
			{
				text2 = Core.frmt(dia, -1, false);
				thread_.Nom_Dia = dia;
				thread_.MAJOR_Dia = dia;
				text = Core.frmt(1.0 / pitch, -1, false);
				thread_.Size = Core.frmt(dia, 3, false) + "-" + text;
			}
			if (return_Metric)
			{
			}
			DataTable dataTable = Module1.Get_Rows(Module1.DS_threads.Tables["form"], "name='" + tform + "'", "");
			if (dataTable.Rows.Count > 0)
			{
				dataRow = dataTable.Rows[0];
			}
			if (dataRow != null)
			{
				DataTable dataTable2 = Module1.Get_Rows(Module1.DS_threads.Tables["thread"], string.Concat(new string[]
				{
					"form='",
					tform,
					"' AND nom_dia=",
					text2,
					" AND pitch='",
					text,
					"'"
				}), "");
				if (dataTable2.Rows.Count > 0)
				{
					double num;
					if (Module1.StI(dataRow["metric"]) == 1)
					{
						num = 0.03937007874015748;
					}
					else
					{
						num = 1.0;
					}
					thread_.Size = Module1.Get_Item(dataTable2, 0, "size");
					if (Module1.StI(dataRow["metric"]) == 0)
					{
						thread_.Pitch = 1.0 / Module1.StD(Module1.Get_Item(dataTable2, 0, "pitch"), -1) * num;
						thread_.Nom_Dia = Math.Round(Module1.StD(Module1.Get_Item(dataTable2, 0, "Nom_Dia"), -1) * num, 5);
						thread_.MAJOR_Dia = Math.Round(Module1.StD(Module1.Get_Item(dataTable2, 0, "MAJOR_Dia"), -1) * num, 5);
					}
					else
					{
						thread_.Pitch = Module1.StD(Module1.Get_Item(dataTable2, 0, "pitch"), -1) * num;
						thread_.Nom_Dia = Math.Round(Module1.StD(Module1.Get_Item(dataTable2, 0, "Nom_Dia"), -1) * num, 5);
						thread_.MAJOR_Dia = Math.Round(Module1.StD(Module1.Get_Item(dataTable2, 0, "MAJOR_Dia"), -1) * num, 5);
					}
				}
				if (!forming)
				{
					thread_.Thread_PC_Best = Module1.StD(dataRow["drill_thread_pc_cutting"], -1);
					thread_.Drill_Factor = Module1.StD(dataRow["drill_factor_cutting"], -1);
				}
				else
				{
					thread_.Thread_PC_Best = Module1.StD(dataRow["drill_thread_pc_forming"], -1);
					thread_.Drill_Factor = Module1.StD(dataRow["drill_factor_forming"], -1);
				}
				thread_.MINOR_Dia = thread_.MAJOR_Dia - thread_.Drill_Factor * thread_.Pitch;
				thread_.Drill_Dia = Module1.X_Y_Delta(100.0, 0.0, thread_.MINOR_Dia, thread_.MAJOR_Dia, thread_.Thread_PC_Best);
				return thread_;
			}
			return default(Module1.Thread_);
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x000935FC File Offset: 0x000917FC
		internal static Control FindFocussedControl(Control ctr)
		{
			for (ContainerControl containerControl = ctr as ContainerControl; containerControl != null; containerControl = (ctr as ContainerControl))
			{
				ctr = containerControl.ActiveControl;
			}
			return ctr;
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x000072FA File Offset: 0x000054FA
		public static int bool_to_Int(bool bo)
		{
			if (!bo)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0009362C File Offset: 0x0009182C
		public static bool int_to_bool(object inte)
		{
			if (inte.GetType() == typeof(bool))
			{
				return Conversions.ToBoolean(inte);
			}
			return Module1.StI(inte) != 0;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x00093660 File Offset: 0x00091860
		internal static void visChildren(Control c, bool v)
		{
			NativeMethods.SendMessage(c.Handle, 11, Conversions.ToByte(v), 0);
			foreach (object obj in c.Controls)
			{
				Control control = (Control)obj;
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x00007302 File Offset: 0x00005502
		public static string Fix_XMLNewLines(string txt)
		{
			return Strings.Replace(txt, "\n", "\r\n", 1, -1, CompareMethod.Binary);
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x00007317 File Offset: 0x00005517
		internal static Machine Get_Machine(string id)
		{
			return GlobalVariables.ML.GetMachine(id, false);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x00007325 File Offset: 0x00005525
		internal static Machine Get_Machine(int id)
		{
			return GlobalVariables.ML.GetMachine(id, false);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x000936D4 File Offset: 0x000918D4
		public static void populate_thread_form_list(ComboBox CMB_BOX, DataTable DataT, string list_id = "")
		{
			CMB_BOX.DisplayMember = "name";
			CMB_BOX.ValueMember = "name";
			CMB_BOX.DataSource = DataT.Copy();
			if (CMB_BOX.Items.Count > 0)
			{
				CMB_BOX.SelectedIndex = -1;
				CMB_BOX.SelectedIndex = 0;
				if (!string.IsNullOrEmpty(list_id))
				{
					CMB_BOX.SelectedValue = list_id;
				}
			}
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00093730 File Offset: 0x00091930
		public static void populate_thread_size_list(ComboBox CMB_BOX, DataTable DataT, string list_id = null)
		{
			CMB_BOX.DisplayMember = "size";
			CMB_BOX.ValueMember = "size";
			CMB_BOX.DataSource = DataT.Copy();
			if (CMB_BOX.Items.Count > 0)
			{
				CMB_BOX.SelectedIndex = -1;
				CMB_BOX.SelectedIndex = 0;
				if (list_id == null)
				{
					CMB_BOX.SelectedIndex = 0;
				}
				else if (list_id != null && !string.IsNullOrEmpty(list_id))
				{
					CMB_BOX.SelectedValue = list_id;
				}
				if (list_id != null && CMB_BOX.SelectedIndex == -1 && !string.IsNullOrEmpty(list_id))
				{
					CMB_BOX.Text = list_id;
				}
			}
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x000937B4 File Offset: 0x000919B4
		public static void populate_thread_wire_list(ComboBox CMB_BOX, DataTable DataT, string list_id = "")
		{
			CMB_BOX.DisplayMember = "size";
			CMB_BOX.ValueMember = "size";
			CMB_BOX.DataSource = DataT.Copy();
			if (CMB_BOX.Items.Count > 0)
			{
				CMB_BOX.SelectedIndex = -1;
				CMB_BOX.SelectedIndex = 0;
				if (!string.IsNullOrEmpty(list_id))
				{
					CMB_BOX.SelectedValue = list_id;
				}
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00093810 File Offset: 0x00091A10
		public static void populate_thread_class_list(ComboBox CMB_BOX, DataTable DataT, string list_id = "")
		{
			CMB_BOX.DisplayMember = "class";
			CMB_BOX.ValueMember = "class";
			CMB_BOX.DataSource = DataT.Copy();
			if (CMB_BOX.Items.Count > 0)
			{
				CMB_BOX.SelectedIndex = -1;
				CMB_BOX.SelectedIndex = 0;
				if (!string.IsNullOrEmpty(list_id))
				{
					CMB_BOX.SelectedValue = list_id;
				}
			}
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0009386C File Offset: 0x00091A6C
		public static List<T> DropDownItems<T>(IEnumerable<T> list, bool IsFirstEmpty = false)
		{
			List<T> list2 = list.ToList<T>();
			list2.Insert(0, default(T));
			return list2;
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x00093890 File Offset: 0x00091A90
		public static void CMB_POP_W_Material_List(ComboBox CMB_BOX, int list_id = 0, bool show_group = false, bool show_groups_only = false, List<RecentMaterials> Recent_T = null, string filter = "", List<Material> Items = null, List<int> HighlightedIds = null)
		{
			Color color = Color.FromArgb(255, 76, 175, 80);
			DataTable dataTable = new DataTable();
			int num = 0;
			int num2 = 0;
			dataTable.Columns.Add("id", typeof(int));
			dataTable.Columns.Add("name", typeof(string));
			dataTable.Columns.Add("group", typeof(double));
			dataTable.Columns.Add("group_leader", typeof(int));
			dataTable.Columns.Add("bh", typeof(string));
			dataTable.Columns.Add("color", typeof(Color));
			dataTable.Columns["id"].Caption = "0";
			dataTable.Columns["group"].Caption = "0";
			dataTable.Columns["group_leader"].Caption = "0";
			dataTable.Columns["name"].Caption = "R";
			dataTable.Columns["color"].Caption = "0";
			if (Items == null)
			{
				Items = GlobalVariables.MainDB.Materials;
			}
			if (string.IsNullOrEmpty(filter))
			{
				if (Recent_T != null)
				{
					DataRowCollection rows = dataTable.Rows;
					object[] array = new object[6];
					array[0] = 0;
					array[1] = "---------------------Recent Materials-------------------";
					array[2] = 0;
					array[3] = 2;
					array[4] = "BHN";
					rows.Add(array);
					num++;
					using (List<RecentMaterials>.Enumerator enumerator = Recent_T.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Module1.<>c__DisplayClass44_0 CS$<>8__locals1 = new Module1.<>c__DisplayClass44_0();
							CS$<>8__locals1.recentMaterials_0 = enumerator.Current;
							Module1.<>c__DisplayClass44_1 CS$<>8__locals2 = new Module1.<>c__DisplayClass44_1();
							CS$<>8__locals2.material_0 = Items.FirstOrDefault(new Func<Material, bool>(CS$<>8__locals1.method_0));
							if (CS$<>8__locals2.material_0 != null)
							{
								string text = " . . . " + CS$<>8__locals2.material_0.Name;
								string text2;
								if (CS$<>8__locals2.material_0.Min_hb > 0.0 && CS$<>8__locals2.material_0.Max_hb > 0.0)
								{
									text2 = Core.frmt(CS$<>8__locals2.material_0.Min_hb, 0, false) + "-" + Core.frmt(CS$<>8__locals2.material_0.Max_hb, 0, false);
								}
								else
								{
									text2 = Core.frmt(CS$<>8__locals2.material_0.Hb, 0, false);
								}
								Color color2;
								if (HighlightedIds != null && HighlightedIds.Count > 0 && HighlightedIds.Any(new Func<int, bool>(CS$<>8__locals2.method_0)))
								{
									color2 = color;
								}
								else
								{
									color2 = default(Color);
								}
								dataTable.Rows.Add(new object[]
								{
									CS$<>8__locals2.material_0.Id,
									text,
									0,
									1,
									text2,
									color2
								});
								num++;
							}
						}
					}
					DataRowCollection rows2 = dataTable.Rows;
					object[] array2 = new object[6];
					array2[0] = 0;
					array2[1] = "---------------------All Materials-------------------";
					array2[2] = 1;
					array2[3] = 2;
					array2[4] = "BHN";
					rows2.Add(array2);
				}
			}
			else
			{
				DataRowCollection rows3 = dataTable.Rows;
				object[] array3 = new object[6];
				array3[0] = 0;
				array3[1] = "---------------------Search Results-------------------";
				array3[2] = 1;
				array3[3] = 2;
				array3[4] = "BHN";
				rows3.Add(array3);
			}
			using (List<Material>.Enumerator enumerator2 = Items.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Module1.<>c__DisplayClass44_2 CS$<>8__locals3 = new Module1.<>c__DisplayClass44_2();
					CS$<>8__locals3.material_0 = enumerator2.Current;
					if (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(filter) & Strings.InStr(Module1.UCaseI(CS$<>8__locals3.material_0.Name), Module1.UCaseI(filter), CompareMethod.Binary) > 0))
					{
						if (!string.IsNullOrEmpty(filter))
						{
							num2 = CS$<>8__locals3.material_0.Id;
						}
						string text2;
						if (CS$<>8__locals3.material_0.Min_hb > 0.0 && CS$<>8__locals3.material_0.Max_hb > 0.0)
						{
							text2 = Core.frmt(CS$<>8__locals3.material_0.Min_hb, 0, false) + "-" + Core.frmt(CS$<>8__locals3.material_0.Max_hb, 0, false);
						}
						else
						{
							text2 = Core.frmt(CS$<>8__locals3.material_0.Hb, 0, false);
						}
						string text;
						if (CS$<>8__locals3.material_0.Group_leader == 1)
						{
							text = CS$<>8__locals3.material_0.Name;
						}
						else
						{
							text = " . . . " + CS$<>8__locals3.material_0.Name;
						}
						if (show_group & CS$<>8__locals3.material_0.Group_leader == 1)
						{
							text = Conversion.Str(CS$<>8__locals3.material_0.Group) + ") " + text;
						}
						if (!(show_groups_only & CS$<>8__locals3.material_0.Group_leader != 1))
						{
							Color color2;
							if (HighlightedIds != null && HighlightedIds.Count > 0 && HighlightedIds.Any(new Func<int, bool>(CS$<>8__locals3.method_0)))
							{
								color2 = color;
							}
							else
							{
								color2 = default(Color);
							}
							dataTable.Rows.Add(new object[]
							{
								CS$<>8__locals3.material_0.Id,
								text,
								CS$<>8__locals3.material_0.Group,
								CS$<>8__locals3.material_0.Group_leader,
								text2,
								color2
							});
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(filter) & num2 == 0)
			{
				Core.set_item(ref dataTable, 0, "Name", "Nothing Found !");
				Core.set_item(ref dataTable, 0, "bh", "");
			}
			DataView dataView = new DataView(dataTable, "", "group ASC, group_leader DESC, name ASC", DataViewRowState.CurrentRows);
			CMB_BOX.DisplayMember = "name";
			CMB_BOX.ValueMember = "id";
			CMB_BOX.DataSource = dataView.ToTable().Copy();
			if (CMB_BOX.Items.Count > 0)
			{
				if (!string.IsNullOrEmpty(filter))
				{
					if (num2 > 0)
					{
						try
						{
							CMB_BOX.SelectedIndex = Module1.GetDSIndexByID((DataTable)CMB_BOX.DataSource, num2, true);
							return;
						}
						catch
						{
							return;
						}
					}
					try
					{
						CMB_BOX.SelectedIndex = 0;
						return;
					}
					catch
					{
						return;
					}
				}
				if (list_id > 0)
				{
					CMB_BOX.SelectedValue = list_id;
				}
			}
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x00093FB8 File Offset: 0x000921B8
		public static void populate_machine_list(ComboBox CMB_BOX, IEnumerable DataT, string list_id = "")
		{
			CMB_BOX.DisplayMember = "Name";
			CMB_BOX.ValueMember = "Guid";
			CMB_BOX.DataSource = DataT;
			if (CMB_BOX.Items.Count > 0)
			{
				CMB_BOX.SelectedIndex = -1;
				CMB_BOX.SelectedValue = list_id;
			}
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x00094000 File Offset: 0x00092200
		public static void populate_coating_list(ComboBox CMB_BOX, int list_id = 0, string PlaceholderText = null)
		{
			CMB_BOX.DisplayMember = "Name";
			CMB_BOX.ValueMember = "Id";
			CMB_BOX.DataSource = GlobalVariables.MainDB.ToolCoatingsDropDown(PlaceholderText);
			if (CMB_BOX.Items.Count > 0)
			{
				CMB_BOX.SelectedIndex = -1;
				CMB_BOX.SelectedIndex = 0;
				if (list_id > 0)
				{
					CMB_BOX.SelectedValue = list_id;
				}
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x00094060 File Offset: 0x00092260
		public static string EncryptString(string strText, string key = "")
		{
			byte[] rgbKey = Array.Empty<byte>();
			byte[] rgbIV = new byte[]
			{
				18,
				52,
				86,
				120,
				144,
				171,
				205,
				239
			};
			string result;
			try
			{
				if (string.IsNullOrEmpty(key))
				{
					key = "ojfvlkdjvkjsdoijkcjloijreojcxkpoklkkj";
				}
				rgbKey = Encoding.UTF8.GetBytes(Strings.Left(key, 8));
				DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
				byte[] bytes = Encoding.UTF8.GetBytes(strText);
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateEncryptor(rgbKey, rgbIV), CryptoStreamMode.Write);
				cryptoStream.Write(bytes, 0, bytes.Length);
				cryptoStream.FlushFinalBlock();
				result = Convert.ToBase64String(memoryStream.ToArray());
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x00094110 File Offset: 0x00092310
		public static string DecryptString(string strText, string key = "")
		{
			if (string.IsNullOrEmpty(strText))
			{
				return "";
			}
			byte[] rgbKey = Array.Empty<byte>();
			byte[] rgbIV = new byte[]
			{
				18,
				52,
				86,
				120,
				144,
				171,
				205,
				239
			};
			byte[] array = new byte[strText.Length + 1];
			string result;
			try
			{
				if (string.IsNullOrEmpty(key))
				{
					key = "ojfvlkdjvkjsdoijkcjloijreojcxkpoklkkj";
				}
				rgbKey = Encoding.UTF8.GetBytes(Strings.Left(key, 8));
				DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
				array = Convert.FromBase64String(strText);
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateDecryptor(rgbKey, rgbIV), CryptoStreamMode.Write);
				cryptoStream.Write(array, 0, array.Length);
				cryptoStream.FlushFinalBlock();
				result = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x000941E4 File Offset: 0x000923E4
		public static void populate_tool_material_list(ComboBox CMB_BOX, int list_id = 0, string PlaceholderText = null)
		{
			List<ToolMaterial> list = GlobalVariables.MainDB.ToolMaterials.ToList<ToolMaterial>();
			if (PlaceholderText != null)
			{
				list.Insert(0, new ToolMaterial
				{
					Name = PlaceholderText
				});
			}
			CMB_BOX.DisplayMember = "Name";
			CMB_BOX.ValueMember = "Id";
			CMB_BOX.DataSource = GlobalVariables.MainDB.ToolMaterials;
			if (CMB_BOX.Items.Count > 0)
			{
				CMB_BOX.SelectedIndex = -1;
				CMB_BOX.SelectedIndex = 0;
				if (list_id > 0)
				{
					CMB_BOX.SelectedValue = list_id;
				}
			}
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0009426C File Offset: 0x0009246C
		public static void populate_tool_type_list(ComboBox CMB_BOX, int list_id = 0, string PlaceholderText = null)
		{
			CMB_BOX.DisplayMember = "Name_Translated";
			CMB_BOX.ValueMember = "Id";
			CMB_BOX.DataSource = GlobalVariables.MainDB.ToolTypesDropDown(PlaceholderText, false);
			if (CMB_BOX.Items.Count > 0)
			{
				CMB_BOX.SelectedIndex = -1;
				CMB_BOX.SelectedIndex = 0;
				if (list_id > 0)
				{
					CMB_BOX.SelectedValue = list_id;
				}
			}
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x000942D0 File Offset: 0x000924D0
		public static string FractionToDecimal(string frac)
		{
			if (Module1.isNumber(frac))
			{
				return frac;
			}
			if (string.IsNullOrEmpty(frac))
			{
				return frac;
			}
			try
			{
				decimal d = 0m;
				decimal num = 0m;
				decimal d2 = 0m;
				if (frac.IndexOf("/") > 0)
				{
					if (frac.IndexOf("/") != -1 && frac.IndexOf(" ") != -1)
					{
						d2 = Conversions.ToDecimal(frac.Substring(0, frac.IndexOf(" ")));
						frac = frac.Substring(frac.IndexOf(" "));
					}
					string text = frac.Substring(0, frac.IndexOf("/"));
					if (!Module1.isNumber(text))
					{
						return frac;
					}
					d = Conversions.ToDecimal(text);
					if (!Module1.isNumber(frac.Substring(frac.IndexOf("/") + 1)))
					{
						return frac;
					}
					num = Conversions.ToDecimal(frac.Substring(frac.IndexOf("/") + 1));
					if (num == 0m)
					{
						return frac;
					}
					return Core.frmt(d2 + d / num, 4, false);
				}
			}
			catch (Exception)
			{
				return frac;
			}
			return frac;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x00007333 File Offset: 0x00005533
		public static int rnd(double val)
		{
			return (int)Math.Round(Math.Round(val, 0));
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x00007342 File Offset: 0x00005542
		public static string UCaseI(string value)
		{
			if (value == null)
			{
				return "";
			}
			return value.ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x00007358 File Offset: 0x00005558
		public static string LCaseI(string value)
		{
			if (value == null)
			{
				return "";
			}
			return value.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00094428 File Offset: 0x00092628
		public static double u_convert(double val, string from_unit)
		{
			from_unit = Module1.UCaseI(from_unit);
			if (from_unit == "IN")
			{
				return val * 25.4;
			}
			if (from_unit == "IN/MIN")
			{
				return val * 25.4;
			}
			if (from_unit == "F/MIN")
			{
				return val / 0.3048;
			}
			if (from_unit == "HP/IN^3")
			{
				return val / 0.735 * 16.387064;
			}
			if (from_unit == "HP")
			{
				return val * 0.735;
			}
			if (from_unit == "IN^3")
			{
				return val * 16.387064;
			}
			if (from_unit == "FT-LB")
			{
				return val * 1.35581794884;
			}
			if (from_unit == "LB")
			{
				return val * 0.453592;
			}
			if (from_unit == "MM")
			{
				return val / 25.4;
			}
			if (from_unit == "MM/MIN")
			{
				return val / 25.4;
			}
			if (from_unit == "M/MIN")
			{
				return val * 0.3048;
			}
			if (from_unit == "KW/CM^3")
			{
				return val * 0.735 / 16.387064;
			}
			if (from_unit == "KW")
			{
				return val / 0.735;
			}
			if (from_unit == "CM^3")
			{
				return val / 16.387064;
			}
			if (from_unit == "N-M")
			{
				return val / 1.35581794884;
			}
			if (from_unit == "KG")
			{
				return val / 0.453592;
			}
			return 0.0;
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x00094608 File Offset: 0x00092808
		public static int DT_Curve_RPM_Close_Point(Machine C_Machine, int rpm, bool round_down = false)
		{
			Module1.<>c__DisplayClass56_0 CS$<>8__locals1 = new Module1.<>c__DisplayClass56_0();
			CS$<>8__locals1.int_0 = rpm;
			double num = -1.0;
			double num2 = -1.0;
			int result;
			try
			{
				if (C_Machine.PCurves.Count != 0)
				{
					PCurve pcurve = C_Machine.PCurves.OrderByDescending(new Func<PCurve, int>(Module1.<>c.<>c_0.method_3)).FirstOrDefault(new Func<PCurve, bool>(CS$<>8__locals1.method_0));
					if (pcurve != null)
					{
						num = (double)pcurve.Rpm;
						double hp = pcurve.Hp;
						num2 = num;
					}
					else
					{
						pcurve = C_Machine.PCurves.Sort(new Func<PCurve, int>(Module1.<>c.<>c_0.method_4), true).ToList<PCurve>()[0];
						if (pcurve != null)
						{
							num = (double)pcurve.Rpm;
							double hp2 = pcurve.Hp;
							num2 = num;
						}
					}
					pcurve = C_Machine.PCurves.OrderBy(new Func<PCurve, int>(Module1.<>c.<>c_0.method_5)).FirstOrDefault(new Func<PCurve, bool>(CS$<>8__locals1.method_1));
					if (pcurve != null)
					{
						num2 = (double)pcurve.Rpm;
						double hp3 = pcurve.Hp;
					}
					double num3;
					if (round_down)
					{
						num3 = num;
					}
					else if ((double)CS$<>8__locals1.int_0 - num > num2 - (double)CS$<>8__locals1.int_0)
					{
						num3 = num2;
					}
					else
					{
						num3 = num;
					}
					result = Module1.StI(num3);
				}
				else
				{
					result = CS$<>8__locals1.int_0;
				}
			}
			catch
			{
				result = CS$<>8__locals1.int_0;
			}
			return result;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x000947C8 File Offset: 0x000929C8
		public static double DT_Curve_Power_Point(Machine C_Machine, double rpm, bool ReturnMetric = false)
		{
			Module1.<>c__DisplayClass57_0 CS$<>8__locals1 = new Module1.<>c__DisplayClass57_0();
			CS$<>8__locals1.double_0 = rpm;
			double num = 0.0;
			double x = 0.0;
			double num2 = 0.0;
			double y = 0.0;
			double num3 = 0.0;
			try
			{
				if (double.IsNaN(CS$<>8__locals1.double_0))
				{
					CS$<>8__locals1.double_0 = 0.0;
				}
				PCurve pcurve = C_Machine.PCurves.Sort(new Func<PCurve, int>(Module1.<>c.<>c_0.method_6), false).FirstOrDefault(new Func<PCurve, bool>(CS$<>8__locals1.method_0));
				if (pcurve != null)
				{
					num = (double)pcurve.Rpm;
					num2 = pcurve.Hp;
					x = num;
					y = num2;
				}
				pcurve = C_Machine.PCurves.Sort(new Func<PCurve, int>(Module1.<>c.<>c_0.method_7), true).FirstOrDefault(new Func<PCurve, bool>(CS$<>8__locals1.method_1));
				if (pcurve != null)
				{
					x = (double)pcurve.Rpm;
					y = pcurve.Hp;
				}
				num3 = Module1.X_Y_Delta(num, x, num2, y, CS$<>8__locals1.double_0) * C_Machine.Warning_PC / 100.0;
				if (num3 > C_Machine.Max_HP * C_Machine.Warning_PC / 100.0)
				{
					num3 = C_Machine.Max_HP * C_Machine.Warning_PC / 100.0;
				}
			}
			catch
			{
				num3 = C_Machine.Max_HP * C_Machine.Warning_PC / 100.0;
			}
			if (!ReturnMetric)
			{
				if (ReturnMetric)
				{
					return num3;
				}
				if (C_Machine.isMetric)
				{
					return Module1.u_convert(num3, "KW");
				}
				return num3;
			}
			else
			{
				if (C_Machine.isMetric)
				{
					return num3;
				}
				return Module1.u_convert(num3, "HP");
			}
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0000736E File Offset: 0x0000556E
		public static double Max(double val1, double val2)
		{
			if (val1 <= val2)
			{
				return val2;
			}
			return val1;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x00007377 File Offset: 0x00005577
		public static double Min(double val1, double val2)
		{
			if (val1 >= val2)
			{
				return val2;
			}
			return val1;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x000949BC File Offset: 0x00092BBC
		public static double X_Y_Delta(double X1, double X2, double Y1, double Y2, double X)
		{
			double result = 0.0;
			if ((X1 < X & X < X2) | (X2 < X & X < X1))
			{
				result = (X - X1) * (Y2 - Y1) / (X2 - X1) + Y1;
			}
			else if (X <= X1 & X1 < X2)
			{
				result = Y1;
			}
			else if (!(X >= X2 & X1 < X2))
			{
				if (X >= X1 & X1 > X2)
				{
					result = Y1;
				}
				else if (!(X <= X2 & X1 > X2))
				{
					if (X1 == X2)
					{
						result = Y1;
					}
				}
				else
				{
					result = Y2;
				}
			}
			else
			{
				result = Y2;
			}
			return result;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x00094A58 File Offset: 0x00092C58
		public static double StD(object val_, int Rounding = -1)
		{
			double result;
			try
			{
				if (val_ == null)
				{
					result = 0.0;
				}
				else
				{
					string expression = Module1.FractionToDecimal(val_.ToString());
					string numberDecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
					double num;
					if (!double.TryParse(Strings.Replace(Strings.Replace(expression, ",", numberDecimalSeparator, 1, -1, CompareMethod.Binary), ".", numberDecimalSeparator, 1, -1, CompareMethod.Binary), out num))
					{
						result = 0.0;
					}
					else
					{
						if (double.IsNaN(num))
						{
							num = 0.0;
						}
						if (Rounding >= 0)
						{
							result = Math.Round(num, Rounding);
						}
						else
						{
							result = num;
						}
					}
				}
			}
			catch (Exception)
			{
				result = 0.0;
			}
			return result;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x00094B14 File Offset: 0x00092D14
		public static string NormalizeDecimalToCurrentCulture(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
			{
				return input;
			}
			NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
			char c = numberFormat.NumberDecimalSeparator[0];
			string text = input.Replace(" ", "");
			int num = text.LastIndexOf('.');
			int num2 = text.LastIndexOf(',');
			if (num < 0 && num2 < 0)
			{
				return text;
			}
			char c2 = (num > num2) ? '.' : ',';
			text = text.Replace(((c2 == '.') ? ',' : '.').ToString(), "");
			if (c2 != c)
			{
				text = text.Replace(c2.ToString(), numberFormat.NumberDecimalSeparator);
			}
			return text;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00094BD0 File Offset: 0x00092DD0
		public static int StI(object val_)
		{
			int result;
			try
			{
				if (val_ != null)
				{
					string expression = Module1.FractionToDecimal(val_.ToString());
					string numberDecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
					double num;
					if (double.TryParse(Strings.Replace(Strings.Replace(expression, ",", numberDecimalSeparator, 1, -1, CompareMethod.Binary), ".", numberDecimalSeparator, 1, -1, CompareMethod.Binary), out num))
					{
						if (double.IsNaN(num))
						{
							num = 0.0;
						}
						result = (int)Math.Round(Math.Round(num, 0));
					}
					else
					{
						result = 0;
					}
				}
				else
				{
					result = 0;
				}
			}
			catch (Exception)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00094C6C File Offset: 0x00092E6C
		public static bool StB(object val_)
		{
			bool result;
			try
			{
				if (val_ == null)
				{
					result = false;
				}
				else if (val_ is DBNull)
				{
					result = false;
				}
				else if (!(val_ is bool))
				{
					if (val_ is string)
					{
						if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(val_.ToString().ToLower(), "true", false)))
						{
							return true;
						}
						if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(val_, "1", false)))
						{
							return true;
						}
					}
					if (val_ is int && Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(val_, 1, false)))
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = Conversions.ToBoolean(val_);
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x00094D38 File Offset: 0x00092F38
		public static bool isNullOrFalse(bool? val)
		{
			return val == null || (!val).Value;
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00094D80 File Offset: 0x00092F80
		public static bool isNumber(object val_)
		{
			string expression = val_.ToString();
			string numberDecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
			double num;
			return double.TryParse(Strings.Replace(Strings.Replace(expression, ",", numberDecimalSeparator, 1, -1, CompareMethod.Binary), ".", numberDecimalSeparator, 1, -1, CompareMethod.Binary), out num);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00094DD0 File Offset: 0x00092FD0
		public static int GetDSIndexByID(DataTable DataT, int id, bool get_last = false)
		{
			if (id <= 0)
			{
				return -1;
			}
			int result;
			try
			{
				if (DataT == null)
				{
					result = -1;
				}
				else if (DataT.Rows.Count != 0)
				{
					DataRow[] array = DataT.Select("id = '" + Strings.Trim(Conversion.Str(id)) + "'");
					if (Information.UBound(array, 1) >= 0)
					{
						result = DataT.Rows.IndexOf(array[0]);
					}
					else
					{
						result = -1;
					}
				}
				else
				{
					result = -1;
				}
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00094E60 File Offset: 0x00093060
		public static int GetDSIndexByValue(DataTable DataT, string match_column, string match_value, string match_column2 = "", string match_value2 = "")
		{
			int result;
			try
			{
				if (DataT == null)
				{
					result = -1;
				}
				else if (!string.IsNullOrEmpty(match_column2))
				{
					DataRow[] array = DataT.Select(string.Concat(new string[]
					{
						match_column,
						" = '",
						match_value,
						"' AND ",
						match_column2,
						" = '",
						match_value2,
						"'"
					}));
					if (Information.UBound(array, 1) >= 0)
					{
						result = DataT.Rows.IndexOf(array[0]);
					}
					else
					{
						result = -1;
					}
				}
				else
				{
					DataRow[] array2 = DataT.Select(match_column + " = '" + match_value + "'");
					if (Information.UBound(array2, 1) < 0)
					{
						result = -1;
					}
					else
					{
						result = DataT.Rows.IndexOf(array2[0]);
					}
				}
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x00094F3C File Offset: 0x0009313C
		public static int smethod_1(DataTable DataT)
		{
			int result;
			try
			{
				int count = DataT.Rows.Count;
				int num = 0;
				int num2 = DataT.Rows.Count - 1;
				for (int i = 0; i <= num2; i++)
				{
					int num3 = Conversions.ToInteger(DataT.Rows[i]["id"]);
					if (num < num3)
					{
						num = num3;
					}
				}
				return num;
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x00094FC8 File Offset: 0x000931C8
		public static bool is_in_DataTable(DataTable DataT, string column, string value, bool is_Case_Sensitive = false)
		{
			if (DataT != null)
			{
				if (!is_Case_Sensitive)
				{
					value = Module1.UCaseI(value);
				}
				int i = 0;
				int num = DataT.Rows.Count - 1;
				while (i <= num)
				{
					string text;
					if (is_Case_Sensitive)
					{
						text = Module1.Get_Item(DataT, i, column);
					}
					else
					{
						text = Module1.UCaseI(Module1.Get_Item(DataT, i, column));
					}
					if ((value ?? "") == (text ?? ""))
					{
						return true;
					}
					i++;
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00007380 File Offset: 0x00005580
		public static string to_string(object val)
		{
			if (!(val is DBNull))
			{
				return Conversions.ToString(val);
			}
			return string.Empty;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x00095050 File Offset: 0x00093250
		public static bool is_FilenameOK(string fileNameAndPath)
		{
			string fileName = Path.GetFileName(fileNameAndPath);
			string directoryName = Path.GetDirectoryName(fileNameAndPath);
			foreach (char value in Path.GetInvalidFileNameChars())
			{
				if (fileName.Contains(Conversions.ToString(value)))
				{
					return false;
				}
			}
			foreach (char value2 in Path.GetInvalidPathChars())
			{
				if (directoryName.Contains(Conversions.ToString(value2)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x000950D8 File Offset: 0x000932D8
		public static void DT_Append_Table(ref DataTable DATAT, DataTable dt2)
		{
			int i = 0;
			int num = dt2.Rows.Count - 1;
			while (i <= num)
			{
				DATAT.Rows.Add(Array.Empty<object>());
				int j = 0;
				int num2 = dt2.Columns.Count - 1;
				while (j <= num2)
				{
					Core.set_item(ref DATAT, DATAT.Rows.Count - 1, dt2.Columns[j].ColumnName, dt2.Rows[i][j]);
					j++;
				}
				i++;
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x00095174 File Offset: 0x00093374
		public static DataTable DT_Get_Unique_Rows_Multiply(DataTable DATAT, string column, string where_column_equals = "", string where_value = "", double multiply = 1.0)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(column, typeof(string));
			int i = 0;
			int num = DATAT.Rows.Count - 1;
			while (i <= num)
			{
				string val_ = Module1.Get_Item(DATAT, i, column);
				if (((Module1.Get_Item(DATAT, i, where_column_equals) ?? "") == (where_value ?? "") | string.IsNullOrEmpty(where_column_equals)) && !Module1.is_in_DataTable(dataTable, column, Core.frmt(Module1.StD(val_, -1) * multiply, -1, false), false))
				{
					dataTable.Rows.Add(new object[]
					{
						Core.frmt(Module1.StD(val_, -1) * multiply, -1, false)
					});
				}
				i++;
			}
			return dataTable;
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x00095250 File Offset: 0x00093450
		public static DataTable DT_Get_Unique_Rows(DataTable DATAT, string column, string where_column_equals = "", string where_value = "")
		{
			DataTable dataTable = DATAT.Clone();
			int i = 0;
			int num = DATAT.Rows.Count - 1;
			while (i <= num)
			{
				string value = Module1.Get_Item(DATAT, i, column);
				if (((Module1.Get_Item(DATAT, i, where_column_equals) ?? "") == (where_value ?? "") | string.IsNullOrEmpty(where_column_equals)) && !Module1.is_in_DataTable(dataTable, column, value, false))
				{
					dataTable.ImportRow(DATAT.Rows[i]);
				}
				i++;
			}
			return dataTable;
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x000952E0 File Offset: 0x000934E0
		public static DataRow ROW_Copy(ref DataRow row)
		{
			DataRow dataRow = row.Table.NewRow();
			int i = 0;
			int num = row.Table.Columns.Count - 1;
			while (i <= num)
			{
				dataRow[i] = row[i];
				i++;
			}
			return dataRow;
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00095338 File Offset: 0x00093538
		public static void ROW_Move_UP(ref DataTable DATAT, int Index)
		{
			if (!(Index <= 0 | Index >= DATAT.Rows.Count))
			{
				DataRow row = DATAT.NewRow();
				DataRow dataRow = DATAT.Rows[Index];
				row = Module1.ROW_Copy(ref dataRow);
				DATAT.Rows.InsertAt(row, Index - 1);
				DATAT.AcceptChanges();
				DATAT.Rows.RemoveAt(Index + 1);
				return;
			}
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x000953AC File Offset: 0x000935AC
		public static void ROW_Move_DOWN(ref DataTable DATAT, int Index)
		{
			DataRow row = DATAT.NewRow();
			DataRow dataRow = DATAT.Rows[Index];
			row = Module1.ROW_Copy(ref dataRow);
			DATAT.Rows.InsertAt(row, Index + 2);
			DATAT.Rows.RemoveAt(Index);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x000953F8 File Offset: 0x000935F8
		public static DataTable DT_Get_Distinct_Table(DataTable DATAT, string[] columns)
		{
			DataTable dataTable = new DataTable();
			dataTable = DATAT.Clone();
			bool flag = false;
			int i = 0;
			int num = DATAT.Rows.Count - 1;
			while (i <= num)
			{
				int j = 0;
				int num2 = columns.Length - 1;
				while (j <= num2)
				{
					string value = Module1.Get_Item(DATAT, i, columns[j]);
					if (!Module1.is_in_DataTable(dataTable, columns[j], value, false))
					{
						flag = true;
					}
					j++;
				}
				if (flag)
				{
					dataTable.ImportRow(DATAT.Rows[i]);
				}
				flag = false;
				i++;
			}
			return dataTable;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00095490 File Offset: 0x00093690
		public static string Get_Item(DataTable DataT, int Row_Index, string Column_Name)
		{
			if (DataT == null)
			{
				return "";
			}
			if (Row_Index < 0 || Row_Index >= DataT.Rows.Count || !DataT.Columns.Contains(Column_Name))
			{
				return "";
			}
			object obj = DataT.Rows[Row_Index][Column_Name];
			if (obj is DBNull)
			{
				return string.Empty;
			}
			return obj.ToString();
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x000954F8 File Offset: 0x000936F8
		public static void formatColumn(DataGridViewColumnCollection dgc, string head, string new_head, int index, bool visible)
		{
			int dgcolumnIndex = Module1.GetDGColumnIndex(head, dgc);
			if (dgcolumnIndex >= 0)
			{
				dgc[dgcolumnIndex].Visible = visible;
				dgc[dgcolumnIndex].HeaderText = new_head;
			}
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x00095530 File Offset: 0x00093730
		public static int GetDGColumnIndex(string text, DataGridViewColumnCollection dgc)
		{
			int result = -1;
			int num = dgc.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if ((dgc[i].Name ?? "") == (text ?? ""))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x00095590 File Offset: 0x00093790
		public static int GetDGColumnIndexByName(string text, DataGridViewColumnCollection dgc)
		{
			int result = -1;
			int num = dgc.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if ((dgc[i].Name ?? "") == (text ?? ""))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x000955F0 File Offset: 0x000937F0
		public static string Get_Item_By_Id(DataTable DataT, int Record_Id, string Column_Name)
		{
			if (DataT == null)
			{
				return "";
			}
			int dsindexByID = Module1.GetDSIndexByID(DataT, Record_Id, false);
			if (!(DataT.Columns.Contains(Column_Name) & dsindexByID >= 0 & dsindexByID < DataT.Rows.Count))
			{
				return "";
			}
			if (DataT.Rows[dsindexByID][Column_Name] is DBNull)
			{
				return string.Empty;
			}
			return DataT.Rows[dsindexByID][Column_Name].ToString();
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00095678 File Offset: 0x00093878
		public static string Get_Item_By_Value(DataTable DataT, string match_column, string match_value, string Return_Column_Name)
		{
			if (DataT == null)
			{
				return "";
			}
			int dsindexByValue = Module1.GetDSIndexByValue(DataT, match_column, match_value, "", "");
			if (!(DataT.Columns.Contains(Return_Column_Name) & dsindexByValue >= 0 & dsindexByValue < DataT.Rows.Count))
			{
				return "";
			}
			if (DataT.Rows[dsindexByValue][Return_Column_Name] is DBNull)
			{
				return string.Empty;
			}
			return DataT.Rows[dsindexByValue][Return_Column_Name].ToString();
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x00095708 File Offset: 0x00093908
		public static DataRow Get_Row_By_Value(DataTable DataT, string match_column, string match_value)
		{
			if (DataT == null)
			{
				return null;
			}
			int dsindexByValue = Module1.GetDSIndexByValue(DataT, match_column, match_value, "", "");
			DataT.NewRow();
			if (dsindexByValue >= 0 & dsindexByValue < DataT.Rows.Count)
			{
				return DataT.Rows[dsindexByValue];
			}
			return null;
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x00095760 File Offset: 0x00093960
		public static void insert_item(ref DataRow newrow, string column, object item)
		{
			if (!newrow.Table.Columns.Contains(column))
			{
				newrow.Table.Columns.Add(column);
			}
			if (item is bool)
			{
				item = Module1.bool_to_Int(Conversions.ToBoolean(item));
			}
			newrow[column] = item;
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000957B8 File Offset: 0x000939B8
		public static DataTable Get_Rows(DataTable DATAT, string Where, string sort = "")
		{
			DataTable result;
			try
			{
				if (DATAT != null)
				{
					result = new DataView(DATAT, Where, sort, DataViewRowState.CurrentRows).ToTable();
				}
				else
				{
					result = new DataTable();
				}
			}
			catch (Exception ex)
			{
				if (Log.IsInitialized)
				{
					Log.Error("Get_Rows failed", ex);
				}
				result = new DataTable();
			}
			return result;
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00095818 File Offset: 0x00093A18
		public static void Set_Item_By_ID(ref DataTable DataT, int id, string column, string value)
		{
			if (DataT != null)
			{
				int num = Module1.GetDSIndexByID(DataT, id, false);
				if (!DataT.Columns.Contains(column))
				{
					DataT.Columns.Add(column);
				}
				if (num < 0 | DataT.Rows.Count <= num)
				{
					if (!DataT.Columns.Contains("id"))
					{
						DataT.Columns.Add("id", typeof(int));
					}
					DataT.Rows.Add(Array.Empty<object>());
					num = DataT.Rows.Count - 1;
					DataT.Rows[num]["id"] = id;
				}
				DataT.Rows[num][column] = value;
				return;
			}
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x000958F8 File Offset: 0x00093AF8
		public static void Set_Item_By_Value(ref DataTable DataT, string match_column, string match_value, string column, string value)
		{
			if (DataT == null)
			{
				return;
			}
			int num = Module1.GetDSIndexByValue(DataT, match_column, match_value, "", "");
			if (!DataT.Columns.Contains(match_column))
			{
				DataT.Columns.Add(match_column);
			}
			if (!DataT.Columns.Contains(column))
			{
				DataT.Columns.Add(column);
			}
			if (num < 0 | DataT.Rows.Count <= num)
			{
				DataT.Rows.Add(Array.Empty<object>());
				num = DataT.Rows.Count - 1;
				DataT.Rows[num][match_column] = match_value;
			}
			DataT.Rows[num][column] = value;
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x000959C4 File Offset: 0x00093BC4
		public static string OneOrTheOther(string option1, string option2)
		{
			if (option1 != null)
			{
				return option1;
			}
			if (option2 == null)
			{
				return "";
			}
			return option2;
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00007396 File Offset: 0x00005596
		public static void openULR(string val)
		{
			Process.Start(val);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x000959E0 File Offset: 0x00093BE0
		internal static string GetDefaultBowser()
		{
			string text = string.Empty;
			RegistryKey registryKey = null;
			string oldValue = "\"";
			try
			{
				registryKey = Registry.ClassesRoot.OpenSubKey("HTTP\\shell\\open\\command", false);
				text = registryKey.GetValue(null).ToString().ToLower().Replace(oldValue, "");
				if (string.IsNullOrEmpty(text))
				{
					return text;
				}
				if (!text.EndsWith("exe"))
				{
					text = text.Substring(0, text.LastIndexOf(".exe"));
				}
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
			}
			return text;
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x00095A88 File Offset: 0x00093C88
		public static List<Control> FindControlRecursive(Control parent, Type ctrlType)
		{
			List<Control> list = new List<Control>();
			if (parent == null)
			{
				return list;
			}
			list.Add(parent);
			foreach (object obj in parent.Controls)
			{
				Control parent2 = (Control)obj;
				list.AddRange(Module1.FindControlRecursive(parent2, ctrlType));
			}
			return list;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00095AFC File Offset: 0x00093CFC
		public static string ToBase64(string txt)
		{
			if (txt == null)
			{
				return "";
			}
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(txt));
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x0000739F File Offset: 0x0000559F
		public static string smethod_2(string txt)
		{
			if (txt != null)
			{
				return Encoding.UTF8.GetString(Convert.FromBase64String(txt));
			}
			return "";
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x00095B24 File Offset: 0x00093D24
		public static bool IsFileTimeout(string filename, int timeout)
		{
			IsFileTimeout_class isFileTimeout_class = new IsFileTimeout_class(filename);
			DateTime now = DateTime.Now;
			Thread thread = new Thread(new ThreadStart(isFileTimeout_class.Run));
			thread.Start();
			int num;
			do
			{
				DateTime.Now.Subtract(now);
				num = DateTime.Now.Subtract(now).Seconds * 1000 + DateTime.Now.Subtract(now).Milliseconds;
			}
			while (!(num > timeout | isFileTimeout_class.ReturnValue));
			if (thread.IsAlive)
			{
				thread.Abort();
			}
			return isFileTimeout_class.ReturnValue;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x00095BD0 File Offset: 0x00093DD0
		internal static DataTable Cut_To_DataTable(Calculation C, string TableName)
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable.TableName = TableName;
				Core.set_item(ref dataTable, 0, "tool_id", Core.frmt(C.Tool.Guid, -1, false));
				Core.set_item(ref dataTable, 0, "tool_number", Core.frmt(C.Tool.Number, -1, false));
				Core.set_item(ref dataTable, 0, "tool_offset_diameter", Core.frmt(C.Tool.Offset_Diameter, -1, false));
				Core.set_item(ref dataTable, 0, "tool_offset_length", Core.frmt(C.Tool.Offset_Length, -1, false));
				Core.set_item(ref dataTable, 0, "library", C.Tool.Library);
				Core.set_item(ref dataTable, 0, "tool_comment", C.Tool.Comment);
				Core.set_item(ref dataTable, 0, "additional_info", C.Tool.Additional_info);
				Core.set_item(ref dataTable, 0, "name_id", Core.frmt(C.Tool_Type.Id, -1, false));
				Core.set_item(ref dataTable, 0, "tool_type_name", C.Tool_Type.Name);
				Core.set_item(ref dataTable, 0, "tool_material_id", Core.frmt(C.Tool_Material.Id, -1, false));
				Core.set_item(ref dataTable, 0, "tool_material_name", C.Tool_Material.Name);
				Core.set_item(ref dataTable, 0, "coating_id", Core.frmt(C.Coating.Id, -1, false));
				Core.set_item(ref dataTable, 0, "coating_name", C.Coating.Name);
				Core.set_item(ref dataTable, 0, "input_units", Module1.bool_to_Int(C.Input_Units_m));
				Core.set_item(ref dataTable, 0, "result_units", Module1.bool_to_Int(C.Result_Units_m));
				Core.set_item(ref dataTable, 0, "diameter", Core.frmt(C.Diameter, -1, false));
				Core.set_item(ref dataTable, 0, "shank_dia", Core.frmt(C.Shank_Dia, -1, false));
				Core.set_item(ref dataTable, 0, "corner_rad", Core.frmt(C.Corner_Rad, -1, false));
				Core.set_item(ref dataTable, 0, "flute_n", Core.frmt(C.Flute_N, -1, false));
				Core.set_item(ref dataTable, 0, "stickout", Core.frmt(C.Stickout, -1, false));
				Core.set_item(ref dataTable, 0, "shoulder_len", Core.frmt(C.Shoulder_Len, -1, false));
				Core.set_item(ref dataTable, 0, "flute_len", Core.frmt(C.Flute_Len, -1, false));
				Core.set_item(ref dataTable, 0, "leadangle", Core.frmt(C.LeadAngle, -1, false));
				Core.set_item(ref dataTable, 0, "helix", Core.frmt(C.Helix, -1, false));
				Core.set_item(ref dataTable, 0, "brand_name", C.Tool.Brand_name);
				Core.set_item(ref dataTable, 0, "series_name", C.Tool.Series_name);
				Core.set_item(ref dataTable, 0, "insert_name", C.Tool.Insert_name);
				Core.set_item(ref dataTable, 0, "cut_id", Core.frmt(C.Cut.Guid, -1, false));
				Core.set_item(ref dataTable, 0, "Me.comment", C.Cut.Comment);
				Core.set_item(ref dataTable, 0, "material_id", Core.frmt(C.Material.Id, -1, false));
				Core.set_item(ref dataTable, 0, "material_group", Core.frmt(C.Material.Group, -1, false));
				Core.set_item(ref dataTable, 0, "material_name", C.Material.Name);
				Core.set_item(ref dataTable, 0, "Me.tool_number", Core.frmt(C.Cut.Number, -1, false));
				Core.set_item(ref dataTable, 0, "Me.tool_offset_diameter", Core.frmt(C.Cut.Offset_Diameter, -1, false));
				Core.set_item(ref dataTable, 0, "Me.tool_offset_length", Core.frmt(C.Cut.Offset_Length, -1, false));
				Core.set_item(ref dataTable, 0, "doc", Core.frmt(C.DOC, -1, false));
				Core.set_item(ref dataTable, 0, "woc", Core.frmt(C.WOC, -1, false));
				Core.set_item(ref dataTable, 0, "circle_dia", Core.frmt(C.Circle_Dia, -1, false));
				Core.set_item(ref dataTable, 0, "circle_external", Core.frmt(C.Circle_External, -1, false));
				Core.set_item(ref dataTable, 0, "RampMilling", Module1.bool_to_Int(C.RampMilling));
				Core.set_item(ref dataTable, 0, "Ramp", Core.frmt(C.Ramp, -1, false));
				Core.set_item(ref dataTable, 0, "Peck", Core.frmt(C.Peck, -1, false));
				Core.set_item(ref dataTable, 0, "productivity", Core.frmt(C.Productivity, -1, false));
				Core.set_item(ref dataTable, 0, "hss", Module1.bool_to_Int(C.HSM));
				Core.set_item(ref dataTable, 0, "coolant", Core.frmt(C.Cut.Coolant, -1, false));
				Core.set_item(ref dataTable, 0, "rating", Core.frmt(C.Cut.Rating, -1, false));
				Core.set_item(ref dataTable, 0, "hsm", Module1.bool_to_Int(C.Chip_Thinning));
				Core.set_item(ref dataTable, 0, "depth", Core.frmt(C.Depth, -1, false));
				Core.set_item(ref dataTable, 0, "peck", Core.frmt(C.Peck, -1, false));
				Core.set_item(ref dataTable, 0, "ramp", Core.frmt(C.Ramp, -1, false));
				Core.set_item(ref dataTable, 0, "sfm", Core.frmt(C.SFM, -1, false));
				Core.set_item(ref dataTable, 0, "ipt", Core.frmt(C.IPT, -1, false));
				Core.set_item(ref dataTable, 0, "rpm", Core.frmt(C.RPM, -1, false));
				Core.set_item(ref dataTable, 0, "feed", Core.frmt(C.FEED, -1, false));
				Core.set_item(ref dataTable, 0, "sfm_adj", Core.frmt(C.Speed_PC, -1, false));
				Core.set_item(ref dataTable, 0, "ipt_adj", Core.frmt(C.Feed_PC, -1, false));
				Core.set_item(ref dataTable, 0, "feed_plunge", Core.frmt(C.FEED_Plunge, -1, false));
				Core.set_item(ref dataTable, 0, "rpm_plunge", Core.frmt(C.RPM_Plunge, -1, false));
				if (C.Machine.Name != null)
				{
					Core.set_item(ref dataTable, 0, "machine_name", C.Machine.Name);
				}
				Core.set_item(ref dataTable, 0, "max_rpm", C.Machine.Max_RPM);
				Core.set_item(ref dataTable, 0, "max_feed", C.Machine.Max_Feed);
				Core.set_item(ref dataTable, 0, "max_hp", C.Machine.Max_HP);
				Core.set_item(ref dataTable, 0, "max_torque", C.Machine.Max_Torque);
				Core.set_item(ref dataTable, 0, "operation_type", C.Cut.Operation_type);
				Core.set_item(ref dataTable, 0, "tool_life", C.Cut.Tool_life);
				Core.set_item(ref dataTable, 0, "tool_life_h", Core.frmt(C.Cut.Tool_life_h, -1, false));
				Core.set_item(ref dataTable, 0, "surface_finish", C.Cut.Surface_finish);
				Core.set_item(ref dataTable, 0, "mrr", C.Gages.MRR);
				Core.set_item(ref dataTable, 0, "hp", C.Gages.Power);
				Core.set_item(ref dataTable, 0, "torque", C.Gages.Torque);
				Core.set_item(ref dataTable, 0, "deflection", C.Gages.Tool_Deflection);
				Core.set_item(ref dataTable, 0, "source", Core.frmt(C.Source, -1, false));
				Core.set_item(ref dataTable, 0, "maxdeflection_pc", Core.frmt(C.max_deflection_PC, -1, false));
				Core.set_item(ref dataTable, 0, "maxtorque_pc", Core.frmt(C.max_torque_PC, -1, false));
				string text = "";
				text += Module1.bool_to_Int(C.Diameter_m).ToString();
				text += Module1.bool_to_Int(C.Shank_Dia_m).ToString();
				text += Module1.bool_to_Int(C.Flute_Len_m).ToString();
				text += Module1.bool_to_Int(C.Shoulder_Len_m).ToString();
				text += Module1.bool_to_Int(C.Stickout_m).ToString();
				text += Module1.bool_to_Int(C.Corner_Rad_m).ToString();
				text += Module1.bool_to_Int(C.DOC_m).ToString();
				text += Module1.bool_to_Int(C.WOC_m).ToString();
				text += Module1.bool_to_Int(C.IPT_m).ToString();
				text += Module1.bool_to_Int(C.SFM_m).ToString();
				text += Module1.bool_to_Int(C.FEED_m).ToString();
				text += Module1.bool_to_Int(C.Input_Units_m).ToString();
				text += Module1.bool_to_Int(C.Result_Units_m).ToString();
				text += Module1.bool_to_Int(C.Circle_Dia_m).ToString();
				text += Module1.bool_to_Int(C.Depth_m).ToString();
				text += Module1.bool_to_Int(C.Peck_m).ToString();
				text += Module1.bool_to_Int(C.Thread_Pitch_m).ToString();
				text += Module1.bool_to_Int(C.Ideal_IPT_m).ToString();
				text += Module1.bool_to_Int(C.Ideal_SFM_m).ToString();
				text += Module1.bool_to_Int(C.Max_HP_m).ToString();
				text += Module1.bool_to_Int(C.Max_Feed_m).ToString();
				text += Module1.bool_to_Int(C.Max_Torque_m).ToString();
				text += Module1.bool_to_Int(C.Effective_Dia_m).ToString();
				text += Module1.bool_to_Int(C.Thread_Drill_Dia_m).ToString();
				Core.set_item(ref dataTable, 0, "units_mask", text);
				result = dataTable;
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.InnerException.Message.ToString(), MsgBoxStyle.Critical, "XML Parse Error");
				result = null;
			}
			return result;
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x000967D8 File Offset: 0x000949D8
		public static string DataTable_To_Text(DataTable DT)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string result;
			using (StringWriter stringWriter = new StringWriter(stringBuilder))
			{
				DT.Copy().WriteXml(stringWriter);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0009682C File Offset: 0x00094A2C
		public static string DownloadString(string request)
		{
			WebClient webClient = new WebClient();
			string result;
			try
			{
				return webClient.DownloadString(request);
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x00096874 File Offset: 0x00094A74
		public static void URL_Launch(string url)
		{
			try
			{
				Process.Start(url);
			}
			catch
			{
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x000968A0 File Offset: 0x00094AA0
		public static string GenerateHash(string SourceText)
		{
			byte[] bytes = new UnicodeEncoding().GetBytes(SourceText);
			return Convert.ToBase64String(new MD5CryptoServiceProvider().ComputeHash(bytes));
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x000968CC File Offset: 0x00094ACC
		static Module1()
		{
			LicenseManager.Validate(typeof(Module1));
		}

		// Token: 0x04000AFC RID: 2812
		internal static DataSet DS_Key;

		// Token: 0x04000AFD RID: 2813
		internal static DataSet DS_integration;

		// Token: 0x04000AFE RID: 2814
		internal static DataSet DS_threads;

		// Token: 0x04000AFF RID: 2815
		internal static DataSet DS_material_db;

		// Token: 0x04000B00 RID: 2816
		internal static FileSystemWatcher filewatcher;

		// Token: 0x04000B01 RID: 2817
		internal const string passphrase = "ojfvlkdjvkjsdoijkcjloijreojcxkpoklkkj";

		// Token: 0x04000B02 RID: 2818
		internal const string LICpassphrase = "sdfkljvoise873u8u83urjdkjkfjkh";

		// Token: 0x02000132 RID: 306
		[LicenseProvider(typeof(Class41))]
		public struct Thread_
		{
			// Token: 0x06000E48 RID: 3656 RVA: 0x000968EC File Offset: 0x00094AEC
			public double Get_Drill_Dia(double Thread_PC_)
			{
				if (Thread_PC_ > 100.0)
				{
					Thread_PC_ = 100.0;
				}
				if (Thread_PC_ < 0.0)
				{
					Thread_PC_ = 0.0;
				}
				return Module1.X_Y_Delta(100.0, 0.0, this.MINOR_Dia, this.MAJOR_Dia, Thread_PC_);
			}

			// Token: 0x06000E49 RID: 3657 RVA: 0x000073BA File Offset: 0x000055BA
			public double Get_Thread_PC(double Drill_Dia_)
			{
				return Module1.X_Y_Delta(this.MINOR_Dia, this.MAJOR_Dia, 100.0, 0.0, Drill_Dia_);
			}

			// Token: 0x06000E4A RID: 3658 RVA: 0x0009694C File Offset: 0x00094B4C
			static Thread_()
			{
				LicenseManager.Validate(typeof(Module1.Thread_));
			}

			// Token: 0x04000B03 RID: 2819
			public double Nom_Dia;

			// Token: 0x04000B04 RID: 2820
			public double Pitch;

			// Token: 0x04000B05 RID: 2821
			public string Size;

			// Token: 0x04000B06 RID: 2822
			public string forming;

			// Token: 0x04000B07 RID: 2823
			public double MAJOR_Dia;

			// Token: 0x04000B08 RID: 2824
			public double MAJOR_Dia_Max;

			// Token: 0x04000B09 RID: 2825
			public double MAJOR_Dia_Min;

			// Token: 0x04000B0A RID: 2826
			public double MINOR_Dia;

			// Token: 0x04000B0B RID: 2827
			public double MINOR_Dia_Max;

			// Token: 0x04000B0C RID: 2828
			public double MINOR_Dia_Min;

			// Token: 0x04000B0D RID: 2829
			public double Thread_PC_Best;

			// Token: 0x04000B0E RID: 2830
			public double Drill_Dia;

			// Token: 0x04000B0F RID: 2831
			public string Drill_Size;

			// Token: 0x04000B10 RID: 2832
			public double Drill_Factor;

			// Token: 0x04000B11 RID: 2833
			public int Form_metric;

			// Token: 0x04000B12 RID: 2834
			public int Result_metric;
		}

		// Token: 0x02000133 RID: 307
		public struct View_Tool_Cut_Interface_
		{
			// Token: 0x04000B13 RID: 2835
			public int Tool_Id;

			// Token: 0x04000B14 RID: 2836
			public int Cut_Id;

			// Token: 0x04000B15 RID: 2837
			public string form_action;
		}

		// Token: 0x02000134 RID: 308
		[LicenseProvider(typeof(Class41))]
		internal class Settings_
		{
			// Token: 0x06000E4C RID: 3660 RVA: 0x0009696C File Offset: 0x00094B6C
			static Settings_()
			{
				LicenseManager.Validate(typeof(Module1.Settings_));
			}

			// Token: 0x04000B16 RID: 2838
			public bool keep_machine_id;

			// Token: 0x04000B17 RID: 2839
			public int licence_lease_period;

			// Token: 0x04000B18 RID: 2840
			public double default_sfm_pc;

			// Token: 0x04000B19 RID: 2841
			public double default_ipt_pc;

			// Token: 0x04000B1A RID: 2842
			public double default_performance;

			// Token: 0x04000B1B RID: 2843
			public int default_torque;

			// Token: 0x04000B1C RID: 2844
			public int default_deflection;

			// Token: 0x04000B1D RID: 2845
			public bool reset_limits_upon_tooltype;

			// Token: 0x04000B1E RID: 2846
			public bool reset_overrides_upon_tooltype;

			// Token: 0x04000B1F RID: 2847
			public bool confirm_calculation_delete;

			// Token: 0x04000B20 RID: 2848
			public bool switch_to_warnings;

			// Token: 0x04000B21 RID: 2849
			public bool show_tooltip_help;

			// Token: 0x04000B22 RID: 2850
			public bool CAM_AutoSaveTool;

			// Token: 0x04000B23 RID: 2851
			public bool CheckUpdates;

			// Token: 0x04000B24 RID: 2852
			public bool DarkTheme;

			// Token: 0x04000B25 RID: 2853
			public bool isDevelop;

			// Token: 0x04000B26 RID: 2854
			public string Language;

			// Token: 0x04000B27 RID: 2855
			public Font GFont;

			// Token: 0x04000B28 RID: 2856
			public string myCut_DB_Path;

			// Token: 0x04000B29 RID: 2857
			public string myCut_ML_Path;
		}
	}
}
