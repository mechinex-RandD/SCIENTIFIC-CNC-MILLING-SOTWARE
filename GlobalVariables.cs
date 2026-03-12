using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HSMAdvisorDatabase.MainDataBase;
using HSMAdvisorDatabase.SettingsDataBase;
using HSMAdvisorPlugin;
using Piwik.Tracker;

namespace HSMAdvisor
{
	// Token: 0x02000130 RID: 304
	[LicenseProvider(typeof(Class41))]
	internal sealed class GlobalVariables
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x000072B8 File Offset: 0x000054B8
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x000072BF File Offset: 0x000054BF
		public static AppDomain PluginDomain { get; set; }

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00091608 File Offset: 0x0008F808
		static GlobalVariables()
		{
			LicenseManager.Validate(typeof(GlobalVariables));
			GlobalVariables.HSMA_Licence = new Licence_();
			GlobalVariables.TIA_Licence = new Licence_();
			GlobalVariables.TL = new Tool_Library_();
			GlobalVariables.ML = new MachineLibrary_();
			GlobalVariables.CL = new CloudDatabase();
			GlobalVariables.AppSettings = new HSMAdvisorDatabase.SettingsDataBase.DataBase();
			GlobalVariables.UserPath = "";
			GlobalVariables.CommonAppDataPath = "";
			GlobalVariables.EXEPath = "";
			GlobalVariables.LoadLog = "";
			GlobalVariables.AppdataFolder = "HSMAdvisor\\";
			GlobalVariables.BackupFolder = "Backup\\";
			GlobalVariables.e_exit = false;
			GlobalVariables.Devmode = false;
			GlobalVariables.Plugin_Mastercam = false;
			GlobalVariables.SplashScreen = null;
			GlobalVariables.Tracker = new PiwikTracker(5, "https://stats.hsmadvisor.com");
		}

		// Token: 0x04000AE8 RID: 2792
		protected internal static Licence_ HSMA_Licence;

		// Token: 0x04000AE9 RID: 2793
		protected internal static Licence_ TIA_Licence;

		// Token: 0x04000AEA RID: 2794
		public static Tool_Library_ TL;

		// Token: 0x04000AEB RID: 2795
		public static MachineLibrary_ ML;

		// Token: 0x04000AEC RID: 2796
		public static CloudDatabase CL;

		// Token: 0x04000AED RID: 2797
		public static HSMAdvisorDatabase.SettingsDataBase.DataBase AppSettings;

		// Token: 0x04000AEE RID: 2798
		public static HSMAdvisorDatabase.MainDataBase.DataBase MainDB;

		// Token: 0x04000AEF RID: 2799
		public static string UserPath;

		// Token: 0x04000AF0 RID: 2800
		public static string CommonAppDataPath;

		// Token: 0x04000AF1 RID: 2801
		public static string EXEPath;

		// Token: 0x04000AF2 RID: 2802
		public static string LoadLog;

		// Token: 0x04000AF3 RID: 2803
		public static string AppdataFolder;

		// Token: 0x04000AF4 RID: 2804
		public static string BackupFolder;

		// Token: 0x04000AF5 RID: 2805
		public static bool e_exit;

		// Token: 0x04000AF6 RID: 2806
		public static bool Devmode;

		// Token: 0x04000AF7 RID: 2807
		public static bool Plugin_Mastercam;

		// Token: 0x04000AF8 RID: 2808
		public static SplashScreen1 SplashScreen;

		// Token: 0x04000AF9 RID: 2809
		public static List<HSMAdvisorPluginInterface> Plugins;

		// Token: 0x04000AFA RID: 2810
		public static PiwikTracker Tracker;

		// Token: 0x04000AFB RID: 2811
		[CompilerGenerated]
		private static AppDomain appDomain_0;
	}
}
