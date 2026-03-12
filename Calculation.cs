using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using HSMAdvisor.Calculators;
using HSMAdvisor.Interfaces;
using HSMAdvisorDatabase;
using HSMAdvisorDatabase.MachineDataBase;
using HSMAdvisorDatabase.MainDataBase;
using HSMAdvisorDatabase.ToolDataBase;
using Microsoft.VisualBasic;

namespace HSMAdvisor
{
	// Token: 0x02000004 RID: 4
	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	[LicenseProvider(typeof(Class41))]
	public class Calculation : GInterface1, GInterface3, GInterface2, GInterface5, GInterface4, GInterface7, GInterface6, GInterface0, GInterface8
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000A7E8 File Offset: 0x000089E8
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000A810 File Offset: 0x00008A10
		public Tool Tool
		{
			get
			{
				if (this._tool == null)
				{
					this._tool = new Tool(true);
				}
				return this._tool;
			}
			set
			{
				if (value == null)
				{
					value = new Tool(true);
					value.isNew = true;
				}
				this._tool = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000A838 File Offset: 0x00008A38
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000A860 File Offset: 0x00008A60
		public Cut Cut
		{
			get
			{
				if (this._cut == null)
				{
					this._cut = new Cut(true);
				}
				return this._cut;
			}
			set
			{
				if (value == null)
				{
					value = new Cut(true);
				}
				this._cut = value;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000A880 File Offset: 0x00008A80
		public Calculation()
		{
			if (GlobalVariables.MainDB == null)
			{
				throw new Exception("use Init() function to initialize the databases!");
			}
			this.Machine = new Machine();
			this.Tool = new Tool(true);
			this.Cut = new Cut(true);
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000022E9 File Offset: 0x000004E9
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000022F1 File Offset: 0x000004F1
		public Machine Machine { get; set; }

		// Token: 0x0600001A RID: 26 RVA: 0x0000A924 File Offset: 0x00008B24
		public void SetMachine(string guid)
		{
			this.Machine = GlobalVariables.ML.GetMachine(guid, false).Copy(false, true);
			if (!this.Machine.isMetric)
			{
				if (this.Max_Feed_m)
				{
					this.Machine.Max_Feed = this.Machine.Max_Feed * 25.4;
				}
				if (this.Max_HP_m)
				{
					this.Machine.Max_HP = Module1.u_convert(this.Machine.Max_HP, "HP");
				}
				if (this.Max_Torque_m)
				{
					this.Machine.Max_Torque = Module1.u_convert(this.Machine.Max_Torque, "FT-LB");
					return;
				}
			}
			else
			{
				if (!this.Max_Feed_m)
				{
					this.Machine.Max_Feed = this.Machine.Max_Feed / 25.4;
				}
				if (!this.Max_HP_m)
				{
					this.Machine.Max_HP = Module1.u_convert(this.Machine.Max_HP, "KW");
				}
				if (!this.Max_Torque_m)
				{
					this.Machine.Max_Torque = Module1.u_convert(this.Machine.Max_Torque, "N-M");
				}
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000022FA File Offset: 0x000004FA
		public void SetMaterial(int id)
		{
			this.Material = GlobalVariables.MainDB.GetMaterial(id);
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001C RID: 28 RVA: 0x0000230D File Offset: 0x0000050D
		public int MaterialID
		{
			get
			{
				return this.Material.Id;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000231A File Offset: 0x0000051A
		public string MaterialName
		{
			get
			{
				return this.Material.Name;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002327 File Offset: 0x00000527
		public int Number
		{
			get
			{
				if (!this.Cut.isNew)
				{
					return this.Cut.Number;
				}
				return this.Tool.Number;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000234D File Offset: 0x0000054D
		public int Offset_Diameter
		{
			get
			{
				if (!this.Cut.isNew)
				{
					return this.Cut.Offset_Diameter;
				}
				return this.Tool.Offset_Diameter;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002373 File Offset: 0x00000573
		public int Offset_Length
		{
			get
			{
				if (this.Cut.isNew)
				{
					return this.Tool.Offset_Length;
				}
				return this.Cut.Offset_Length;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002399 File Offset: 0x00000599
		public double TipBreaktroughAmount
		{
			get
			{
				return MachFormulas.Calculate_drill_point_length(this.Diameter, this.LeadAngle);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000023AC File Offset: 0x000005AC
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000023B4 File Offset: 0x000005B4
		public double TopFluteDiameter { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000023BD File Offset: 0x000005BD
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000023C5 File Offset: 0x000005C5
		public Material Material { get; set; } = new Material();

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000023CE File Offset: 0x000005CE
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000023D6 File Offset: 0x000005D6
		public ToolType Tool_Type { get; set; } = new ToolType();

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000023DF File Offset: 0x000005DF
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000023E7 File Offset: 0x000005E7
		public ToolMaterial Tool_Material { get; set; } = new ToolMaterial();

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000023F0 File Offset: 0x000005F0
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000023F8 File Offset: 0x000005F8
		public ToolCoating Coating { get; set; } = new ToolCoating();

		// Token: 0x0600002C RID: 44 RVA: 0x00002401 File Offset: 0x00000601
		public string GetToolTypeName()
		{
			return this.Tool_Type.Name_Translated;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000240E File Offset: 0x0000060E
		public void SetToolType(Enums.ToolTypes id)
		{
			this.Tool_Type = GlobalVariables.MainDB.GetToolType(id);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002421 File Offset: 0x00000621
		public void SetToolMaterial(Enums.ToolMaterials id)
		{
			this.Tool_Material = GlobalVariables.MainDB.GetToolMaterial((int)id);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002434 File Offset: 0x00000634
		public void SetToolCoating(Enums.ToolCoatings id)
		{
			this.Coating = GlobalVariables.MainDB.GetToolCoating((int)id);
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002447 File Offset: 0x00000647
		// (set) Token: 0x06000031 RID: 49 RVA: 0x0000244F File Offset: 0x0000064F
		public double Diameter { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002458 File Offset: 0x00000658
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002460 File Offset: 0x00000660
		public bool Diameter_m { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002469 File Offset: 0x00000669
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002471 File Offset: 0x00000671
		public double Tip_Diameter { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000247A File Offset: 0x0000067A
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002482 File Offset: 0x00000682
		public bool Tip_Diameter_m { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000248B File Offset: 0x0000068B
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002493 File Offset: 0x00000693
		public double Effective_Dia { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000249C File Offset: 0x0000069C
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000024A4 File Offset: 0x000006A4
		public bool Effective_Dia_m { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000024AD File Offset: 0x000006AD
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000024B5 File Offset: 0x000006B5
		public int Flute_N { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000024BE File Offset: 0x000006BE
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000024C6 File Offset: 0x000006C6
		public double OAL_Len { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000024CF File Offset: 0x000006CF
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000024D7 File Offset: 0x000006D7
		public bool OAL_Len_m { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000024E0 File Offset: 0x000006E0
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000024E8 File Offset: 0x000006E8
		public double Stickout { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000024F1 File Offset: 0x000006F1
		// (set) Token: 0x06000045 RID: 69 RVA: 0x000024F9 File Offset: 0x000006F9
		public bool Stickout_m { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002502 File Offset: 0x00000702
		// (set) Token: 0x06000047 RID: 71 RVA: 0x0000250A File Offset: 0x0000070A
		public double Ideal_Len { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002513 File Offset: 0x00000713
		// (set) Token: 0x06000049 RID: 73 RVA: 0x0000251B File Offset: 0x0000071B
		public double Flute_Len { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002524 File Offset: 0x00000724
		// (set) Token: 0x0600004B RID: 75 RVA: 0x0000252C File Offset: 0x0000072C
		public bool Flute_Len_m { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002535 File Offset: 0x00000735
		// (set) Token: 0x0600004D RID: 77 RVA: 0x0000253D File Offset: 0x0000073D
		public double Ideal_Flute_Len { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002546 File Offset: 0x00000746
		// (set) Token: 0x0600004F RID: 79 RVA: 0x0000254E File Offset: 0x0000074E
		public double Shoulder_Len { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002557 File Offset: 0x00000757
		// (set) Token: 0x06000051 RID: 81 RVA: 0x0000255F File Offset: 0x0000075F
		public bool Shoulder_Len_m { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002568 File Offset: 0x00000768
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002570 File Offset: 0x00000770
		public double Helix { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002579 File Offset: 0x00000779
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002581 File Offset: 0x00000781
		public Enums.ToolAngleModes ToolAngleMode { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000AA4C File Offset: 0x00008C4C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x0000AAB8 File Offset: 0x00008CB8
		public double ToolAngle
		{
			get
			{
				double result = 0.0;
				if (this.ToolAngleMode == Enums.ToolAngleModes.Lead)
				{
					result = this.LeadAngle;
				}
				if (this.ToolAngleMode == Enums.ToolAngleModes.Taper)
				{
					result = 90.0 - this.LeadAngle;
				}
				if (this.ToolAngleMode == Enums.ToolAngleModes.Tip)
				{
					result = (90.0 - this.LeadAngle) * 2.0;
				}
				return result;
			}
			set
			{
				if (this.ToolAngleMode >= (Enums.ToolAngleModes)3)
				{
					this.ToolAngleMode = Enums.ToolAngleModes.Lead;
				}
				if (this.ToolAngleMode == Enums.ToolAngleModes.Lead)
				{
					this.LeadAngle = value;
				}
				if (this.ToolAngleMode == Enums.ToolAngleModes.Taper)
				{
					this.LeadAngle = 90.0 - value;
				}
				if (this.ToolAngleMode == Enums.ToolAngleModes.Tip)
				{
					this.LeadAngle = 90.0 - value / 2.0;
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000258A File Offset: 0x0000078A
		// (set) Token: 0x06000059 RID: 89 RVA: 0x000025A6 File Offset: 0x000007A6
		public double ToolAngleTip
		{
			get
			{
				return (90.0 - this.LeadAngle) * 2.0;
			}
			set
			{
				this.LeadAngle = 90.0 - value / 2.0;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000025C3 File Offset: 0x000007C3
		// (set) Token: 0x0600005B RID: 91 RVA: 0x000025D5 File Offset: 0x000007D5
		public double ToolAngleTaper
		{
			get
			{
				return 90.0 - this.LeadAngle;
			}
			set
			{
				this.LeadAngle = 90.0 - value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000025E8 File Offset: 0x000007E8
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000025F0 File Offset: 0x000007F0
		public double LeadAngle { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000025F9 File Offset: 0x000007F9
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00002601 File Offset: 0x00000801
		public bool IPR_Mode { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x0000260A File Offset: 0x0000080A
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00002612 File Offset: 0x00000812
		public double Corner_Rad { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x0000261B File Offset: 0x0000081B
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002623 File Offset: 0x00000823
		public bool Corner_Rad_m { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000262C File Offset: 0x0000082C
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002634 File Offset: 0x00000834
		public double Shank_Dia { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000263D File Offset: 0x0000083D
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00002645 File Offset: 0x00000845
		public bool Shank_Dia_m { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000264E File Offset: 0x0000084E
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002656 File Offset: 0x00000856
		public double Shoulder_Dia { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000265F File Offset: 0x0000085F
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002667 File Offset: 0x00000867
		public bool Shoulder_Dia_m { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002670 File Offset: 0x00000870
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00002678 File Offset: 0x00000878
		public bool Shoulder_Tapered { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002681 File Offset: 0x00000881
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00002689 File Offset: 0x00000889
		public double Plunge_Ramp_Pitch { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002692 File Offset: 0x00000892
		// (set) Token: 0x06000071 RID: 113 RVA: 0x0000269A File Offset: 0x0000089A
		public double DOC { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000026A3 File Offset: 0x000008A3
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000026AB File Offset: 0x000008AB
		public double Depth { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000026B4 File Offset: 0x000008B4
		// (set) Token: 0x06000075 RID: 117 RVA: 0x000026BC File Offset: 0x000008BC
		public double Peck { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000026C5 File Offset: 0x000008C5
		// (set) Token: 0x06000077 RID: 119 RVA: 0x000026CD File Offset: 0x000008CD
		public double Pilot_Hole { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000026D6 File Offset: 0x000008D6
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000026DE File Offset: 0x000008DE
		public string Thread_Form { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000026E7 File Offset: 0x000008E7
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000026EF File Offset: 0x000008EF
		public string Thread_Size { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000026F8 File Offset: 0x000008F8
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00002700 File Offset: 0x00000900
		public double Thread_Pitch { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002709 File Offset: 0x00000909
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002711 File Offset: 0x00000911
		public double Thread_PC { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000271A File Offset: 0x0000091A
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002722 File Offset: 0x00000922
		public double Thread_PC_Ideal { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000272B File Offset: 0x0000092B
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002733 File Offset: 0x00000933
		public double Thread_Drill_Dia { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000273C File Offset: 0x0000093C
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002744 File Offset: 0x00000944
		public bool Thread_Drill_Dia_m { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000274D File Offset: 0x0000094D
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002755 File Offset: 0x00000955
		public bool DOC_m { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000275E File Offset: 0x0000095E
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00002766 File Offset: 0x00000966
		public bool Depth_m { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000276F File Offset: 0x0000096F
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00002777 File Offset: 0x00000977
		public bool Peck_m { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002780 File Offset: 0x00000980
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002788 File Offset: 0x00000988
		public bool Pilot_Hole_m { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002791 File Offset: 0x00000991
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002799 File Offset: 0x00000999
		public bool Thread_Pitch_m { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000027A2 File Offset: 0x000009A2
		// (set) Token: 0x06000091 RID: 145 RVA: 0x000027AA File Offset: 0x000009AA
		public double DOC_PC { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000027B3 File Offset: 0x000009B3
		// (set) Token: 0x06000093 RID: 147 RVA: 0x000027BB File Offset: 0x000009BB
		public double Ideal_Side_WOC { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000027C4 File Offset: 0x000009C4
		// (set) Token: 0x06000095 RID: 149 RVA: 0x0000AB24 File Offset: 0x00008D24
		public double WOC_PC
		{
			get
			{
				return this._WOC_PC;
			}
			set
			{
				if (value < 0.0)
				{
					value = 0.0;
				}
				if (value > 100.0)
				{
					value = 100.0;
				}
				this._WOC_PC = value;
				this._WOC = this.return_units(value * this.return_inches(this.Effective_Dia, this.Effective_Dia_m) / 100.0, false, this.WOC_m);
				this._WOC_DEG = MachFormulas.Calculate_eng_angle(this.return_inches(this.Effective_Dia, this.Effective_Dia_m), this.return_inches(this._WOC, this.WOC_m));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000027CC File Offset: 0x000009CC
		// (set) Token: 0x06000097 RID: 151 RVA: 0x0000ABC8 File Offset: 0x00008DC8
		public double WOC_DEG
		{
			get
			{
				return this._WOC_DEG;
			}
			set
			{
				if (value < 0.0)
				{
					value = 0.0;
				}
				if (value > 180.0)
				{
					value = 180.0;
				}
				this._WOC = this.return_units(MachFormulas.Calculate_WOC_by_eng_angle(this.return_inches(this.Effective_Dia, this.Effective_Dia_m), value), false, this.WOC_m);
				this._WOC_PC = value / 1.8;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000027D4 File Offset: 0x000009D4
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000027DC File Offset: 0x000009DC
		double GInterface2._WOC
		{
			get
			{
				return this._WOC;
			}
			set
			{
				this._WOC = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000027D4 File Offset: 0x000009D4
		// (set) Token: 0x0600009B RID: 155 RVA: 0x0000AC40 File Offset: 0x00008E40
		public double WOC
		{
			get
			{
				return this._WOC;
			}
			set
			{
				if (this.Effective_Dia > 0.0 && value > this.return_units(this.Effective_Dia, this.Effective_Dia_m, this.WOC_m))
				{
					double num = MachFormulas.calculate_engagement_dia_min_at_doc(this.return_units(this.Diameter, this.Diameter_m, this.WOC_m), this.LeadAngle, this.return_units(this.Flute_Len, this.Flute_Len_m, this.WOC_m));
					if (value > num)
					{
						value = num;
					}
				}
				this._WOC = value;
				this._WOC_PC = value / this.return_units(this.Effective_Dia, this.Effective_Dia_m, this.WOC_m) * 100.0;
				this._WOC_DEG = Math.Round(MachFormulas.Calculate_eng_angle(this.return_units(this.Effective_Dia, this.Effective_Dia_m, this.WOC_m), value), 1);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000027E5 File Offset: 0x000009E5
		// (set) Token: 0x0600009D RID: 157 RVA: 0x000027ED File Offset: 0x000009ED
		public bool WOC_m { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600009E RID: 158 RVA: 0x000027F6 File Offset: 0x000009F6
		// (set) Token: 0x0600009F RID: 159 RVA: 0x000027FE File Offset: 0x000009FE
		public bool Slotting { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002807 File Offset: 0x00000A07
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000280F File Offset: 0x00000A0F
		public double StepOver { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002818 File Offset: 0x00000A18
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00002820 File Offset: 0x00000A20
		public bool StepOver_m { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002829 File Offset: 0x00000A29
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00002831 File Offset: 0x00000A31
		public double StepOver_Angle { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000283A File Offset: 0x00000A3A
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00002842 File Offset: 0x00000A42
		public double Ramp { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000284B File Offset: 0x00000A4B
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00002853 File Offset: 0x00000A53
		public bool RampMilling { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000285C File Offset: 0x00000A5C
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00002864 File Offset: 0x00000A64
		public double Ramp_Factor { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000AC RID: 172 RVA: 0x0000286D File Offset: 0x00000A6D
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00002875 File Offset: 0x00000A75
		public bool Circle_Comp { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000AE RID: 174 RVA: 0x0000287E File Offset: 0x00000A7E
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00002886 File Offset: 0x00000A86
		public double Circle_Comp_Factor { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000288F File Offset: 0x00000A8F
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00002897 File Offset: 0x00000A97
		public double Circle_Dia { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000028A0 File Offset: 0x00000AA0
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000028A8 File Offset: 0x00000AA8
		public bool Circle_Dia_m { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000028B1 File Offset: 0x00000AB1
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x000028B9 File Offset: 0x00000AB9
		public int Circle_External { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000028C2 File Offset: 0x00000AC2
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000028CA File Offset: 0x00000ACA
		public double SFM { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000028D3 File Offset: 0x00000AD3
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000028DB File Offset: 0x00000ADB
		public double IPT { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000028E4 File Offset: 0x00000AE4
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000028EC File Offset: 0x00000AEC
		public bool SFM_m { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000028F5 File Offset: 0x00000AF5
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000028FD File Offset: 0x00000AFD
		public bool IPT_m { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002906 File Offset: 0x00000B06
		// (set) Token: 0x060000BF RID: 191 RVA: 0x0000290E File Offset: 0x00000B0E
		public double Real_SFM { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00002917 File Offset: 0x00000B17
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x0000291F File Offset: 0x00000B1F
		public double Real_IPT { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002928 File Offset: 0x00000B28
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00002930 File Offset: 0x00000B30
		public int RPM { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002939 File Offset: 0x00000B39
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00002941 File Offset: 0x00000B41
		public double FEED { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000294A File Offset: 0x00000B4A
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00002952 File Offset: 0x00000B52
		public bool FEED_m { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000295B File Offset: 0x00000B5B
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00002963 File Offset: 0x00000B63
		public double Chip_Thickness { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000296C File Offset: 0x00000B6C
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002974 File Offset: 0x00000B74
		public int RPM_Plunge { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000297D File Offset: 0x00000B7D
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002985 File Offset: 0x00000B85
		public bool RPM_Plunge_Lock { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000298E File Offset: 0x00000B8E
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002996 File Offset: 0x00000B96
		public double FEED_Plunge { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x0000299F File Offset: 0x00000B9F
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x000029A7 File Offset: 0x00000BA7
		public int FEED_Plunge_Mode { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000029B0 File Offset: 0x00000BB0
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000029B8 File Offset: 0x00000BB8
		public double Ideal_DOC { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000029C1 File Offset: 0x00000BC1
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x000029C9 File Offset: 0x00000BC9
		public double Ideal_WOC { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000029D2 File Offset: 0x00000BD2
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x000029DA File Offset: 0x00000BDA
		public double Ideal_Slot_DOC { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x000029E3 File Offset: 0x00000BE3
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x000029EB File Offset: 0x00000BEB
		public double Ideal_Side_DOC { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000029F4 File Offset: 0x00000BF4
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000029FC File Offset: 0x00000BFC
		public double Ideal_SFM { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00002A05 File Offset: 0x00000C05
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00002A0D File Offset: 0x00000C0D
		public double Ideal_IPT { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00002A16 File Offset: 0x00000C16
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00002A1E File Offset: 0x00000C1E
		public bool Ideal_SFM_m { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00002A27 File Offset: 0x00000C27
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00002A2F File Offset: 0x00000C2F
		public bool Ideal_IPT_m { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002A38 File Offset: 0x00000C38
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00002A40 File Offset: 0x00000C40
		public int Tool_Max_RPM { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00002A49 File Offset: 0x00000C49
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00002A51 File Offset: 0x00000C51
		public double max_deflection_PC { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00002A5A File Offset: 0x00000C5A
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00002A62 File Offset: 0x00000C62
		public double max_torque_PC { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00002A6B File Offset: 0x00000C6B
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00002A73 File Offset: 0x00000C73
		public bool Input_Units_m { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00002A7C File Offset: 0x00000C7C
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00002A84 File Offset: 0x00000C84
		public bool Result_Units_m { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00002A8D File Offset: 0x00000C8D
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00002A95 File Offset: 0x00000C95
		public bool Max_HP_m { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00002A9E File Offset: 0x00000C9E
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00002AA6 File Offset: 0x00000CA6
		public bool Max_Torque_m { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00002AAF File Offset: 0x00000CAF
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00002AB7 File Offset: 0x00000CB7
		public bool Max_Feed_m { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00002AC0 File Offset: 0x00000CC0
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public double Speed_PC { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00002AD1 File Offset: 0x00000CD1
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00002AD9 File Offset: 0x00000CD9
		public double Feed_PC { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00002AE2 File Offset: 0x00000CE2
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00002AEA File Offset: 0x00000CEA
		public bool Chip_Thinning { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00002AF3 File Offset: 0x00000CF3
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00002AFB File Offset: 0x00000CFB
		public bool HSM { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00002B04 File Offset: 0x00000D04
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00002B0C File Offset: 0x00000D0C
		public bool Turn_EffectiveDia { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00002B15 File Offset: 0x00000D15
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00002B1D File Offset: 0x00000D1D
		public int Productivity { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00002B26 File Offset: 0x00000D26
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00002B2E File Offset: 0x00000D2E
		public int CustomSFStatus { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00002B37 File Offset: 0x00000D37
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00002B3F File Offset: 0x00000D3F
		public List<FieldWarning> warning { get; set; } = new List<FieldWarning>();

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00002B48 File Offset: 0x00000D48
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00002B50 File Offset: 0x00000D50
		public Calculation.Gages_ Gages { get; set; } = new Calculation.Gages_();

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00002B59 File Offset: 0x00000D59
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00002B61 File Offset: 0x00000D61
		public Calculation.override_ SFM_Override { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00002B6A File Offset: 0x00000D6A
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00002B72 File Offset: 0x00000D72
		public List<Calculation.override_> Override_Arr { get; set; } = new List<Calculation.override_>();

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00002B7B File Offset: 0x00000D7B
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00002B83 File Offset: 0x00000D83
		public Calculation.override_ Feed_Override { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00002B8C File Offset: 0x00000D8C
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00002B94 File Offset: 0x00000D94
		public Calculation.DFields Def { get; set; } = new Calculation.DFields();

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00002B9D File Offset: 0x00000D9D
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00002BA5 File Offset: 0x00000DA5
		public double HSM_SFM_Factor { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00002BAE File Offset: 0x00000DAE
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00002BB6 File Offset: 0x00000DB6
		public double chip_real_thinning_factor { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00002BBF File Offset: 0x00000DBF
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00002BC7 File Offset: 0x00000DC7
		public double tool_load_feed_factor { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00002BD0 File Offset: 0x00000DD0
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00002BD8 File Offset: 0x00000DD8
		public double ccf { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00002BE1 File Offset: 0x00000DE1
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00002BE9 File Offset: 0x00000DE9
		public int critical_RPM { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00002BF2 File Offset: 0x00000DF2
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00002BFA File Offset: 0x00000DFA
		public bool bigLoop { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00002C03 File Offset: 0x00000E03
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00002C0B File Offset: 0x00000E0B
		public double big_loop_cross_override { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00002C14 File Offset: 0x00000E14
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00002C1C File Offset: 0x00000E1C
		public double helix_factor { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00002C25 File Offset: 0x00000E25
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00002C2D File Offset: 0x00000E2D
		public double tool_chipload { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00002C36 File Offset: 0x00000E36
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00002C3E File Offset: 0x00000E3E
		public double tool_05_chipload { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00002C47 File Offset: 0x00000E47
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00002C4F File Offset: 0x00000E4F
		public double chip_radial_real_thinning_factor { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00002C58 File Offset: 0x00000E58
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00002C60 File Offset: 0x00000E60
		public double chip_axial_real_thinning_factor { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00002C69 File Offset: 0x00000E69
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00002C71 File Offset: 0x00000E71
		public double Chip_Thinning_Factor { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00002C7A File Offset: 0x00000E7A
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00002C82 File Offset: 0x00000E82
		public double Corner_Strength_Factor { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00002C8B File Offset: 0x00000E8B
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00002C93 File Offset: 0x00000E93
		internal bool InchesOnly { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00002C9C File Offset: 0x00000E9C
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00002CA4 File Offset: 0x00000EA4
		public double ProdFactor { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600012C RID: 300 RVA: 0x0000AD1C File Offset: 0x00008F1C
		public string ToolName
		{
			get
			{
				return string.Concat(new string[]
				{
					this.Tool_Type.Name,
					" ",
					this.Tool_Material.Name,
					" ",
					this.Coating.Name
				});
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00002CAD File Offset: 0x00000EAD
		public void SetMetric(bool f)
		{
			UnitConversionService.SetMetric(this, f);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00002CB6 File Offset: 0x00000EB6
		internal void Cut_structure_metric()
		{
			UnitConversionService.CutStructureMetric(this);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002CBE File Offset: 0x00000EBE
		internal void set_Tool_mm_flag(bool f)
		{
			UnitConversionService.SetToolMmFlag(this, f);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002CC7 File Offset: 0x00000EC7
		internal void set_Cut_mm_flag(bool f)
		{
			UnitConversionService.SetCutMmFlag(this, f);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002CD0 File Offset: 0x00000ED0
		internal double return_inches(double field, bool field_m)
		{
			return UnitConversionService.ReturnInches(this, field, field_m);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002CDA File Offset: 0x00000EDA
		internal double return_units(double field, bool field_m, bool to_Metric)
		{
			return UnitConversionService.ReturnUnits(this, field, field_m, to_Metric);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00002CE5 File Offset: 0x00000EE5
		internal double return_sfm_units(double field, bool field_m, bool to_Metric)
		{
			return UnitConversionService.ReturnSfmUnits(this, field, field_m, to_Metric);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public void toggle_units(ref double Field, ref bool Field_m, Label Control_ = null, string imperial_text = "", string metric_text = "", double to_metric_factor = 1.0)
		{
			UnitConversionService.ToggleUnits(ref Field, ref Field_m, Control_, imperial_text, metric_text, to_metric_factor);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000AD70 File Offset: 0x00008F70
		internal void Feed_Display(Control Control_, Control Label_)
		{
			if (!this.FEED_m)
			{
				Label_.Text = "in/min";
			}
			else
			{
				Label_.Text = "mm/min";
			}
			Control_.Text = Core.frmt(this.FEED, 2, false);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000ADB8 File Offset: 0x00008FB8
		internal void Feed_Plunge_Display(Control Control_, Control Label_)
		{
			if (!this.FEED_m)
			{
				Label_.Text = "in/min";
			}
			else
			{
				Label_.Text = "mm/min";
			}
			if (this.FEED_Plunge_Mode == 0)
			{
				Control_.Text = Core.frmt(this.FEED_Plunge, 2, false);
				return;
			}
			Control_.Text = Core.frmt(this.FEED_Plunge / (double)this.RPM, 4, false);
			if (this.FEED_m)
			{
				Label_.Text = "mm/tooth";
				return;
			}
			Label_.Text = "in/tooth";
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000AE48 File Offset: 0x00009048
		internal void IPT_Display(Control Control_, Control Label_)
		{
			if (this.IPT_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			if (!this.IPR_Mode)
			{
				Control_.Text = Core.frmt(this.Real_IPT, 5, false);
				return;
			}
			Control_.Text = Core.frmt(this.Real_IPT * (double)this.Flute_N, 5, false);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00002D00 File Offset: 0x00000F00
		internal void Calc_IPT_Display()
		{
			bool ipt_m = this.IPT_m;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000AEB8 File Offset: 0x000090B8
		internal void SFM_Display(Control Control_, Control Label_)
		{
			if (this.SFM_m)
			{
				Label_.Text = "m/min";
				Control_.Text = Core.frmt(this.Real_SFM, 1, false);
				return;
			}
			Label_.Text = "f/min";
			Control_.Text = Core.frmt(this.Real_SFM, 0, false);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00002D09 File Offset: 0x00000F09
		internal void RPM_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.RPM, 0, false);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00002D23 File Offset: 0x00000F23
		internal void RPM_Plunge_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.RPM_Plunge, 0, false);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000AF14 File Offset: 0x00009114
		internal void Ideal_SFM_Display(Control Control_, Control Label_)
		{
			if (this.Ideal_SFM_m)
			{
				Label_.Text = "m/min";
				Control_.Text = Core.frmt(this.Ideal_SFM, 1, false);
				return;
			}
			Label_.Text = "f/min";
			Control_.Text = Core.frmt(this.Ideal_SFM, 0, false);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000AF70 File Offset: 0x00009170
		internal void Ideal_IPT_Display(Control Control_, Control Label_)
		{
			if (this.Ideal_IPT_m)
			{
				Label_.Text = "mm";
				Control_.Text = Core.frmt(this.Ideal_IPT, 4, false);
				return;
			}
			Label_.Text = "in";
			Control_.Text = Core.frmt(this.Ideal_IPT, 5, false);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00002D3D File Offset: 0x00000F3D
		internal void Calc_SFM_Display()
		{
			bool sfm_m = this.SFM_m;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000AFCC File Offset: 0x000091CC
		internal void Diameter_Display(Control Control_, Control Label_)
		{
			if (this.Diameter_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Diameter, 4, false);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000B014 File Offset: 0x00009214
		internal void Tip_Diameter_Display(Control Control_, Control Label_)
		{
			if (this.Tip_Diameter_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Tip_Diameter, 4, false);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000B05C File Offset: 0x0000925C
		internal void Circle_Dia_Display(Control Control_, Control Label_)
		{
			if (this.Circle_Dia_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Circle_Dia, 4, false);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000B0A4 File Offset: 0x000092A4
		internal void Thread_Drill_Dia_Display(Control Control_, Control Label_)
		{
			if (this.Thread_Drill_Dia_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Thread_Drill_Dia, 4, false);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000B0EC File Offset: 0x000092EC
		internal void Stickout_Display(Control Control_, Control Label_)
		{
			if (this.Stickout_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Stickout, 4, false);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000B134 File Offset: 0x00009334
		internal void Flute_Len_Display(Control Control_, Control Label_)
		{
			if (this.Flute_Len_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Flute_Len, 4, false);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000B17C File Offset: 0x0000937C
		internal void Shoulder_Len_Display(Control Control_, Control Label_)
		{
			if (!this.Shoulder_Len_m)
			{
				Label_.Text = "in";
			}
			else
			{
				Label_.Text = "mm";
			}
			Control_.Text = Core.frmt(this.Shoulder_Len, 4, false);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000B1C4 File Offset: 0x000093C4
		internal void Shoulder_Dia_Display(Control Control_, Control Label_)
		{
			if (this.Shoulder_Dia_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Shoulder_Dia, 4, false);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000B20C File Offset: 0x0000940C
		internal void Corner_Rad_Display(Control Control_, ref CheckBox Control2_, Control Label_)
		{
			if (this.Corner_Rad_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Corner_Rad, 4, false);
			if (Math.Abs(this.return_inches(this.Corner_Rad, this.Corner_Rad_m) - this.return_inches(this.Diameter / 2.0, this.Diameter_m)) > this.Diameter / 100.0 / 3.0)
			{
				Control2_.Checked = false;
			}
			else
			{
				Control2_.Checked = true;
			}
			bool @checked = Control2_.Checked;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000B2BC File Offset: 0x000094BC
		internal void Shank_Dia_Display(Control Control_, Control Label_)
		{
			if (this.Shank_Dia_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Shank_Dia, 4, false);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000B304 File Offset: 0x00009504
		internal void DOC_Display(Control Control_, Control Label_)
		{
			if (!this.DOC_m)
			{
				Label_.Text = "in";
			}
			else
			{
				Label_.Text = "mm";
			}
			Control_.Text = Core.frmt(this.DOC, 4, false);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000B34C File Offset: 0x0000954C
		internal double get_effective_dia_in()
		{
			if (this.return_inches(this.DOC, this.DOC_m) < this.return_inches(this.Corner_Rad, this.Corner_Rad_m) & (this.return_inches(this.WOC, this.WOC_m) == this.return_inches(this.Diameter, this.Diameter_m) | this.return_inches(this.Corner_Rad, this.Corner_Rad_m) * 2.0 < this.return_inches(this.Diameter, this.Diameter_m)))
			{
				return this.return_inches(this.Diameter, this.Diameter_m) - 2.0 * this.return_inches(this.Corner_Rad, this.Corner_Rad_m) + 2.0 * Math.Sqrt(Math.Pow(this.return_inches(this.Corner_Rad, this.Corner_Rad_m), 2.0) - Math.Pow(this.return_inches(this.Corner_Rad, this.Corner_Rad_m) - this.return_inches(this.DOC, this.DOC_m), 2.0));
			}
			if (this.return_inches(this.DOC, this.DOC_m) > this.return_inches(this.Corner_Rad, this.Corner_Rad_m) & this.LeadAngle > 0.0)
			{
				return this.return_inches(this.Diameter, this.Diameter_m) + Math.Tan((90.0 - this.LeadAngle) * MachFormulas.PI()) * this.return_inches(this.DOC, this.DOC_m) * 2.0;
			}
			return this.return_inches(this.Diameter, this.Diameter_m);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000B508 File Offset: 0x00009708
		internal void WOC_Display(Control Control_, Control Control_PC, Control Control_DEG, ref CheckBox Control2_, Control Label_)
		{
			if (!this.WOC_m)
			{
				Label_.Text = "in";
			}
			else
			{
				Label_.Text = "mm";
			}
			Control_.Text = Core.frmt(this.WOC, 4, false);
			double value = this.return_inches(this.Effective_Dia, this.Effective_Dia_m);
			if (this.return_inches(this.WOC, this.WOC_m) != Math.Round(value, 4))
			{
				Control2_.Checked = false;
			}
			else
			{
				Control2_.Checked = true;
			}
			if (!this.Slotting)
			{
				Control2_.Checked = false;
			}
			if (Control2_.Checked)
			{
				Control_.Enabled = false;
				Control_PC.Enabled = false;
				Control_DEG.Enabled = false;
				Control2_.Checked = true;
				return;
			}
			Control_.Enabled = true;
			Control_PC.Enabled = true;
			Control_DEG.Enabled = true;
			Control2_.Checked = false;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00002D46 File Offset: 0x00000F46
		internal void Shoulder_Tapered_Display(CheckBox Control_)
		{
			Control_.Checked = this.Shoulder_Tapered;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000B5EC File Offset: 0x000097EC
		internal void Max_HP_Display(Control Control_, Control Label_)
		{
			if (this.Max_HP_m)
			{
				Label_.Text = "kW";
			}
			else
			{
				Label_.Text = "HP";
			}
			Control_.Text = Core.frmt(this.Machine.Max_HP, 1, false);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000B638 File Offset: 0x00009838
		internal void Max_Feed_Display(Control Control_, Control Label_)
		{
			if (this.Max_Feed_m)
			{
				Label_.Text = "mm/min";
			}
			else
			{
				Label_.Text = "in/min";
			}
			Control_.Text = Core.frmt(this.Machine.Max_Feed, 0, false);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000B684 File Offset: 0x00009884
		internal void Depth_Display(Control Control_, Control Label_)
		{
			if (this.Depth_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Depth, 4, false);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000B6CC File Offset: 0x000098CC
		internal void Peck_Display(Control Control_, Control Label_)
		{
			if (this.Peck_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Peck, 4, false);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000B714 File Offset: 0x00009914
		internal void Pitch_Display(Control Control_, Control Label_)
		{
			if (this.Thread_Pitch_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			if (this.Thread_Pitch_m)
			{
				Control_.Text = Core.frmt(this.Thread_Pitch, 3, false);
				return;
			}
			Control_.Text = Core.frmt(this.Thread_Pitch, 5, false);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000B77C File Offset: 0x0000997C
		internal void Effective_Dia_Display(Control Control_, Control Label_)
		{
			if (!this.Effective_Dia_m)
			{
				Label_.Text = "in";
			}
			else
			{
				Label_.Text = "mm";
			}
			Control_.Text = Core.frmt(this.Effective_Dia, 4, false);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000B7C4 File Offset: 0x000099C4
		internal void Max_Torque_Display(Control Control_, Control Label_)
		{
			if (this.Max_Torque_m)
			{
				Label_.Text = "N-M";
			}
			else
			{
				Label_.Text = "ft-lb";
			}
			if (this.Max_Torque_m)
			{
				Control_.Text = Core.frmt(this.Machine.Max_Torque, 2, false);
			}
			if (!this.Max_Torque_m)
			{
				Control_.Text = Core.frmt(this.Machine.Max_Torque, 1, false);
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002D54 File Offset: 0x00000F54
		internal void Speed_PC_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.Speed_PC, 0, false);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002D6E File Offset: 0x00000F6E
		internal void Feed_PC_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.Feed_PC, 0, false);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002D88 File Offset: 0x00000F88
		internal void MaxTorque_PC_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.max_torque_PC, 0, false);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002DA2 File Offset: 0x00000FA2
		internal void MaxDeflection_PC_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.max_deflection_PC, 0, false);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002DBC File Offset: 0x00000FBC
		internal void Thread_PC_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.Thread_PC, 1, false);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002DD6 File Offset: 0x00000FD6
		internal void Thread_PC_Ideal_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.Thread_PC_Ideal, 1, false);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000B83C File Offset: 0x00009A3C
		internal void Pilot_Hole_Display(Control Control_, Control Label_)
		{
			if (this.Pilot_Hole_m)
			{
				Label_.Text = "mm";
			}
			else
			{
				Label_.Text = "in";
			}
			Control_.Text = Core.frmt(this.Pilot_Hole, 4, false);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000B884 File Offset: 0x00009A84
		internal void Chip_Thinning_Display(Button Control_)
		{
			if (this.Chip_Thinning)
			{
				Control_.ImageIndex = 1;
				return;
			}
			Control_.ImageIndex = 0;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000B8A8 File Offset: 0x00009AA8
		internal void HSM_Display(Button Control_)
		{
			if (!this.HSM)
			{
				Control_.ImageIndex = 0;
				return;
			}
			Control_.ImageIndex = 1;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00002DF0 File Offset: 0x00000FF0
		internal void Flute_N_Display(NumericUpDown Control_)
		{
			Control_.Value = this.Flute_N;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00002E03 File Offset: 0x00001003
		internal void Helix_Display(Control Control_)
		{
			Control_.Text = Core.frmt(this.Helix, 0, false);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000B8CC File Offset: 0x00009ACC
		internal void ToolAngle_Display(Control Control_, Control Label_)
		{
			Control_.Text = Core.frmt(this.ToolAngle, 0, false);
			if (this.ToolAngleMode == Enums.ToolAngleModes.Lead)
			{
				Label_.Text = LanguageModule.Lang("LNG_LeadAngle", null);
			}
			if (this.ToolAngleMode == Enums.ToolAngleModes.Taper)
			{
				Label_.Text = LanguageModule.Lang("LNG_TaperAngle", null);
			}
			if (this.ToolAngleMode == Enums.ToolAngleModes.Tip)
			{
				Label_.Text = LanguageModule.Lang("LNG_TipAngle", null);
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00002E1D File Offset: 0x0000101D
		internal double factorReduce(double factor, double reduction)
		{
			return (1.0 - reduction) * (factor - 1.0) + 1.0;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000B940 File Offset: 0x00009B40
		internal double getForumaSFM()
		{
			return this.Material.Sfm * this.Tool_Type.Sfm * this.factorReduce(this.Tool_Material.Sfm, this.Material.Material_reduction) * this.factorReduce(this.Coating.Sfm, this.Material.Coating_reduction);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		internal double getFormulaChipload()
		{
			double num;
			if (this.Tool_Material.Id == Enums.ToolMaterials.Carbide & this.Material.Ipt_carbide > 0.0)
			{
				num = this.tool_chipload / this.tool_05_chipload * this.Material.Ipt_carbide * this.helix_factor * this.Tool_Type.Ipt;
			}
			else
			{
				num = this.tool_chipload / this.tool_05_chipload * this.Material.Ipt * this.factorReduce(this.Tool_Material.Ipt, this.Material.Material_ipt_reduction) * this.helix_factor * this.Tool_Type.Ipt;
			}
			if (this.Material.Max_ipt < num & this.Material.Max_ipt > 0.0)
			{
				num = this.Material.Max_ipt;
			}
			return num;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000BA94 File Offset: 0x00009C94
		public void SetCustomSpeedsandFeeds()
		{
			double num = this.getForumaSFM();
			double num2 = this.getFormulaChipload();
			this.CustomSFStatus = 0;
			if (this.Tool.Custom_SF)
			{
				double dia = (this.Tool_Type.Type == Enums.ToolTypeNames.turn || this.Tool_Type.Type == Enums.ToolTypeNames.groove) ? this.Shank_Dia : this.Diameter;
				double num3 = TLIB_Actions.Get_SFM_By_Material_ID(this.Tool_Type.Id, this.Material.Id, this.Tool.Brand_name, this.Tool.Series_name, this.Tool.Insert_name);
				double num4 = TLIB_Actions.Get_IPT_By_Material_ID(this.Tool_Type.Id, this.Material.Id, this.Tool.Brand_name, this.Tool.Series_name, this.Tool.Insert_name, dia);
				if (num4 > 0.0 | num3 > 0.0)
				{
					if (num4 > 0.0)
					{
						num2 = num4;
					}
					if (num3 > 0.0)
					{
						num = num3;
					}
					this.CustomSFStatus = 1;
				}
				if (this.CustomSFStatus == 0)
				{
					num3 = TLIB_Actions.Get_Group_SFM_By_Material_ID(this.Tool_Type.Id, this.Material.Id, this.Tool.Brand_name, this.Tool.Series_name, this.Tool.Insert_name);
					num4 = TLIB_Actions.Get_Group_IPT_By_Material_ID(this.Tool_Type.Id, this.Material.Id, this.Tool.Brand_name, this.Tool.Series_name, this.Tool.Insert_name, dia);
					if (num4 > 0.0 | num3 > 0.0)
					{
						if (num4 > 0.0)
						{
							num2 = num4;
						}
						if (num3 > 0.0)
						{
							num = num3;
						}
						this.CustomSFStatus = 2;
					}
				}
			}
			if (this.Def.Ideal_SFM || this.Ideal_SFM <= 0.0 || Module1.RoundedEquals(this.Ideal_SFM, num))
			{
				this.Ideal_SFM = Math.Round(num, 0);
				this.Def.Ideal_SFM = true;
			}
			if (this.Def.Ideal_IPT || this.Ideal_IPT <= 0.0 || Module1.RoundedEquals(this.Ideal_IPT, num2))
			{
				this.Ideal_IPT = Math.Round(num2, 7);
				this.Def.Ideal_IPT = true;
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000BD18 File Offset: 0x00009F18
		internal double get_Endmill_Ideal_effective_dia()
		{
			if (this.Ideal_DOC < this.Corner_Rad)
			{
				return this.Diameter - 2.0 * this.Corner_Rad + 2.0 * Math.Sqrt(Math.Pow(this.Corner_Rad, 2.0) - Math.Pow(this.Corner_Rad - this.Ideal_DOC, 2.0));
			}
			if (!(this.Ideal_DOC > this.Corner_Rad & this.LeadAngle > 0.0))
			{
				return this.Diameter;
			}
			if (this.Tool_Type.Subtype == Enums.ToolSubTypeNames.feedmill)
			{
				return this.Diameter - Math.Tan((90.0 - this.LeadAngle) * MachFormulas.PI()) * (this.Flute_Len - this.Ideal_DOC) * 2.0;
			}
			return this.Diameter + Math.Tan((90.0 - this.LeadAngle) * MachFormulas.PI()) * this.Ideal_DOC * 2.0;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00002E40 File Offset: 0x00001040
		internal int GetCurrentRPM()
		{
			return Module1.StI(12.0 * this.Ideal_SFM / this.Effective_Dia / 3.14 * this.HSM_SFM_Factor);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002E74 File Offset: 0x00001074
		internal double GetCurrentFEED()
		{
			return (double)this.RPM * this.Ideal_IPT * (double)this.Flute_N * this.chip_real_thinning_factor * this.ccf * this.tool_load_feed_factor * this.Corner_Strength_Factor;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000BE30 File Offset: 0x0000A030
		public void sync_RPM_FEED(bool preset_SPEEDS = false)
		{
			double num = 1.0;
			double num2 = this.Speed_PC;
			double num3 = this.Feed_PC;
			int currentRPM = this.GetCurrentRPM();
			if (this.SFM == 0.0 & this.RPM == 0 & this.Speed_PC > 0.0)
			{
				this.RPM = Module1.StI((double)currentRPM * this.Speed_PC / 100.0);
				this.Def.SFM = true;
				this.Def.RPM = true;
			}
			if (this.SFM > 0.0 & this.RPM <= 0)
			{
				double num4 = this.SFM / this.Ideal_SFM / this.HSM_SFM_Factor;
				if (!preset_SPEEDS)
				{
					this.Speed_PC = num4 * 100.0;
				}
				num2 = num4 * 100.0;
				this.RPM = Module1.StI(12.0 * this.Ideal_SFM / this.Effective_Dia / 3.14 * num4);
				this.Def.RPM = true;
			}
			if ((this.SFM <= 0.0 & this.RPM > 0 & this.RPM != currentRPM) || preset_SPEEDS)
			{
				double num4 = (double)this.RPM / (double)currentRPM;
				this.Speed_PC = num4 * 100.0;
				num2 = num4 * 100.0;
				this.Def.SFM = true;
			}
			this.Real_SFM = this.Ideal_SFM * num2 * num / 100.0 * this.HSM_SFM_Factor;
			double currentFEED = this.GetCurrentFEED();
			if (this.IPT == 0.0 & this.FEED == 0.0 & this.Feed_PC > 0.0)
			{
				this.FEED = currentFEED * this.Feed_PC / 100.0;
				this.Def.IPT = true;
			}
			if (this.IPT > 0.0 & this.FEED <= 0.0 & this.IPT != this.Ideal_IPT * this.chip_real_thinning_factor * this.ccf * this.tool_load_feed_factor)
			{
				double num4 = this.IPT / (this.Ideal_IPT * this.chip_real_thinning_factor * this.ccf * this.tool_load_feed_factor);
				this.Feed_PC = num4 * 100.0;
				num3 = num4 * 100.0;
				this.Def.IPT = true;
			}
			if ((this.FEED > 0.0 & this.IPT <= 0.0 & this.FEED != currentFEED) || preset_SPEEDS)
			{
				double num4 = this.FEED / currentFEED;
				this.Feed_PC = num4 * 100.0;
				num3 = num4 * 100.0;
				this.Def.FEED = true;
			}
			this.Real_IPT = this.Ideal_IPT * this.chip_real_thinning_factor * this.ccf * this.tool_load_feed_factor * (num3 / 100.0);
			if (this.RPM < this.Machine.Min_RPM)
			{
				this.RPM = this.Machine.Min_RPM;
				this.Real_SFM = (double)this.RPM / 12.0 * this.Effective_Dia * 3.14;
				this.Def.RPM = true;
			}
			if (this.Machine.Use_Sticky_RPM)
			{
				this.RPM = Module1.DT_Curve_RPM_Close_Point(this.Machine, Module1.StI((double)currentRPM * (num2 / 100.0)), false);
				this.Real_SFM = (double)this.RPM / 12.0 * this.Effective_Dia * 3.14;
				this.Def.RPM = true;
			}
			this.SFM = this.Real_SFM;
			this.IPT = this.Real_IPT;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000C278 File Offset: 0x0000A478
		private void RemoveOverride(Calculation.ErrorTypes et)
		{
			Calculation.<>c__DisplayClass622_0 CS$<>8__locals1 = new Calculation.<>c__DisplayClass622_0();
			CS$<>8__locals1.errorTypes_0 = et;
			this.Override_Arr.RemoveAll(new Predicate<Calculation.override_>(CS$<>8__locals1.method_0));
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000C2B0 File Offset: 0x0000A4B0
		public void RoundValues()
		{
			this.Diameter = Math.Round(this.Diameter, 4);
			this.Stickout = Math.Round(this.Stickout, 4);
			this.Flute_Len = Math.Round(this.Flute_Len, 4);
			this.Ideal_Flute_Len = Math.Round(this.Ideal_Flute_Len, 4);
			this.Helix = Math.Round(this.Helix, 1);
			this.LeadAngle = Math.Round(this.LeadAngle, 1);
			this.Corner_Rad = Math.Round(this.Corner_Rad, 4);
			this.Shank_Dia = Math.Round(this.Shank_Dia, 4);
			this.Shoulder_Len = Math.Round(this.Shoulder_Len, 4);
			this.Shoulder_Dia = Math.Round(this.Shoulder_Dia, 4);
			this.DOC = Math.Round(this.DOC, 4);
			this.WOC = Math.Round(this.WOC, 4);
			this.Depth = Math.Round(this.Depth, 4);
			this.Circle_Dia = Math.Round(this.Circle_Dia, 4);
			this.SFM = Math.Round(this.SFM, 4);
			this.IPT = Math.Round(this.IPT, 4);
			this.FEED = Math.Round(this.FEED, 2);
			this.RPM_Plunge = this.RPM_Plunge;
			this.FEED_Plunge = Math.Round(this.FEED_Plunge, 2);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00002EA8 File Offset: 0x000010A8
		public void ImperialValues()
		{
			UnitConversionService.ImperialValues(this);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00002EB0 File Offset: 0x000010B0
		private void NormalValues()
		{
			UnitConversionService.NormalValues(this);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000C410 File Offset: 0x0000A610
		public void Reset(Calculation.ResetDataAreas area)
		{
			if (area == Calculation.ResetDataAreas.ToolData | area == Calculation.ResetDataAreas.All)
			{
				this.Def.Diameter = true;
				this.Def.Tip_Diameter = true;
				this.Def.Effective_Dia = true;
				this.Def.Flute_N = true;
				this.Def.Stickout = true;
				this.Def.Shoulder_Dia = true;
				this.Def.Shoulder_Len = true;
				this.Def.Ideal_IPT = true;
				this.Def.Ideal_SFM = true;
				this.Def.RPM_Plunge = true;
				this.Def.FEED_Plunge = true;
				this.Def.Flute_Len = true;
				this.Def.Ideal_Flute_Len = true;
				this.Def.Helix = true;
				this.Def.ToolAngle = true;
				this.ToolAngleMode = (Enums.ToolAngleModes)this.Tool_Type.Leadangle_mode;
				this.Def.Corner_Rad = true;
				this.Def.Shank_Dia = true;
				this.Def.Thread_Pitch = true;
				this.Def.Thread_Size = true;
				this.Def.Thread_Form = true;
				this.Tool.Aux_data = "";
				this.Tool.Number = 0;
				this.Tool.Offset_Length = 0;
				this.Tool.Offset_Diameter = 0;
				this.Tool.Location = "";
				this.Tool.Location_1 = "";
				this.Tool.Location_2 = "";
				this.Tool.Location_3 = "";
				this.Tool.Coolant = -1;
				this.Tool.Comment = "";
				this.Tool.Additional_info = "";
			}
			if (area == Calculation.ResetDataAreas.ManufacturerData | area == Calculation.ResetDataAreas.All)
			{
				this.Ideal_IPT = 0.0;
				this.Ideal_SFM = 0.0;
				this.Tool_Max_RPM = 0;
			}
			if (area == Calculation.ResetDataAreas.ToolLimits | area == Calculation.ResetDataAreas.All)
			{
				this.max_deflection_PC = GlobalVariables.AppSettings.Settings.Settings_CMB_deflection_limit;
				this.max_torque_PC = GlobalVariables.AppSettings.Settings.Settings_CMB_torque_limit;
			}
			if (area == Calculation.ResetDataAreas.const_5 | area == Calculation.ResetDataAreas.All)
			{
				this.Speed_PC = GlobalVariables.AppSettings.Settings.Settings_sfm_pc;
				this.Feed_PC = GlobalVariables.AppSettings.Settings.Settings_ipt_pc;
				this.Productivity = Module1.StI(GlobalVariables.AppSettings.Settings.Settings_CMB_tool_performance * 8.0 - 4.0);
			}
			if (area == Calculation.ResetDataAreas.CutData | area == Calculation.ResetDataAreas.All)
			{
				this.Effective_Dia = 0.0;
				this.DOC = 0.0;
				this.DOC_PC = 0.0;
				this.WOC = 0.0;
				this.WOC_PC = 0.0;
				this.WOC_DEG = 0.0;
				this.Slotting = false;
				this.Pilot_Hole = 0.0;
				this.Depth = 0.0;
				this.Peck = 0.0;
				this.Effective_Dia = 0.0;
				this.Circle_Dia = 0.0;
				this.Circle_External = 0;
				this.Chip_Thinning = false;
				this.HSM = false;
				this.Circle_Comp = false;
				this.Thread_Drill_Dia = 0.0;
				this.Thread_PC = 0.0;
				this.StepOver = 0.0;
				this.StepOver_Angle = 90.0;
				this.Cut.Aux_data = "";
				this.Cut.Number = 0;
				this.Cut.Offset_Length = 0;
				this.Cut.Offset_Diameter = 0;
				this.Cut.Coolant = -1;
				this.Cut.Comment = "";
				this.Cut.Additional_info = "";
			}
			if (area == Calculation.ResetDataAreas.MachineData | area == Calculation.ResetDataAreas.All)
			{
				this.Machine = Module1.Get_Machine(0);
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000C824 File Offset: 0x0000AA24
		private void ResetCalculatedFactors()
		{
			this.TopFluteDiameter = 0.0;
			this.chip_real_thinning_factor = 1.0;
			this.chip_radial_real_thinning_factor = 1.0;
			this.chip_axial_real_thinning_factor = 1.0;
			this.ccf = 1.0;
			this.tool_load_feed_factor = 1.0;
			this.helix_factor = 1.0;
			this.Corner_Strength_Factor = 1.0;
			if (this.Speed_PC <= 0.0)
			{
				this.Speed_PC = 100.0;
			}
			if (this.Feed_PC <= 0.0)
			{
				this.Feed_PC = 100.0;
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000C8EC File Offset: 0x0000AAEC
		public bool Calculate(bool preset_SPEEDS)
		{
			if (this.Material != null && this.Material.Id != 227 && (GlobalVariables.HSMA_Licence.License_Level == License_Level_.EMPTY | GlobalVariables.HSMA_Licence.License_Level == License_Level_.Trial_Expired | GlobalVariables.HSMA_Licence.License_Level == License_Level_.Full_Floating_Busy))
			{
				Core.ShowLicenseDialog();
				if (!Core.isLicense())
				{
					this.SetMaterial(227);
				}
			}
			if (GlobalVariables.HSMA_Licence.License_Level == License_Level_.Full_Floating_Expired & this.Machine.Max_HP > GlobalVariables.HSMA_Licence.License_Limit.MaxHP)
			{
				this.Machine.Max_HP = GlobalVariables.HSMA_Licence.License_Limit.MaxHP;
			}
			this.ImperialValues();
			this.ResetCalculatedFactors();
			if (this.SFM == 0.0 & this.IPT == 0.0)
			{
				preset_SPEEDS = false;
			}
			this.Override_Arr = new List<Calculation.override_>();
			this.warning = new List<FieldWarning>();
			this.Feed_Override = null;
			this.SFM_Override = null;
			if (this.Tool_Type.Flute_factor <= 0.0)
			{
				this.Tool_Type.Flute_factor = 1.0;
			}
			try
			{
				switch (this.Tool_Type.Type)
				{
				case Enums.ToolTypeNames.drill:
				case Enums.ToolTypeNames.ream:
				case Enums.ToolTypeNames.csink:
					Calc_Drill.Calculate(this, preset_SPEEDS);
					break;
				case Enums.ToolTypeNames.endmill:
				case Enums.ToolTypeNames.chamfermill:
				case Enums.ToolTypeNames.threadmill:
					Calc_Mill.Calculate(this, preset_SPEEDS);
					break;
				case Enums.ToolTypeNames.turn:
				case Enums.ToolTypeNames.groove:
					Calc_Turn.Calculate(this, preset_SPEEDS);
					break;
				case Enums.ToolTypeNames.tap:
					Calc_Tap.Calculate(this, preset_SPEEDS);
					break;
				}
			}
			catch (Exception ex)
			{
				Core.LogException(ex, true, true);
			}
			this.NormalValues();
			this.WOC = this._WOC;
			return true;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000CAAC File Offset: 0x0000ACAC
		public Calculation Copy()
		{
			Calculation calculation = (Calculation)base.MemberwiseClone();
			calculation.Machine = this.Machine.Copy(false, true);
			calculation.Tool = calculation.Tool.Copy(false, true);
			calculation.Cut = calculation.Cut.Copy(false);
			return calculation;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		public string GetSuggestedToolName()
		{
			if (this.Tool_Type.Type == Enums.ToolTypeNames.tap)
			{
				return string.Join(" ", new string[]
				{
					this.Thread_Size,
					this.Tool_Type.Name,
					this.Tool_Material.Name,
					(this.Coating.Id > Enums.ToolCoatings.None) ? this.Coating.Name : null
				}.Where(new Func<string, bool>(Calculation.<>c.<>c_0.method_0)));
			}
			if (this.Tool_Type.Type == Enums.ToolTypeNames.turn)
			{
				return string.Join(" ", new string[]
				{
					this.Tool_Type.Name,
					this.Tool_Material.Name,
					(this.Coating.Id > Enums.ToolCoatings.None) ? this.Coating.Name : null
				}.Where(new Func<string, bool>(Calculation.<>c.<>c_0.method_1)));
			}
			return string.Join(" ", new string[]
			{
				this.Diameter.ToString() + ((!this.Input_Units_m) ? "\"" : "mm"),
				this.Flute_N.ToString() + "Fl",
				this.Tool_Type.Name,
				this.Tool_Material.Name,
				(this.Coating.Id > Enums.ToolCoatings.None) ? this.Coating.Name : null
			}.Where(new Func<string, bool>(Calculation.<>c.<>c_0.method_2)));
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000CCDC File Offset: 0x0000AEDC
		public string GetSuggestedCutComment()
		{
			string text = Calculation.smethod_1(this.WOC, "WOC", this.WOC_m);
			string text2 = Calculation.smethod_1(this.DOC, "DOC", this.DOC_m);
			string text3 = (this.Depth <= 0.0) ? null : ("Depth " + this.Depth.ToString("0.###", CultureInfo.InvariantCulture) + " " + Calculation.smethod_0(this.DOC_m));
			ToolType tool_Type = this.Tool_Type;
			Enums.ToolTypeNames? toolTypeNames = (tool_Type == null) ? null : new Enums.ToolTypeNames?(tool_Type.Type);
			if (toolTypeNames != null)
			{
				switch (toolTypeNames.GetValueOrDefault())
				{
				case Enums.ToolTypeNames.drill:
					return Calculation.smethod_3("Drilling", new string[]
					{
						text3
					});
				case Enums.ToolTypeNames.ream:
					return Calculation.smethod_3("Reaming", new string[]
					{
						text3
					});
				case Enums.ToolTypeNames.endmill:
					if (!this.Slotting)
					{
						return Calculation.smethod_3("Shoulder milling ", new string[]
						{
							text2,
							text
						});
					}
					return Calculation.smethod_3("Slotting", new string[]
					{
						text2
					});
				case Enums.ToolTypeNames.chamfermill:
					if (this.Tool_Type.Subtype != Enums.ToolSubTypeNames.vbit)
					{
						return Calculation.smethod_3("Chamfering", new string[]
						{
							text2,
							text
						});
					}
					if (this.Slotting)
					{
						return Calculation.smethod_3("Engrave pocket", new string[]
						{
							text2,
							text
						});
					}
					return Calculation.smethod_3("Engrave", new string[]
					{
						text2,
						text
					});
				case Enums.ToolTypeNames.threadmill:
					return Calculation.smethod_3("Thread milling", new string[]
					{
						text2
					});
				case Enums.ToolTypeNames.turn:
					return Calculation.smethod_3("Turning", new string[]
					{
						text2
					});
				case Enums.ToolTypeNames.groove:
					return Calculation.smethod_3("Grooving", new string[]
					{
						text2
					});
				case Enums.ToolTypeNames.tap:
					return Calculation.smethod_3("Tapping", new string[]
					{
						text3
					});
				case Enums.ToolTypeNames.csink:
					return Calculation.smethod_3("Countersinking", new string[]
					{
						text3
					});
				}
			}
			return Calculation.smethod_3("Machining operation", new string[]
			{
				text,
				text2,
				text3
			});
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000CF28 File Offset: 0x0000B128
		public Cut GetCut()
		{
			Cut cut = this.Cut;
			cut.Tool_guid = this.Tool.Guid;
			cut.Tool_id = this.Tool.Id;
			cut.Material_id = this.Material.Id;
			cut.Stickout = this.Stickout;
			cut.Doc = this.DOC;
			cut.Slotting = this.Slotting;
			cut.Depth = this.Depth;
			cut.Peck = this.Peck;
			cut.Pilot_Hole = this.Pilot_Hole;
			cut.Effective_dia = this.Effective_Dia;
			cut.Diameter = this.Diameter;
			cut.Circle_comp = this.Circle_Comp;
			cut.Circle_dia = this.Circle_Dia;
			cut.Circle_external = this.Circle_External;
			cut.Ramp = this.Ramp;
			cut.Rampmilling = this.RampMilling;
			cut.Woc = this.WOC;
			cut.Sfm_adj = this.Speed_PC;
			cut.Ipt_adj = this.Feed_PC;
			cut.Feed = this.FEED;
			cut.Rpm = this.RPM;
			cut.Sfm = this.SFM;
			cut.Ipt = this.IPT;
			cut.Feed_plunge = this.FEED_Plunge;
			cut.Rpm_plunge = this.RPM_Plunge;
			cut.Rpm_plunge_lock = this.RPM_Plunge_Lock;
			cut.Manufacturer_SFM = (this.Def.Ideal_SFM ? 0.0 : this.Ideal_SFM);
			cut.Manufacturer_IPT = (this.Def.Ideal_IPT ? 0.0 : this.Ideal_IPT);
			cut.Tool_maxrpm = this.Tool_Max_RPM;
			cut.Maxdeflection_pc = this.max_deflection_PC;
			cut.Maxtorque_pc = this.max_torque_PC;
			cut.Mrr = this.Gages.MRR;
			cut.Tool_deflection = this.Gages.Tool_Deflection;
			cut.Diameter_m = this.Diameter_m;
			cut.Stickout_m = this.Stickout_m;
			cut.Doc_m = this.DOC_m;
			cut.Woc_m = this.WOC_m;
			cut.Doc_d = this.Def.DOC;
			cut.Woc_d = this.Def.WOC;
			cut.Ipt_m = this.IPT_m;
			cut.Sfm_m = this.SFM_m;
			cut.Ideal_ipt_m = this.Ideal_IPT_m;
			cut.Ideal_sfm_m = this.Ideal_SFM_m;
			cut.Feed_m = this.FEED_m;
			cut.Maxhp_m = this.Max_HP_m;
			cut.Maxfeed_m = this.Max_Feed_m;
			cut.Maxtorque_m = this.Max_Torque_m;
			cut.Input_units_m = this.Input_Units_m;
			cut.Result_units_m = this.Result_Units_m;
			cut.Circle_dia_m = this.Circle_Dia_m;
			cut.Depth_m = this.Depth_m;
			cut.Peck_m = this.Peck_m;
			cut.Pilot_Hole_m = this.Pilot_Hole_m;
			cut.Effective_dia_m = this.Effective_Dia_m;
			cut.Productivity = this.Productivity;
			cut.Machine_id = this.Machine.GUID.ToString();
			cut.Hsm = this.Chip_Thinning;
			cut.Hss = this.HSM;
			cut.Turn_EffectiveDia = this.Turn_EffectiveDia;
			cut.Mrr = this.Gages.MRR;
			if (this.Tool_Type.Type == Enums.ToolTypeNames.tap)
			{
				cut.Thread_pc = this.Thread_PC;
				cut.Thread_drill_dia = this.Thread_Drill_Dia;
				cut.Thread_drill_dia_m = this.Thread_Drill_Dia_m;
			}
			return cut;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
		public Tool GetTool()
		{
			this.Tool.Diameter = this.Diameter;
			this.Tool.Tip_Diameter = this.Tip_Diameter;
			this.Tool.Shank_Dia = this.Shank_Dia;
			this.Tool.Flute_N = this.Flute_N;
			this.Tool.Flute_Len = this.Flute_Len;
			this.Tool.Shoulder_Len = this.Shoulder_Len;
			this.Tool.Shoulder_Dia = this.Shoulder_Dia;
			this.Tool.Shoulder_Tapered = this.Shoulder_Tapered;
			this.Tool.Stickout = this.Stickout;
			this.Tool.Helix_angle = this.Helix;
			this.Tool.Corner_rad = this.Corner_Rad;
			this.Tool.Leadangle = this.LeadAngle;
			this.Tool.Toolangle_mode = this.ToolAngleMode;
			this.Tool.Tool_material_id = this.Tool_Material.Id;
			this.Tool.Tool_type_id = this.Tool_Type.Id;
			this.Tool.Coating_id = this.Coating.Id;
			this.Tool.Rampmilling = this.RampMilling;
			this.Tool.Ramp = this.Ramp;
			this.Tool.Peck = this.Peck;
			this.Tool.Doc = this.DOC;
			this.Tool.Depth = this.Depth;
			this.Tool.Pilot_Hole = this.Pilot_Hole;
			this.Tool.Circle_comp = this.Circle_Comp;
			this.Tool.Hsm = this.Chip_Thinning;
			this.Tool.Hss = this.HSM;
			this.Tool.Circle_dia = this.Circle_Dia;
			this.Tool.Circle_external = this.Circle_External;
			this.Tool.Woc = this.WOC;
			this.Tool.Sfm_adj = this.Speed_PC;
			this.Tool.Ipt_adj = this.Feed_PC;
			this.Tool.Tool_maxrpm = this.Tool_Max_RPM;
			this.Tool.Maxdeflection_pc = this.max_deflection_PC;
			this.Tool.Maxtorque_pc = this.max_torque_PC;
			this.Tool.Productivity = this.Productivity;
			this.Tool.Diameter_m = this.Diameter_m;
			this.Tool.Tip_Diameter_m = this.Tip_Diameter_m;
			this.Tool.Shank_Dia_m = this.Shank_Dia_m;
			this.Tool.Flute_len_m = this.Flute_Len_m;
			this.Tool.Shoulder_Dia_m = this.Shoulder_Dia_m;
			this.Tool.Shoulder_len_m = this.Shoulder_Len_m;
			this.Tool.Stickout_m = this.Stickout_m;
			this.Tool.Corner_rad_m = this.Corner_Rad_m;
			this.Tool.Doc_m = this.DOC_m;
			this.Tool.Woc_m = this.WOC_m;
			this.Tool.Ipt_m = this.IPT_m;
			this.Tool.Sfm_m = this.SFM_m;
			this.Tool.Feed_m = this.FEED_m;
			this.Tool.Input_units_m = this.Input_Units_m;
			this.Tool.Result_units_m = this.Result_Units_m;
			this.Tool.Circle_dia_m = this.Circle_Dia_m;
			this.Tool.Depth_m = this.Depth_m;
			this.Tool.Peck_m = this.Peck_m;
			this.Tool.Pilot_Hole_m = this.Pilot_Hole_m;
			this.Tool.Rating = -1;
			if (this.Tool_Type.Type == Enums.ToolTypeNames.tap)
			{
				this.Tool.Thread_form = this.Thread_Form;
				this.Tool.Thread_size = this.Thread_Size;
				this.Tool.Thread_pitch = this.Thread_Pitch;
				this.Tool.Thread_pitch_m = this.Thread_Pitch_m;
			}
			else
			{
				this.Tool.Thread_form = null;
				this.Tool.Thread_size = null;
				this.Tool.Thread_pitch = 0.0;
				this.Tool.Thread_pitch_m = false;
				if (this.Tool_Type.Type == Enums.ToolTypeNames.threadmill)
				{
					this.Tool.Thread_pitch = this.Thread_Pitch;
					this.Tool.Thread_pitch_m = this.Thread_Pitch_m;
				}
			}
			return this.Tool;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000D794 File Offset: 0x0000B994
		public void SetTool(Tool tool)
		{
			tool = tool.Copy(false, true);
			this.Reset(Calculation.ResetDataAreas.ToolData);
			this.Tool = tool;
			this.Def.resetAll();
			this.Ideal_IPT = -1.0;
			this.Ideal_SFM = -1.0;
			ToolMaterial toolMaterial = GlobalVariables.MainDB.GetToolMaterial(tool.Tool_material_id);
			if (toolMaterial == null)
			{
				Interaction.MsgBox(string.Format("Warning: Tried to load an non-existing Tool Material '{0}' .\r\nPerhaps this Tool was saved on a newer version of HSMAdvisor?\r\nTool parameters were was not loaded", tool.Tool_material_id), MsgBoxStyle.Exclamation, LanguageModule.Lang("LNG_Error", null));
				toolMaterial = GlobalVariables.MainDB.ToolMaterials[0];
			}
			this.Tool_Material = toolMaterial.Copy<ToolMaterial>();
			ToolType toolType = GlobalVariables.MainDB.GetToolType(tool.Tool_type_id);
			if (toolType == null)
			{
				Interaction.MsgBox(string.Format("Warning: Tried to load an non-existing Tool Type '{0}' .\r\nPerhaps this Tool was saved on a newer version of HSMAdvisor?\r\nTool parameters were was not loaded", tool.Tool_type_id), MsgBoxStyle.Exclamation, LanguageModule.Lang("LNG_Error", null));
				toolType = GlobalVariables.MainDB.ToolTypes[0];
			}
			this.Tool_Type = toolType.Copy<ToolType>();
			ToolCoating toolCoating = GlobalVariables.MainDB.GetToolCoating(tool.Coating_id);
			if (toolCoating == null)
			{
				Interaction.MsgBox(string.Format("Warning: Tried to load an non-existing Coating '{0}' .\r\nPerhaps this Tool was saved on a newer version of HSMAdvisor?\r\nTool parameters were was not loaded", tool.Coating_id), MsgBoxStyle.Exclamation, LanguageModule.Lang("LNG_Error", null));
				toolCoating = GlobalVariables.MainDB.ToolCoatings[0];
			}
			this.Coating = toolCoating.Copy<ToolCoating>();
			this.Diameter = tool.Diameter;
			this.Tip_Diameter = tool.Tip_Diameter;
			this.Shank_Dia = tool.Shank_Dia;
			this.Corner_Rad = tool.Corner_rad;
			this.Flute_N = tool.Flute_N;
			this.Flute_Len = tool.Flute_Len;
			this.Shoulder_Len = tool.Shoulder_Len;
			this.Shoulder_Dia = tool.Shoulder_Dia;
			this.Shoulder_Tapered = tool.Shoulder_Tapered;
			this.Helix = tool.Helix_angle;
			this.Stickout = tool.Stickout;
			this.LeadAngle = tool.Leadangle;
			if (this.Tool_Type.Id == Enums.ToolTypes.ChamferMill && this.LeadAngle == 90.0)
			{
				this.LeadAngle = 45.0;
			}
			this.ToolAngleMode = tool.Toolangle_mode;
			this.IPR_Mode = this.Tool_Type.Ipr_mode;
			this.Tool_Max_RPM = tool.Tool_maxrpm;
			this.Productivity = tool.Productivity;
			if (this.Productivity < 0)
			{
				this.Productivity = Module1.StI(GlobalVariables.AppSettings.Settings.Settings_CMB_tool_performance * 8.0 - 4.0);
			}
			this.Chip_Thinning = tool.Hsm;
			this.HSM = tool.Hss;
			this.Thread_Form = tool.Thread_form;
			this.Thread_Size = tool.Thread_size;
			this.Thread_Pitch = tool.Thread_pitch;
			this.Thread_Pitch_m = tool.Thread_pitch_m;
			this.Thread_Drill_Dia = tool.Thread_drill_dia;
			this.Thread_Drill_Dia_m = tool.Thread_drill_dia_m;
			if (this.Cut.Offset_Diameter == 0)
			{
				this.Cut.Offset_Diameter = this.Tool.Offset_Diameter;
			}
			if (this.Cut.Offset_Length == 0)
			{
				this.Cut.Offset_Length = this.Tool.Offset_Length;
			}
			if (this.Cut.Number == 0)
			{
				this.Cut.Number = this.Tool.Number;
			}
			this.Speed_PC = tool.Sfm_adj;
			this.Feed_PC = tool.Ipt_adj;
			if (this.Speed_PC == 0.0)
			{
				this.Speed_PC = 100.0;
			}
			if (this.Feed_PC == 0.0)
			{
				this.Feed_PC = 100.0;
			}
			this.max_deflection_PC = tool.Maxdeflection_pc;
			this.max_torque_PC = tool.Maxtorque_pc;
			if (this.max_deflection_PC < 0.0)
			{
				this.max_deflection_PC = GlobalVariables.AppSettings.Settings.Settings_CMB_deflection_limit;
			}
			if (this.max_torque_PC < 0.0)
			{
				this.max_torque_PC = GlobalVariables.AppSettings.Settings.Settings_CMB_deflection_limit;
			}
			this.Diameter_m = tool.Diameter_m;
			this.Tip_Diameter_m = tool.Tip_Diameter_m;
			this.Shank_Dia_m = tool.Shank_Dia_m;
			this.Flute_Len_m = tool.Flute_len_m;
			this.Shoulder_Len_m = tool.Shoulder_len_m;
			this.Shoulder_Dia_m = tool.Shoulder_Dia_m;
			this.Stickout_m = tool.Stickout_m;
			this.Corner_Rad_m = tool.Corner_rad_m;
			this.Pilot_Hole_m = tool.Pilot_Hole_m;
			this.IPT_m = tool.Ipt_m;
			this.SFM_m = tool.Sfm_m;
			this.FEED_m = tool.Feed_m;
			this.Input_Units_m = tool.Input_units_m;
			this.Result_Units_m = tool.Result_units_m;
			this.Ideal_IPT_m = this.Input_Units_m;
			this.Ideal_SFM_m = this.Input_Units_m;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		public void SetCut(Cut c, bool LoadMachineProfile = false)
		{
			c = c.Copy(false);
			this.Material = GlobalVariables.MainDB.GetMaterial(c.Material_id);
			if (this.Material == null)
			{
				Interaction.MsgBox(string.Format("Warning: Tried to load an non-existing material '{0}'.\r\nPerhaps this Cut was saved on a newer version of HSMAdvisor?\r\nCut parameters were was not loaded", c.Material_id), MsgBoxStyle.Exclamation, LanguageModule.Lang("LNG_Error", null));
				this.Material = GlobalVariables.MainDB.Materials[0];
			}
			this.Material = this.Material.Copy<Material>();
			this.Cut = c;
			this.Stickout = c.Stickout;
			this.DOC_m = c.Doc_m;
			this.WOC_m = c.Woc_m;
			this.Def.DOC = c.Doc_d;
			this.Def.WOC = c.Woc_d;
			this.DOC = c.Doc;
			this.WOC = c.Woc;
			this.Slotting = c.Slotting;
			this.RPM = c.Rpm;
			this.FEED = c.Feed;
			this.SFM = c.Sfm;
			this.IPT = c.Ipt;
			this.RPM_Plunge = c.Rpm_plunge;
			this.RPM_Plunge_Lock = c.Rpm_plunge_lock;
			this.FEED_Plunge = c.Feed_plunge;
			this.Ideal_SFM = c.Manufacturer_SFM;
			this.Ideal_IPT = c.Manufacturer_IPT;
			if (c.Diameter > 0.0)
			{
				this.Diameter = c.Diameter;
			}
			this.Depth = c.Depth;
			this.Effective_Dia = c.Effective_dia;
			this.Pilot_Hole = c.Pilot_Hole;
			this.Thread_PC = c.Thread_pc;
			this.Thread_Drill_Dia = c.Thread_drill_dia;
			this.Thread_Drill_Dia_m = c.Thread_drill_dia_m;
			this.Circle_Comp = c.Circle_comp;
			this.Circle_Dia = c.Circle_dia;
			this.Circle_External = c.Circle_external;
			this.Ramp = c.Ramp;
			this.RampMilling = c.Rampmilling;
			this.Diameter_m = c.Diameter_m;
			this.Stickout_m = c.Stickout_m;
			this.IPT_m = c.Ipt_m;
			this.SFM_m = c.Sfm_m;
			this.Depth_m = c.Depth_m;
			this.Effective_Dia_m = c.Effective_dia_m;
			this.Pilot_Hole_m = c.Pilot_Hole_m;
			this.Circle_Dia_m = c.Circle_dia_m;
			this.Ideal_IPT_m = c.Ideal_ipt_m;
			this.Ideal_SFM_m = c.Ideal_sfm_m;
			this.FEED_m = c.Feed_m;
			this.Input_Units_m = c.Input_units_m;
			this.Result_Units_m = c.Result_units_m;
			this.Chip_Thinning = c.Hsm;
			this.HSM = c.Hss;
			this.Turn_EffectiveDia = c.Turn_EffectiveDia;
			Machine machine = Module1.Get_Machine(c.Machine_id);
			if (machine != null && machine.Id != 0 && LoadMachineProfile)
			{
				this.Max_HP_m = c.Maxhp_m;
				this.Max_Feed_m = c.Maxfeed_m;
				this.Max_Torque_m = c.Maxtorque_m;
				this.SetMachine(machine.GUID.ToString());
			}
			this.max_deflection_PC = c.Maxdeflection_pc;
			this.max_torque_PC = c.Maxtorque_pc;
			this.Productivity = c.Productivity;
			this.Speed_PC = c.Sfm_adj;
			this.Feed_PC = c.Ipt_adj;
			if (this.Speed_PC == 0.0)
			{
				this.Speed_PC = 100.0;
			}
			if (this.Feed_PC == 0.0)
			{
				this.Feed_PC = 100.0;
			}
			this.Tool_Max_RPM = c.Tool_maxrpm;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		[CompilerGenerated]
		internal static string smethod_0(bool isMetric)
		{
			if (isMetric)
			{
				return "mm";
			}
			return "in";
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000E0BC File Offset: 0x0000C2BC
		[CompilerGenerated]
		internal static string smethod_1(double v, string label, bool isMetric)
		{
			if (v > 0.0)
			{
				return string.Concat(new string[]
				{
					label,
					" ",
					v.ToString("0.###", CultureInfo.InvariantCulture),
					" ",
					Calculation.smethod_0(isMetric)
				});
			}
			return null;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002EB8 File Offset: 0x000010B8
		[CompilerGenerated]
		internal static string smethod_2(params string[] parts)
		{
			return string.Join(", ", parts.Where(new Func<string, bool>(Calculation.<>c.<>c_0.method_3)));
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000E114 File Offset: 0x0000C314
		[CompilerGenerated]
		internal static string smethod_3(string op, params string[] details)
		{
			string text = Calculation.smethod_2(details);
			if (!string.IsNullOrEmpty(text))
			{
				return op + " (" + text + ")";
			}
			return op;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000E148 File Offset: 0x0000C348
		static Calculation()
		{
			LicenseManager.Validate(typeof(Calculation));
		}

		// Token: 0x04000008 RID: 8
		private Tool _tool;

		// Token: 0x04000009 RID: 9
		private Cut _cut;

		// Token: 0x0400003E RID: 62
		private double _WOC_PC;

		// Token: 0x04000040 RID: 64
		private double _WOC_DEG;

		// Token: 0x04000041 RID: 65
		internal double _WOC;

		// Token: 0x0400008A RID: 138
		private string newPropertyValue;

		// Token: 0x0400008B RID: 139
		public int Source;

		// Token: 0x02000005 RID: 5
		[LicenseProvider(typeof(Class41))]
		public class DFields
		{
			// Token: 0x0600017B RID: 379 RVA: 0x0000E168 File Offset: 0x0000C368
			public void resetAll()
			{
				this.Diameter = false;
				this.Tip_Diameter = false;
				this.Flute_N = false;
				this.Stickout = false;
				this.Flute_Len = false;
				this.Ideal_Flute_Len = false;
				this.Helix = false;
				this.ToolAngle = false;
				this.Corner_Rad = false;
				this.Shank_Dia = false;
				this.DOC = false;
				this.WOC = false;
				this.Shoulder_Len = false;
				this.Shoulder_Dia = false;
				this.Depth = false;
				this.Peck = false;
				this.Pilot_Hole = false;
				this.Circle_Dia = false;
				this.Circle_External = false;
				this.SFM = false;
				this.IPT = false;
				this.RPM = false;
				this.FEED = false;
				this.RPM_Plunge = false;
				this.FEED_Plunge = false;
				this.Ideal_SFM = false;
				this.Ideal_IPT = false;
			}

			// Token: 0x0600017C RID: 380 RVA: 0x0000E234 File Offset: 0x0000C434
			public void resetCut()
			{
				this.Stickout = false;
				this.Flute_Len = false;
				this.DOC = false;
				this.WOC = false;
				this.Depth = false;
				this.Circle_Dia = false;
				this.Circle_External = false;
				this.SFM = false;
				this.IPT = false;
				this.RPM = false;
				this.FEED = false;
				this.RPM_Plunge = false;
				this.FEED_Plunge = false;
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x0600017D RID: 381 RVA: 0x00002EE9 File Offset: 0x000010E9
			// (set) Token: 0x0600017E RID: 382 RVA: 0x00002EF1 File Offset: 0x000010F1
			public bool Shoulder_Dia { get; set; }

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x0600017F RID: 383 RVA: 0x00002EFA File Offset: 0x000010FA
			// (set) Token: 0x06000180 RID: 384 RVA: 0x00002F02 File Offset: 0x00001102
			public bool Diameter { get; set; }

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x06000181 RID: 385 RVA: 0x00002F0B File Offset: 0x0000110B
			// (set) Token: 0x06000182 RID: 386 RVA: 0x00002F13 File Offset: 0x00001113
			public bool Tip_Diameter { get; set; }

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000183 RID: 387 RVA: 0x00002F1C File Offset: 0x0000111C
			// (set) Token: 0x06000184 RID: 388 RVA: 0x00002F24 File Offset: 0x00001124
			public bool Effective_Dia { get; set; }

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000185 RID: 389 RVA: 0x00002F2D File Offset: 0x0000112D
			// (set) Token: 0x06000186 RID: 390 RVA: 0x00002F35 File Offset: 0x00001135
			public bool Flute_N { get; set; }

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x06000187 RID: 391 RVA: 0x00002F3E File Offset: 0x0000113E
			// (set) Token: 0x06000188 RID: 392 RVA: 0x00002F46 File Offset: 0x00001146
			public bool Stickout { get; set; }

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000189 RID: 393 RVA: 0x00002F4F File Offset: 0x0000114F
			// (set) Token: 0x0600018A RID: 394 RVA: 0x00002F57 File Offset: 0x00001157
			public bool Flute_Len { get; set; }

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600018B RID: 395 RVA: 0x00002F60 File Offset: 0x00001160
			// (set) Token: 0x0600018C RID: 396 RVA: 0x00002F68 File Offset: 0x00001168
			public bool Ideal_Flute_Len { get; set; }

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x0600018D RID: 397 RVA: 0x00002F71 File Offset: 0x00001171
			// (set) Token: 0x0600018E RID: 398 RVA: 0x00002F79 File Offset: 0x00001179
			public bool Shoulder_Len { get; set; }

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x0600018F RID: 399 RVA: 0x00002F82 File Offset: 0x00001182
			// (set) Token: 0x06000190 RID: 400 RVA: 0x00002F8A File Offset: 0x0000118A
			public bool Helix { get; set; }

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000191 RID: 401 RVA: 0x00002F93 File Offset: 0x00001193
			// (set) Token: 0x06000192 RID: 402 RVA: 0x00002F9B File Offset: 0x0000119B
			public bool ToolAngle { get; set; }

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000193 RID: 403 RVA: 0x00002FA4 File Offset: 0x000011A4
			// (set) Token: 0x06000194 RID: 404 RVA: 0x00002FAC File Offset: 0x000011AC
			public bool ToolAngleMode { get; set; }

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x06000195 RID: 405 RVA: 0x00002FB5 File Offset: 0x000011B5
			// (set) Token: 0x06000196 RID: 406 RVA: 0x00002FBD File Offset: 0x000011BD
			public bool IPR_Mode { get; set; }

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x06000197 RID: 407 RVA: 0x00002FC6 File Offset: 0x000011C6
			// (set) Token: 0x06000198 RID: 408 RVA: 0x00002FCE File Offset: 0x000011CE
			public bool Corner_Rad { get; set; }

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x06000199 RID: 409 RVA: 0x00002FD7 File Offset: 0x000011D7
			// (set) Token: 0x0600019A RID: 410 RVA: 0x00002FDF File Offset: 0x000011DF
			public bool Shank_Dia { get; set; }

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x0600019B RID: 411 RVA: 0x00002FE8 File Offset: 0x000011E8
			// (set) Token: 0x0600019C RID: 412 RVA: 0x00002FF0 File Offset: 0x000011F0
			public bool DOC { get; set; }

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x0600019D RID: 413 RVA: 0x00002FF9 File Offset: 0x000011F9
			// (set) Token: 0x0600019E RID: 414 RVA: 0x00003001 File Offset: 0x00001201
			public bool Depth { get; set; }

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x0600019F RID: 415 RVA: 0x0000300A File Offset: 0x0000120A
			// (set) Token: 0x060001A0 RID: 416 RVA: 0x00003012 File Offset: 0x00001212
			public bool Peck { get; set; }

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000301B File Offset: 0x0000121B
			// (set) Token: 0x060001A2 RID: 418 RVA: 0x00003023 File Offset: 0x00001223
			public bool Pilot_Hole { get; set; }

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000302C File Offset: 0x0000122C
			// (set) Token: 0x060001A4 RID: 420 RVA: 0x00003034 File Offset: 0x00001234
			public bool Thread_Form { get; set; }

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000303D File Offset: 0x0000123D
			// (set) Token: 0x060001A6 RID: 422 RVA: 0x00003045 File Offset: 0x00001245
			public bool Thread_Size { get; set; }

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000304E File Offset: 0x0000124E
			// (set) Token: 0x060001A8 RID: 424 RVA: 0x00003056 File Offset: 0x00001256
			public bool Thread_Pitch { get; set; }

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000305F File Offset: 0x0000125F
			// (set) Token: 0x060001AA RID: 426 RVA: 0x00003067 File Offset: 0x00001267
			public bool Thread_PC { get; set; }

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x060001AB RID: 427 RVA: 0x00003070 File Offset: 0x00001270
			// (set) Token: 0x060001AC RID: 428 RVA: 0x00003078 File Offset: 0x00001278
			public bool Thread_PC_Ideal { get; set; }

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x060001AD RID: 429 RVA: 0x00003081 File Offset: 0x00001281
			// (set) Token: 0x060001AE RID: 430 RVA: 0x00003089 File Offset: 0x00001289
			public bool Thread_Drill_Dia { get; set; }

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x060001AF RID: 431 RVA: 0x00003092 File Offset: 0x00001292
			// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000309A File Offset: 0x0000129A
			public bool Ramp { get; set; }

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x060001B1 RID: 433 RVA: 0x000030A3 File Offset: 0x000012A3
			// (set) Token: 0x060001B2 RID: 434 RVA: 0x000030AB File Offset: 0x000012AB
			public bool WOC { get; set; }

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060001B3 RID: 435 RVA: 0x000030B4 File Offset: 0x000012B4
			// (set) Token: 0x060001B4 RID: 436 RVA: 0x000030BC File Offset: 0x000012BC
			public bool StepOver { get; set; }

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060001B5 RID: 437 RVA: 0x000030C5 File Offset: 0x000012C5
			// (set) Token: 0x060001B6 RID: 438 RVA: 0x000030CD File Offset: 0x000012CD
			public bool StepOver_Angle { get; set; }

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x060001B7 RID: 439 RVA: 0x000030D6 File Offset: 0x000012D6
			// (set) Token: 0x060001B8 RID: 440 RVA: 0x000030DE File Offset: 0x000012DE
			public bool RampMilling { get; set; }

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x060001B9 RID: 441 RVA: 0x000030E7 File Offset: 0x000012E7
			// (set) Token: 0x060001BA RID: 442 RVA: 0x000030EF File Offset: 0x000012EF
			public bool Ramp_Factor { get; set; }

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x060001BB RID: 443 RVA: 0x000030F8 File Offset: 0x000012F8
			// (set) Token: 0x060001BC RID: 444 RVA: 0x00003100 File Offset: 0x00001300
			public bool Circle_Comp { get; set; }

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x060001BD RID: 445 RVA: 0x00003109 File Offset: 0x00001309
			// (set) Token: 0x060001BE RID: 446 RVA: 0x00003111 File Offset: 0x00001311
			public bool Circle_Comp_Factor { get; set; }

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x060001BF RID: 447 RVA: 0x0000311A File Offset: 0x0000131A
			// (set) Token: 0x060001C0 RID: 448 RVA: 0x00003122 File Offset: 0x00001322
			public bool Circle_Dia { get; set; }

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000312B File Offset: 0x0000132B
			// (set) Token: 0x060001C2 RID: 450 RVA: 0x00003133 File Offset: 0x00001333
			public bool Circle_Dia_m { get; set; }

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000313C File Offset: 0x0000133C
			// (set) Token: 0x060001C4 RID: 452 RVA: 0x00003144 File Offset: 0x00001344
			public bool Circle_External { get; set; }

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000314D File Offset: 0x0000134D
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x00003155 File Offset: 0x00001355
			public bool Circle_Tool_Rad_Comp { get; set; }

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000315E File Offset: 0x0000135E
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x00003166 File Offset: 0x00001366
			public bool RPM { get; set; }

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000316F File Offset: 0x0000136F
			// (set) Token: 0x060001CA RID: 458 RVA: 0x00003177 File Offset: 0x00001377
			public bool FEED { get; set; }

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060001CB RID: 459 RVA: 0x00003180 File Offset: 0x00001380
			// (set) Token: 0x060001CC RID: 460 RVA: 0x00003188 File Offset: 0x00001388
			public bool SFM { get; set; }

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060001CD RID: 461 RVA: 0x00003191 File Offset: 0x00001391
			// (set) Token: 0x060001CE RID: 462 RVA: 0x00003199 File Offset: 0x00001399
			public bool IPT { get; set; }

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060001CF RID: 463 RVA: 0x000031A2 File Offset: 0x000013A2
			// (set) Token: 0x060001D0 RID: 464 RVA: 0x000031AA File Offset: 0x000013AA
			public bool RPM_Plunge { get; set; }

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060001D1 RID: 465 RVA: 0x000031B3 File Offset: 0x000013B3
			// (set) Token: 0x060001D2 RID: 466 RVA: 0x000031BB File Offset: 0x000013BB
			public bool FEED_Plunge { get; set; }

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060001D3 RID: 467 RVA: 0x000031C4 File Offset: 0x000013C4
			// (set) Token: 0x060001D4 RID: 468 RVA: 0x000031CC File Offset: 0x000013CC
			public bool Ideal_SFM { get; set; }

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x060001D5 RID: 469 RVA: 0x000031D5 File Offset: 0x000013D5
			// (set) Token: 0x060001D6 RID: 470 RVA: 0x000031DD File Offset: 0x000013DD
			public bool Ideal_IPT { get; set; }

			// Token: 0x060001D8 RID: 472 RVA: 0x0000E2B0 File Offset: 0x0000C4B0
			static DFields()
			{
				LicenseManager.Validate(typeof(Calculation.DFields));
			}
		}

		// Token: 0x02000006 RID: 6
		[LicenseProvider(typeof(Class41))]
		public class Gages_
		{
			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x060001D9 RID: 473 RVA: 0x000031E6 File Offset: 0x000013E6
			// (set) Token: 0x060001DA RID: 474 RVA: 0x000031EE File Offset: 0x000013EE
			public double Power { get; set; }

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x060001DB RID: 475 RVA: 0x000031F7 File Offset: 0x000013F7
			// (set) Token: 0x060001DC RID: 476 RVA: 0x000031FF File Offset: 0x000013FF
			public double PlungePower { get; set; }

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x060001DD RID: 477 RVA: 0x00003208 File Offset: 0x00001408
			// (set) Token: 0x060001DE RID: 478 RVA: 0x00003210 File Offset: 0x00001410
			public double Power_PC { get; set; }

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x060001DF RID: 479 RVA: 0x00003219 File Offset: 0x00001419
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x00003221 File Offset: 0x00001421
			public double MRR { get; set; }

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000322A File Offset: 0x0000142A
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x00003232 File Offset: 0x00001432
			public double PlungeMRR { get; set; }

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000323B File Offset: 0x0000143B
			// (set) Token: 0x060001E4 RID: 484 RVA: 0x00003243 File Offset: 0x00001443
			public double Torque { get; set; }

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000324C File Offset: 0x0000144C
			// (set) Token: 0x060001E6 RID: 486 RVA: 0x00003254 File Offset: 0x00001454
			public double Torque_PC { get; set; }

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000325D File Offset: 0x0000145D
			// (set) Token: 0x060001E8 RID: 488 RVA: 0x00003265 File Offset: 0x00001465
			public double Tool_Life_PC { get; set; }

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000326E File Offset: 0x0000146E
			// (set) Token: 0x060001EA RID: 490 RVA: 0x00003276 File Offset: 0x00001476
			public double Tool_Life { get; set; }

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x060001EB RID: 491 RVA: 0x0000327F File Offset: 0x0000147F
			// (set) Token: 0x060001EC RID: 492 RVA: 0x00003287 File Offset: 0x00001487
			public double Tool_Torque_PC { get; set; }

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x060001ED RID: 493 RVA: 0x00003290 File Offset: 0x00001490
			// (set) Token: 0x060001EE RID: 494 RVA: 0x00003298 File Offset: 0x00001498
			public double Tool_Force { get; set; }

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x060001EF RID: 495 RVA: 0x000032A1 File Offset: 0x000014A1
			// (set) Token: 0x060001F0 RID: 496 RVA: 0x000032A9 File Offset: 0x000014A9
			public double Tool_Deflection_PC { get; set; }

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x000032B2 File Offset: 0x000014B2
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x000032BA File Offset: 0x000014BA
			public double Tool_Deflection { get; set; }

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060001F3 RID: 499 RVA: 0x000032C3 File Offset: 0x000014C3
			// (set) Token: 0x060001F4 RID: 500 RVA: 0x000032CB File Offset: 0x000014CB
			public double Tool_Max_Torque { get; set; }

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x000032D4 File Offset: 0x000014D4
			// (set) Token: 0x060001F6 RID: 502 RVA: 0x000032DC File Offset: 0x000014DC
			public double Tool_Max_Deflection { get; set; }

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060001F7 RID: 503 RVA: 0x000032E5 File Offset: 0x000014E5
			// (set) Token: 0x060001F8 RID: 504 RVA: 0x000032ED File Offset: 0x000014ED
			public double Machine_Force_PC { get; set; }

			// Token: 0x060001FA RID: 506 RVA: 0x0000E2D0 File Offset: 0x0000C4D0
			static Gages_()
			{
				LicenseManager.Validate(typeof(Calculation.Gages_));
			}
		}

		// Token: 0x02000007 RID: 7
		public struct Cam_
		{
			// Token: 0x040000C9 RID: 201
			public bool enabled;

			// Token: 0x040000CA RID: 202
			public string ToolType;

			// Token: 0x040000CB RID: 203
			public string ToolPathType;

			// Token: 0x040000CC RID: 204
			public string ToolPathSubType;
		}

		// Token: 0x02000008 RID: 8
		public struct Stock_
		{
			// Token: 0x040000CD RID: 205
			public int Qty;

			// Token: 0x040000CE RID: 206
			public int MinQty;

			// Token: 0x040000CF RID: 207
			public int MaxQty;

			// Token: 0x040000D0 RID: 208
			public int OnOrderQty;

			// Token: 0x040000D1 RID: 209
			public int OrderQty;

			// Token: 0x040000D2 RID: 210
			public double Price;

			// Token: 0x040000D3 RID: 211
			public string Currency;

			// Token: 0x040000D4 RID: 212
			public int Received;
		}

		// Token: 0x02000009 RID: 9
		[LicenseProvider(typeof(Class41))]
		public enum CoolantTypes
		{
			// Token: 0x040000D6 RID: 214
			NotSet = -1,
			// Token: 0x040000D7 RID: 215
			None,
			// Token: 0x040000D8 RID: 216
			AirBlast,
			// Token: 0x040000D9 RID: 217
			Mist,
			// Token: 0x040000DA RID: 218
			Flood,
			// Token: 0x040000DB RID: 219
			CTS
		}

		// Token: 0x0200000A RID: 10
		[LicenseProvider(typeof(Class41))]
		public enum ResetDataAreas
		{
			// Token: 0x040000DD RID: 221
			All,
			// Token: 0x040000DE RID: 222
			ToolData,
			// Token: 0x040000DF RID: 223
			ManufacturerData,
			// Token: 0x040000E0 RID: 224
			CutData,
			// Token: 0x040000E1 RID: 225
			MachineData,
			// Token: 0x040000E2 RID: 226
			const_5,
			// Token: 0x040000E3 RID: 227
			ToolLimits
		}

		// Token: 0x0200000B RID: 11
		[LicenseProvider(typeof(Class41))]
		public enum ErrorTypes
		{
			// Token: 0x040000E5 RID: 229
			NoError,
			// Token: 0x040000E6 RID: 230
			MachineMaxRpm,
			// Token: 0x040000E7 RID: 231
			MachineMinRpm,
			// Token: 0x040000E8 RID: 232
			ToolMaxRpm,
			// Token: 0x040000E9 RID: 233
			MachineMaxFeed,
			// Token: 0x040000EA RID: 234
			MachineMaxTorque,
			// Token: 0x040000EB RID: 235
			MachineMaxPower,
			// Token: 0x040000EC RID: 236
			MachineMaxPowerCurve,
			// Token: 0x040000ED RID: 237
			ToolMaxDeflection,
			// Token: 0x040000EE RID: 238
			ToolMaxTorque,
			// Token: 0x040000EF RID: 239
			ToolCriticalRPM,
			// Token: 0x040000F0 RID: 240
			MachineMaxTapRpm,
			// Token: 0x040000F1 RID: 241
			MachineMaxCuttingForce,
			// Token: 0x040000F2 RID: 242
			MachineMaxPowerToolEngagement,
			// Token: 0x040000F3 RID: 243
			ThreadMillMinCircleDia
		}

		// Token: 0x0200000C RID: 12
		[LicenseProvider(typeof(Class41))]
		public class override_
		{
			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x060001FB RID: 507 RVA: 0x000032F6 File Offset: 0x000014F6
			// (set) Token: 0x060001FC RID: 508 RVA: 0x000032FE File Offset: 0x000014FE
			public Calculation.ErrorTypes ErrCode { get; set; }

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x060001FD RID: 509 RVA: 0x00003307 File Offset: 0x00001507
			// (set) Token: 0x060001FE RID: 510 RVA: 0x0000330F File Offset: 0x0000150F
			public double @override { get; set; }

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x060001FF RID: 511 RVA: 0x00003318 File Offset: 0x00001518
			// (set) Token: 0x06000200 RID: 512 RVA: 0x00003320 File Offset: 0x00001520
			public bool recalc { get; set; }

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06000201 RID: 513 RVA: 0x00003329 File Offset: 0x00001529
			// (set) Token: 0x06000202 RID: 514 RVA: 0x00003331 File Offset: 0x00001531
			public string Err { get; set; }

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x06000203 RID: 515 RVA: 0x0000333A File Offset: 0x0000153A
			// (set) Token: 0x06000204 RID: 516 RVA: 0x00003342 File Offset: 0x00001542
			public string remedy { get; set; }

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x06000205 RID: 517 RVA: 0x0000334B File Offset: 0x0000154B
			// (set) Token: 0x06000206 RID: 518 RVA: 0x00003353 File Offset: 0x00001553
			public bool sfm { get; set; }

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000207 RID: 519 RVA: 0x0000335C File Offset: 0x0000155C
			// (set) Token: 0x06000208 RID: 520 RVA: 0x00003364 File Offset: 0x00001564
			public bool feed { get; set; }

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000209 RID: 521 RVA: 0x0000336D File Offset: 0x0000156D
			// (set) Token: 0x0600020A RID: 522 RVA: 0x00003375 File Offset: 0x00001575
			public bool doc { get; set; }

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x0600020B RID: 523 RVA: 0x0000337E File Offset: 0x0000157E
			// (set) Token: 0x0600020C RID: 524 RVA: 0x00003386 File Offset: 0x00001586
			public bool woc { get; set; }

			// Token: 0x0600020E RID: 526 RVA: 0x0000E2F0 File Offset: 0x0000C4F0
			static override_()
			{
				LicenseManager.Validate(typeof(Calculation.override_));
			}
		}
	}
}
