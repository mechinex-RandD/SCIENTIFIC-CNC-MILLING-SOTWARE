using System;
using System.Xml.Serialization;
using HSMAdvisorDatabase.ToolDataBase;
using Newtonsoft.Json;

namespace HSMAdvisorDatabase.MainDataBase
{
	// Token: 0x0200002D RID: 45
	public class ToolMaterial
	{
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0000911E File Offset: 0x0000731E
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x00009126 File Offset: 0x00007326
		[XmlIgnore]
		public string Name_Translated { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0000912F File Offset: 0x0000732F
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x00009137 File Offset: 0x00007337
		[XmlElement(ElementName = "name")]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00009140 File Offset: 0x00007340
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x00009148 File Offset: 0x00007348
		[XmlElement(ElementName = "id")]
		[JsonProperty(PropertyName = "id")]
		public string _Id { get; set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00009151 File Offset: 0x00007351
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00009164 File Offset: 0x00007364
		[XmlIgnore]
		[JsonIgnore]
		public Enums.ToolMaterials Id
		{
			get
			{
				return Parse.IntToEnum<Enums.ToolMaterials>(Parse.ToInteger(this._Id, 0));
			}
			set
			{
				this._Id = Parse.EnumToInt(value).ToString();
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0000918A File Offset: 0x0000738A
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00009192 File Offset: 0x00007392
		[XmlElement(ElementName = "sfm")]
		[JsonProperty(PropertyName = "sfm")]
		public string _Sfm { get; set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0000919B File Offset: 0x0000739B
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x000091B1 File Offset: 0x000073B1
		[XmlIgnore]
		[JsonIgnore]
		public double Sfm
		{
			get
			{
				return Parse.ToDouble(this._Sfm, 0.0);
			}
			set
			{
				this._Sfm = Parse.ToString(value);
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x000091BF File Offset: 0x000073BF
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x000091C7 File Offset: 0x000073C7
		[XmlElement(ElementName = "ipt")]
		[JsonProperty(PropertyName = "ipt")]
		public string _Ipt { get; set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x000091D0 File Offset: 0x000073D0
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x000091E6 File Offset: 0x000073E6
		[XmlIgnore]
		[JsonIgnore]
		public double Ipt
		{
			get
			{
				return Parse.ToDouble(this._Ipt, 0.0);
			}
			set
			{
				this._Ipt = Parse.ToString(value);
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x000091F4 File Offset: 0x000073F4
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x000091FC File Offset: 0x000073FC
		[XmlElement(ElementName = "rigid")]
		[JsonProperty(PropertyName = "rigid")]
		public string _Rigid { get; set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00009205 File Offset: 0x00007405
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0000921B File Offset: 0x0000741B
		[XmlIgnore]
		[JsonIgnore]
		public double Rigid
		{
			get
			{
				return Parse.ToDouble(this._Rigid, 0.0);
			}
			set
			{
				this._Rigid = Parse.ToString(value);
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00009229 File Offset: 0x00007429
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x00009231 File Offset: 0x00007431
		[XmlElement(ElementName = "dev_max")]
		[JsonProperty(PropertyName = "dev_max")]
		public string _Dev_max { get; set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0000923A File Offset: 0x0000743A
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00009250 File Offset: 0x00007450
		[XmlIgnore]
		[JsonIgnore]
		public double Dev_max
		{
			get
			{
				return Parse.ToDouble(this._Dev_max, 0.0);
			}
			set
			{
				this._Dev_max = Parse.ToString(value);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0000925E File Offset: 0x0000745E
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x00009266 File Offset: 0x00007466
		[XmlElement(ElementName = "yeld")]
		[JsonProperty(PropertyName = "yeld")]
		public string _Yeld { get; set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0000926F File Offset: 0x0000746F
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00009285 File Offset: 0x00007485
		[XmlIgnore]
		[JsonIgnore]
		public double Yeld
		{
			get
			{
				return Parse.ToDouble(this._Yeld, 0.0);
			}
			set
			{
				this._Yeld = Parse.ToString(value);
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00009293 File Offset: 0x00007493
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0000929B File Offset: 0x0000749B
		[XmlElement(ElementName = "density")]
		[JsonProperty(PropertyName = "density")]
		public string _Density { get; set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x000092A4 File Offset: 0x000074A4
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x000092BA File Offset: 0x000074BA
		[XmlIgnore]
		[JsonIgnore]
		public double Density
		{
			get
			{
				return Parse.ToDouble(this._Density, 0.0);
			}
			set
			{
				this._Density = Parse.ToString(value);
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x000092C8 File Offset: 0x000074C8
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x000092D0 File Offset: 0x000074D0
		[XmlElement(ElementName = "coating_reduction")]
		[JsonProperty(PropertyName = "coating_reduction")]
		public string _Coating_reduction { get; set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x000092D9 File Offset: 0x000074D9
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x000092EF File Offset: 0x000074EF
		[XmlIgnore]
		[JsonIgnore]
		public double Coating_reduction
		{
			get
			{
				return Parse.ToDouble(this._Coating_reduction, 0.0);
			}
			set
			{
				this._Coating_reduction = Parse.ToString(value);
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x000092FD File Offset: 0x000074FD
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x00009305 File Offset: 0x00007505
		[XmlElement(ElementName = "material_groups_id")]
		[JsonProperty(PropertyName = "material_groups_id")]
		public string Material_groups_id { get; set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0000930E File Offset: 0x0000750E
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00009316 File Offset: 0x00007516
		[XmlElement(ElementName = "material_groups_text")]
		[JsonProperty(PropertyName = "material_groups_text")]
		public string Material_groups_text { get; set; }
	}
}
