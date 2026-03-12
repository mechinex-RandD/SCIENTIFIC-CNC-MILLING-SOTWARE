using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HSMAdvisorDatabase.MachineDataBase;
using Microsoft.VisualBasic;

namespace HSMAdvisor
{
	// Token: 0x020000E1 RID: 225
	[LicenseProvider(typeof(Class41))]
	public class MachineLibrary_ : FileDataBase
	{
		// Token: 0x06000B2B RID: 2859 RVA: 0x00006659 File Offset: 0x00004859
		public new string DefaultFileExtension()
		{
			return ".machine.xml";
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00006660 File Offset: 0x00004860
		public new string DefaultFileSaveAsFilter()
		{
			return "Machine XML Files (*.machine.xml)|*.machine.xml|XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00006660 File Offset: 0x00004860
		public new string DefaultFileOpenFilter()
		{
			return "Machine XML Files (*.machine.xml)|*.machine.xml|XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0006AA0C File Offset: 0x00068C0C
		public List<Machine> MachineList
		{
			get
			{
				List<Machine> list = this.DB.Machines.ToList<Machine>();
				if (list.FirstOrDefault(new Func<Machine, bool>(MachineLibrary_.<>c.<>c_0.method_0)) == null)
				{
					list.Insert(0, new Machine
					{
						Name = "--none--",
						GUID = null
					});
				}
				return list;
			}
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0006AA70 File Offset: 0x00068C70
		public static void convertUnits(Machine m, bool toMetric)
		{
			if (!m.isMetric && toMetric)
			{
				m.Max_HP = Module1.u_convert(m.Max_HP, "HP");
				m.Max_Torque = Module1.u_convert(m.Max_Torque, "ft-lb");
				m.Max_Feed = Module1.u_convert(m.Max_Feed, "in/min");
				m.Max_Force = Module1.u_convert(m.Max_Force, "lb");
				foreach (PCurve pcurve in m.PCurves)
				{
					pcurve.Hp = Module1.u_convert(pcurve.Hp, "HP");
					pcurve.Torque = Module1.u_convert(pcurve.Torque, "FT-LB");
				}
				m.isMetric = true;
				return;
			}
			if (m.isMetric & !toMetric)
			{
				m.Max_HP = Module1.u_convert(m.Max_HP, "KW");
				m.Max_Torque = Module1.u_convert(m.Max_Torque, "N-M");
				m.Max_Feed = Module1.u_convert(m.Max_Feed, "mm/min");
				m.Max_Force = Module1.u_convert(m.Max_Force, "kg");
				foreach (PCurve pcurve2 in m.PCurves)
				{
					pcurve2.Hp = Module1.u_convert(pcurve2.Hp, "KW");
					pcurve2.Torque = Module1.u_convert(pcurve2.Torque, "N-M");
				}
				m.isMetric = false;
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00006667 File Offset: 0x00004867
		internal MachineLibrary_ Copy()
		{
			MachineLibrary_ machineLibrary_ = (MachineLibrary_)base.MemberwiseClone();
			machineLibrary_.DB = DataBase.FromXML(DataBase.ToXML(this.DB));
			return machineLibrary_;
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0000668A File Offset: 0x0000488A
		public bool DeleteMachine(int id)
		{
			this.DB.DeleteMachine(this.DB.GetMachineById(id));
			return true;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0006AC30 File Offset: 0x00068E30
		public Machine GetMachine(string gu_id, bool CanReturnNull = false)
		{
			Machine machine;
			if (Strings.Len(gu_id) == 36)
			{
				machine = this.DB.GetMachineByGuid(gu_id);
			}
			else
			{
				machine = this.DB.GetMachineById(Module1.StI(gu_id));
			}
			if (machine == null && !CanReturnNull)
			{
				return new Machine();
			}
			return machine;
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0006AC80 File Offset: 0x00068E80
		public Machine GetMachine(int id, bool CanReturnNull = false)
		{
			Machine machineById = this.DB.GetMachineById(id);
			if (machineById != null || CanReturnNull)
			{
				return machineById;
			}
			return new Machine();
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0006ACB0 File Offset: 0x00068EB0
		public Machine CreateMachine(Machine M = null)
		{
			Machine m = (M == null) ? new Machine() : M.Copy(true, true);
			return this.InsertMachine(m, false);
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0006ACDC File Offset: 0x00068EDC
		public int InsertMachinesXML(string machineLibraryXML, bool WarnIfDuplicate = true)
		{
			DataBase dataBase = DataBase.FromXML(machineLibraryXML);
			int num = 0;
			foreach (Machine machine in dataBase.Machines)
			{
				machine.IsDefaultForSupportedTools = false;
				machine.Tool_Library = "";
				if (!WarnIfDuplicate || this.FindAndResolveDuplicateEntry(machine))
				{
					this.InsertMachine(machine, false);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0006AD68 File Offset: 0x00068F68
		private bool FindAndResolveDuplicateEntry(Machine NewMachine)
		{
			Machine machineByGuid = this.DB.GetMachineByGuid(NewMachine.GUID);
			if (machineByGuid != null)
			{
				MsgBoxResult msgBoxResult = Interaction.MsgBox(string.Concat(new string[]
				{
					"The selcted machine\r\n",
					NewMachine.Name,
					"\r\n\r\nalready extsts in your current Machine List as\r\n",
					machineByGuid.Name,
					"\r\n\r\nDo you want to Overwrite your existing machine profile with the new one?\r\n\r\nClick 'Yes' to overwrite, 'No' to skip"
				}), MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Machine Already Exists!");
				if (msgBoxResult != MsgBoxResult.Yes)
				{
					if (msgBoxResult == MsgBoxResult.No)
					{
						return false;
					}
				}
				else
				{
					this.DB.DeleteMachine(machineByGuid);
				}
			}
			return true;
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0006ADF0 File Offset: 0x00068FF0
		public Machine InsertMachine(Machine M, bool WarnIfDuplicate = false)
		{
			if (WarnIfDuplicate && !this.FindAndResolveDuplicateEntry(M))
			{
				return null;
			}
			this.DB.AddMachine(M);
			return M;
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x000066A4 File Offset: 0x000048A4
		protected override string DataBaseToString()
		{
			return DataBase.ToXML(this.DB);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0006AE18 File Offset: 0x00069018
		protected override void ReadImplementationDataBase(string path)
		{
			this.DB = DataBase.FromXML(base.ReadFile(path));
			Machine machine = this.DB.Machines.FirstOrDefault(new Func<Machine, bool>(MachineLibrary_.<>c.<>c_0.method_1));
			if (machine != null)
			{
				this.DB.DeleteMachine(machine);
			}
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x000066B1 File Offset: 0x000048B1
		protected override void CreateEmptyDBFile(string path)
		{
			base.WriteFile(path, DataBase.ToXML(new DataBase()), false, false);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x000066C6 File Offset: 0x000048C6
		public bool ShowSelectDataBaseDialog()
		{
			return base.ShowSelectDataBaseDialog(null);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0006AE7C File Offset: 0x0006907C
		static MachineLibrary_()
		{
			LicenseManager.Validate(typeof(MachineLibrary_));
		}

		// Token: 0x040007F6 RID: 2038
		public DataBase DB = new DataBase();
	}
}
