using System;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace HSMAdvisor
{
	// Token: 0x020000C6 RID: 198
	[LicenseProvider(typeof(Class41))]
	public abstract class FileDataBase : IDisposable
	{
		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000A33 RID: 2611 RVA: 0x0005F218 File Offset: 0x0005D418
		// (remove) Token: 0x06000A34 RID: 2612 RVA: 0x0005F258 File Offset: 0x0005D458
		public event FileDataBase.OnDataBaseChangedEventHandler OnDataBaseChanged;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000A35 RID: 2613 RVA: 0x0005F298 File Offset: 0x0005D498
		// (remove) Token: 0x06000A36 RID: 2614 RVA: 0x0005F2D8 File Offset: 0x0005D4D8
		public event FileDataBase.OnDataBaseStatusChangedEventHandler OnDataBaseStatusChanged;

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x000060C3 File Offset: 0x000042C3
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x000060CB File Offset: 0x000042CB
		public virtual string BackupFolder { get; private set; } = "Backup\\";

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x000060D4 File Offset: 0x000042D4
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x0005F318 File Offset: 0x0005D518
		internal virtual FileSystemWatcher m_Watcher
		{
			get
			{
				return this._m_Watcher;
			}
			set
			{
				if (this._m_Watcher != null)
				{
					this._m_Watcher.Changed -= delegate(object sender, FileSystemEventArgs e)
					{
						this.FileUpdated();
					};
					this._m_Watcher.Renamed -= delegate(object sender, RenamedEventArgs e)
					{
						this.FileUpdated();
					};
				}
				this._m_Watcher = value;
				if (this._m_Watcher != null)
				{
					this._m_Watcher.Changed += delegate(object sender, FileSystemEventArgs e)
					{
						this.FileUpdated();
					};
					this._m_Watcher.Renamed += delegate(object sender, RenamedEventArgs e)
					{
						this.FileUpdated();
					};
				}
			}
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x000060DC File Offset: 0x000042DC
		public virtual string DefaultFileExtension()
		{
			return ".xml";
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x000060E3 File Offset: 0x000042E3
		public virtual string DefaultFileSaveAsFilter()
		{
			return "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x000060E3 File Offset: 0x000042E3
		public virtual string DefaultFileOpenFilter()
		{
			return "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x000060EA File Offset: 0x000042EA
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x0005F398 File Offset: 0x0005D598
		public string DB_Path
		{
			get
			{
				return this._DB_Path;
			}
			set
			{
				this._DB_Path = value;
				this.StartWatchingFile();
				if (Log.IsInitialized)
				{
					Log.Info("_DB_Path " + value);
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x000060F2 File Offset: 0x000042F2
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x000060FA File Offset: 0x000042FA
		public bool isShared
		{
			get
			{
				return this._isShared;
			}
			set
			{
				this._isShared = value;
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0005F3CC File Offset: 0x0005D5CC
		private void FileUpdated()
		{
			FileDataBase.<FileUpdated>d__35 <FileUpdated>d__;
			<FileUpdated>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<FileUpdated>d__.<>4__this = this;
			<FileUpdated>d__.<>1__state = -1;
			<FileUpdated>d__.<>t__builder.Start<FileDataBase.<FileUpdated>d__35>(ref <FileUpdated>d__);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0005F404 File Offset: 0x0005D604
		public bool isFileReadable(string path)
		{
			try
			{
				File.Open(this.DB_Path, FileMode.Open).Close();
				return true;
			}
			catch (Exception ex)
			{
				if (Log.IsInitialized)
				{
					Log.Error("isFileReadable handled exception", ex);
				}
			}
			return false;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00006103 File Offset: 0x00004303
		public void StopWatchingFile()
		{
			this.m_Watcher.EnableRaisingEvents = false;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0005F454 File Offset: 0x0005D654
		public void StartWatchingFile()
		{
			if (this.isShared && Directory.Exists(Path.GetDirectoryName(this.DB_Path)))
			{
				this.m_Watcher.Path = Path.GetDirectoryName(this.DB_Path) + "\\";
				this.m_Watcher.Filter = Path.GetFileName(this.DB_Path);
				this.m_Watcher.EnableRaisingEvents = true;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00006111 File Offset: 0x00004311
		public FileDataBase.DataBaseStatus DB_Status
		{
			get
			{
				return this.mDB_Status;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00006119 File Offset: 0x00004319
		public string DB_Status_Error
		{
			get
			{
				return this.mDB_Status_Error;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00006121 File Offset: 0x00004321
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x00006129 File Offset: 0x00004329
		private bool UseCompression_ { get; set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00006132 File Offset: 0x00004332
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x0005F4C0 File Offset: 0x0005D6C0
		public bool UseCompression
		{
			get
			{
				return this.UseCompression_;
			}
			set
			{
				this.UseCompression_ = value;
				this.TrySaveDataBaseAsync();
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0005F4DC File Offset: 0x0005D6DC
		public FileDataBase()
		{
			this.m_Watcher = new FileSystemWatcher();
			this.DB_Path = "";
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0005F528 File Offset: 0x0005D728
		public bool ShowCreateNewDataBaseDialog(string DefaulFileName, string FileExt = null, string FileFilter = null)
		{
			if (this.mDB_Status != FileDataBase.DataBaseStatus.ReadingFailed)
			{
				this.TrySaveDataBase();
			}
			FileExt = ((!string.IsNullOrEmpty(FileExt)) ? FileExt : this.DefaultFileExtension());
			FileFilter = (string.IsNullOrEmpty(FileFilter) ? this.DefaultFileSaveAsFilter() : FileFilter);
			string str = "";
			int num = 1;
			while (File.Exists(this.AppPath + DefaulFileName + str + FileExt))
			{
				str = "(" + Core.frmt(num, -1, false) + ")";
				num++;
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = FileFilter;
			saveFileDialog.AddExtension = true;
			saveFileDialog.SupportMultiDottedExtensions = true;
			try
			{
				saveFileDialog.FileName = this.AppPath + DefaulFileName + str;
				saveFileDialog.InitialDirectory = this.AppPath;
				saveFileDialog.OverwritePrompt = true;
				saveFileDialog.Title = "Select location to create the Database";
				if (saveFileDialog.ShowDialog() == DialogResult.Cancel)
				{
					return false;
				}
				this.CreateAndReadDataBase(saveFileDialog.FileName);
				return true;
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message + "\r\n" + LanguageModule.Lang("DLG_Text61", null), MsgBoxStyle.Critical, LanguageModule.Lang("DLG_Title61", null));
			}
			return false;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0005F66C File Offset: 0x0005D86C
		public void CreateAndReadDataBase(string filename)
		{
			this.CreateEmptyDBFile(filename);
			this.ReadImplementationDataBase(filename);
			this.NotifyChangeHandlers(false);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0005F690 File Offset: 0x0005D890
		internal string GetDialogDirectoryPath()
		{
			if (!string.IsNullOrEmpty(this.DB_Path) && Directory.Exists(Path.GetDirectoryName(this.DB_Path)))
			{
				return Path.GetDirectoryName(this.DB_Path);
			}
			return this.AppPath;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0000613A File Offset: 0x0000433A
		internal string GetDialogFileName()
		{
			if (!string.IsNullOrEmpty(this.DB_Path))
			{
				return Path.GetFileName(this.DB_Path);
			}
			return null;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0005F6D0 File Offset: 0x0005D8D0
		public virtual bool ShowSelectDataBaseDialog(string FileFilter = null)
		{
			if (this.mDB_Status != FileDataBase.DataBaseStatus.ReadingFailed)
			{
				this.TrySaveDataBase();
			}
			FileFilter = ((!string.IsNullOrEmpty(FileFilter)) ? FileFilter : this.DefaultFileOpenFilter());
			bool result;
			try
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.FileName = this.GetDialogFileName();
				openFileDialog.Title = "Select an existing or a new Data Base file";
				openFileDialog.Filter = FileFilter;
				openFileDialog.DefaultExt = this.DefaultFileExtension();
				openFileDialog.InitialDirectory = this.GetDialogDirectoryPath();
				openFileDialog.AddExtension = true;
				openFileDialog.SupportMultiDottedExtensions = true;
				openFileDialog.CheckFileExists = false;
				string db_Path = this.DB_Path;
				DialogResult dialogResult = openFileDialog.ShowDialog();
				if (dialogResult == DialogResult.OK && File.Exists(openFileDialog.FileName))
				{
					string text = openFileDialog.FileName;
					if (openFileDialog.FileName.StartsWith(Path.Combine(this.AppPath, this.BackupFolder)))
					{
						text = Path.Combine(this.AppPath, Path.GetFileName(openFileDialog.FileName));
						File.Copy(openFileDialog.FileName, text, true);
					}
					this.ReadDataBase(text);
					this.NotifyChangeHandlers(false);
					result = true;
				}
				else if (dialogResult == DialogResult.Cancel)
				{
					result = false;
				}
				else
				{
					this.CreateEmptyDBFile(openFileDialog.FileName);
					this.ReadDataBase(openFileDialog.FileName);
					result = true;
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(LanguageModule.Lang("DLG_Text73", null) + "\r\n" + ex.Message, MsgBoxStyle.Exclamation, LanguageModule.Lang("DLG_Title73", null));
				result = false;
			}
			return result;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0005F860 File Offset: 0x0005DA60
		public static string ShowSelectFileDialog(string FileFilter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*")
		{
			string result;
			try
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.FileName = "";
				openFileDialog.Title = "Select an existing or a new Data Base file";
				openFileDialog.Filter = FileFilter;
				openFileDialog.AddExtension = true;
				openFileDialog.SupportMultiDottedExtensions = true;
				openFileDialog.CheckFileExists = true;
				DialogResult dialogResult = openFileDialog.ShowDialog();
				if (dialogResult == DialogResult.OK && File.Exists(openFileDialog.FileName))
				{
					result = openFileDialog.FileName;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(LanguageModule.Lang("DLG_Text73", null) + "\r\n" + ex.Message, MsgBoxStyle.Exclamation, LanguageModule.Lang("DLG_Title73", null));
				result = null;
			}
			return result;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0005F924 File Offset: 0x0005DB24
		public bool ShowSaveDataBaseAsDialog(string FileExt = null, string FileFilter = null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			FileExt = ((!string.IsNullOrEmpty(FileExt)) ? FileExt : this.DefaultFileExtension());
			FileFilter = (string.IsNullOrEmpty(FileFilter) ? this.DefaultFileSaveAsFilter() : FileFilter);
			saveFileDialog.Filter = FileFilter;
			saveFileDialog.DefaultExt = FileExt;
			saveFileDialog.AddExtension = true;
			for (;;)
			{
				saveFileDialog.FileName = "";
				saveFileDialog.InitialDirectory = this.GetDialogDirectoryPath();
				saveFileDialog.OverwritePrompt = true;
				saveFileDialog.Title = "Select location to save your Tool Database";
				DialogResult dialogResult = saveFileDialog.ShowDialog();
				if (dialogResult == DialogResult.Cancel)
				{
					break;
				}
				if (dialogResult == DialogResult.OK)
				{
					try
					{
						this.SaveDataBaseAs(saveFileDialog.FileName);
						return true;
					}
					catch (Exception ex)
					{
						Interaction.MsgBox(ex.Message + "\r\n" + LanguageModule.Lang("DLG_Text61", null), MsgBoxStyle.Critical, LanguageModule.Lang("DLG_Title61", null));
					}
				}
			}
			return false;
		}

		// Token: 0x06000A54 RID: 2644
		protected abstract string DataBaseToString();

		// Token: 0x06000A55 RID: 2645
		protected abstract void ReadImplementationDataBase(string path);

		// Token: 0x06000A56 RID: 2646
		protected abstract void CreateEmptyDBFile(string path);

		// Token: 0x06000A57 RID: 2647 RVA: 0x0005FA14 File Offset: 0x0005DC14
		public virtual void ReadDataBase(string path = null)
		{
			try
			{
				this.SetStatus(FileDataBase.DataBaseStatus.Reading);
				if (path == null & (path ?? "") != (this.DB_Path ?? ""))
				{
					this.ReadImplementationDataBase(this.DB_Path);
				}
				else
				{
					this.ReadImplementationDataBase(path);
					this.DB_Path = path;
				}
				this.SetStatus(FileDataBase.DataBaseStatus.Ok);
			}
			catch (Exception ex)
			{
				Core.LogException(ex, false, true);
				this.mDB_Status_Error = ex.Message;
				this.SetStatus(FileDataBase.DataBaseStatus.ReadingFailed);
				throw;
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0005FAA4 File Offset: 0x0005DCA4
		public string TryRestoreBackupDataBase(string fileName)
		{
			string result;
			try
			{
				string sourceFileName = Path.Combine(this.AppPath, this.BackupFolder, Path.GetFileName(fileName));
				if (File.Exists(Path.GetFullPath(fileName)))
				{
					if (!Directory.Exists(Path.GetDirectoryName(fileName)))
					{
						string text = Path.Combine(this.AppPath, Path.GetFileName(fileName));
						File.Copy(sourceFileName, text, true);
						result = text;
					}
					else
					{
						File.Copy(sourceFileName, fileName, true);
						result = fileName;
					}
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Core.LogException(ex, false, true);
				result = null;
			}
			return result;
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0005FB3C File Offset: 0x0005DD3C
		public void NotifyChangeHandlers(bool SaveDB = true)
		{
			if (SaveDB)
			{
				this.requireWriteOnTimer = true;
			}
			if (this.timer1 != null && this.timer1.Enabled)
			{
				this.timer1.Stop();
			}
			this.timer1 = new System.Timers.Timer(1000.0);
			this.timer1.Elapsed += new ElapsedEventHandler(this.NotifyChangeHandlersTimerTick);
			this.timer1.Start();
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0005FBAC File Offset: 0x0005DDAC
		public void NotifyChangeHandlersTimerTick(object sender, EventArgs e)
		{
			this.timer1.Stop();
			if (this.requireWriteOnTimer)
			{
				this.requireWriteOnTimer = false;
				this.TrySaveDataBaseAsync();
			}
			FileDataBase.OnDataBaseChangedEventHandler onDataBaseChanged = this.OnDataBaseChanged;
			if (onDataBaseChanged == null)
			{
				return;
			}
			onDataBaseChanged(this);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0005FBEC File Offset: 0x0005DDEC
		public void SaveDataBaseAs(string path)
		{
			this.WriteFile(path, this.DataBaseToString(), this.UseCompression, true);
			this.DB_Path = path;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0005FC14 File Offset: 0x0005DE14
		public void SaveDataBase()
		{
			this.SetStatus(FileDataBase.DataBaseStatus.Writing);
			this.StopWatchingFile();
			this.SaveDataBaseAs(this.DB_Path);
			this.StartWatchingFile();
			this.SetStatus(FileDataBase.DataBaseStatus.Ok);
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0005FC48 File Offset: 0x0005DE48
		public void TrySaveDataBase()
		{
			try
			{
				this.SetStatus(FileDataBase.DataBaseStatus.Writing);
				this.SaveDataBase();
				this.SetStatus(FileDataBase.DataBaseStatus.Ok);
			}
			catch (Exception ex)
			{
				this.mDB_Status_Error = ex.Message;
				this.SetStatus(FileDataBase.DataBaseStatus.WritingFailed);
			}
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00006156 File Offset: 0x00004356
		public void TrySaveDataBaseAsync()
		{
			Task.Factory.StartNew(delegate()
			{
				this.TrySaveDataBase();
			});
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0005FC94 File Offset: 0x0005DE94
		protected string ReadFile(string filename)
		{
			string result = null;
			using (FileStream fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read))
			{
				if (Module1.smethod_0(filename))
				{
					using (GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Decompress))
					{
						this.UseCompression_ = true;
						return new StreamReader(gzipStream).ReadToEnd();
					}
				}
				this.UseCompression_ = false;
				result = new StreamReader(fileStream).ReadToEnd();
			}
			return result;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0005FD24 File Offset: 0x0005DF24
		protected void WriteFile(string FileName, string Data, bool compress = false, bool StagedWrite = false)
		{
			if (compress)
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress))
					{
						byte[] bytes = Encoding.UTF8.GetBytes(Data);
						gzipStream.Write(bytes, 0, bytes.Length);
					}
					if (StagedWrite)
					{
						string text = FileName + "." + Guid.NewGuid().ToString() + ".tmp";
						File.WriteAllBytes(text, memoryStream.ToArray());
						if (Log.IsInitialized)
						{
							Log.Debug("DS_WriteToFile: Temp File Written " + text);
						}
						File.Delete(FileName);
						if (Log.IsInitialized)
						{
							Log.Debug("DS_WriteToFile: Deleted File");
						}
						File.Move(text, FileName);
						if (Log.IsInitialized)
						{
							Log.Debug("DS_WriteToFile: Moved Temp File");
						}
					}
					else
					{
						File.WriteAllBytes(FileName, memoryStream.ToArray());
						if (Log.IsInitialized)
						{
							Log.Debug("DS_WriteToFile: Closed File");
						}
					}
					return;
				}
			}
			if (StagedWrite)
			{
				string text2 = FileName + "." + Guid.NewGuid().ToString() + ".tmp";
				File.WriteAllText(text2, Data);
				if (Log.IsInitialized)
				{
					Log.Debug("DS_WriteToFile: Temp File Written " + text2);
				}
				File.Delete(FileName);
				if (Log.IsInitialized)
				{
					Log.Debug("DS_WriteToFile: Deleted File");
				}
				File.Move(text2, FileName);
				if (Log.IsInitialized)
				{
					Log.Debug("DS_WriteToFile: Moved Temp File");
					return;
				}
			}
			else
			{
				File.WriteAllText(FileName, Data);
				if (Log.IsInitialized)
				{
					Log.Debug("DS_WriteToFile: File Written");
				}
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0005FED8 File Offset: 0x0005E0D8
		public void SetStatus(FileDataBase.DataBaseStatus status)
		{
			this.mDB_Status = status;
			FileDataBase.OnDataBaseStatusChangedEventHandler onDataBaseStatusChanged = this.OnDataBaseStatusChanged;
			if (onDataBaseStatusChanged != null)
			{
				onDataBaseStatusChanged(this);
				return;
			}
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0005FF00 File Offset: 0x0005E100
		public void Dispose()
		{
			if (this._fileUpdatedCancellationTokenSource != null)
			{
				this._fileUpdatedCancellationTokenSource.Cancel();
				this._fileUpdatedCancellationTokenSource = null;
			}
			this.timer1.Close();
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0005FF68 File Offset: 0x0005E168
		static FileDataBase()
		{
			LicenseManager.Validate(typeof(FileDataBase));
		}

		// Token: 0x0400071E RID: 1822
		public string AppPath = "";

		// Token: 0x0400071F RID: 1823
		protected long DB_Time;

		// Token: 0x04000720 RID: 1824
		protected long lastdbtime;

		// Token: 0x04000721 RID: 1825
		protected FileDataBase.DataBaseStatus mDB_Status;

		// Token: 0x04000722 RID: 1826
		protected string mDB_Status_Error = "";

		// Token: 0x04000723 RID: 1827
		private System.Timers.Timer timer1;

		// Token: 0x04000724 RID: 1828
		private bool requireWriteOnTimer;

		// Token: 0x04000726 RID: 1830
		private FileSystemWatcher _m_Watcher;

		// Token: 0x04000727 RID: 1831
		private CancellationTokenSource _fileUpdatedCancellationTokenSource;

		// Token: 0x04000728 RID: 1832
		private string _DB_Path;

		// Token: 0x04000729 RID: 1833
		private bool _isShared;

		// Token: 0x020000C7 RID: 199
		[LicenseProvider(typeof(Class41))]
		public sealed class OnDataBaseChangedEventHandler : MulticastDelegate
		{
			// Token: 0x06000A6B RID: 2667
			public extern OnDataBaseChangedEventHandler(object @object, IntPtr method);

			// Token: 0x06000A6C RID: 2668
			public extern void Invoke(FileDataBase sender);

			// Token: 0x06000A6D RID: 2669
			public extern IAsyncResult BeginInvoke(FileDataBase sender, AsyncCallback callback, object @object);

			// Token: 0x06000A6E RID: 2670
			public extern void EndInvoke(IAsyncResult result);

			// Token: 0x06000A6F RID: 2671 RVA: 0x0000618D File Offset: 0x0000438D
			static OnDataBaseChangedEventHandler()
			{
				LicenseManager.Validate(typeof(FileDataBase.OnDataBaseChangedEventHandler));
			}
		}

		// Token: 0x020000C8 RID: 200
		[LicenseProvider(typeof(Class41))]
		public sealed class OnDataBaseStatusChangedEventHandler : MulticastDelegate
		{
			// Token: 0x06000A70 RID: 2672
			public extern OnDataBaseStatusChangedEventHandler(object @object, IntPtr method);

			// Token: 0x06000A71 RID: 2673
			public extern void Invoke(FileDataBase sender);

			// Token: 0x06000A72 RID: 2674
			public extern IAsyncResult BeginInvoke(FileDataBase sender, AsyncCallback callback, object @object);

			// Token: 0x06000A73 RID: 2675
			public extern void EndInvoke(IAsyncResult result);

			// Token: 0x06000A74 RID: 2676 RVA: 0x000061A2 File Offset: 0x000043A2
			static OnDataBaseStatusChangedEventHandler()
			{
				LicenseManager.Validate(typeof(FileDataBase.OnDataBaseStatusChangedEventHandler));
			}
		}

		// Token: 0x020000C9 RID: 201
		[LicenseProvider(typeof(Class41))]
		public enum DataBaseStatus
		{
			// Token: 0x0400072C RID: 1836
			Ok,
			// Token: 0x0400072D RID: 1837
			Backup,
			// Token: 0x0400072E RID: 1838
			Writing,
			// Token: 0x0400072F RID: 1839
			WritingFailed,
			// Token: 0x04000730 RID: 1840
			Reading,
			// Token: 0x04000731 RID: 1841
			ReadingFailed
		}
	}
}
