using System;
using System.Xml.Serialization;
using HSMAdvisorDatabase.ToolDataBase;
using Newtonsoft.Json;

namespace HSMAdvisorDatabase.MainDataBase
{
	// Token: 0x0200002E RID: 46
	public class ToolCoating
	{
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0000931F File Offset: 0x0000751F
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x00009327 File Offset: 0x00007527
		[XmlIgnore]
		public string Name_Translated { get; set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00009330 File Offset: 0x00007530
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00009338 File Offset: 0x00007538
		[XmlElement(ElementName = "name")]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00009341 File Offset: 0x00007541
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00009349 File Offset: 0x00007549
		[XmlElement(ElementName = "brand_name")]
		[JsonProperty(PropertyName = "brand_name")]
		public string Brand_name { get; set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00009352 File Offset: 0x00007552
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x0000935A File Offset: 0x0000755A
		[XmlElement(ElementName = "color")]
		[JsonProperty(PropertyName = "color")]
		public string Color { get; set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00009363 File Offset: 0x00007563
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x0000936B File Offset: 0x0000756B
		[XmlElement(ElementName = "application")]
		[JsonProperty(PropertyName = "application")]
		public string Application { get; set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00009374 File Offset: 0x00007574
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x0000937C File Offset: 0x0000757C
		[XmlElement(ElementName = "material_groups_id")]
		[JsonProperty(PropertyName = "material_groups_id")]
		public string Material_groups_id { get; set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00009385 File Offset: 0x00007585
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x0000938D File Offset: 0x0000758D
		[XmlElement(ElementName = "material_groups_text")]
		[JsonProperty(PropertyName = "material_groups_text")]
		public string Material_groups_text { get; set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00009396 File Offset: 0x00007596
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x0000939E File Offset: 0x0000759E
		[XmlElement(ElementName = "id")]
		[JsonProperty(PropertyName = "id")]
		public string _Id { get; set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x000093A7 File Offset: 0x000075A7
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x000093BC File Offset: 0x000075BC
		[XmlIgnore]
		[JsonIgnore]
		public Enums.ToolCoatings Id
		{
			get
			{
				return Parse.IntToEnum<Enums.ToolCoatings>(Parse.ToInteger(this._Id, 0));
			}
			set
			{
				this._Id = Parse.EnumToInt(value).ToString();
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x000093E2 File Offset: 0x000075E2
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x000093EA File Offset: 0x000075EA
		[XmlElement(ElementName = "hardness")]
		[JsonProperty(PropertyName = "hardness")]
		public string _Hardness { get; set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x000093F3 File Offset: 0x000075F3
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x00009409 File Offset: 0x00007609
		[XmlIgnore]
		[JsonIgnore]
		public double Hardness
		{
			get
			{
				return Parse.ToDouble(this._Hardness, 0.0);
			}
			set
			{
				this._Hardness = Parse.ToString(value);
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00009417 File Offset: 0x00007617
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x0000941F File Offset: 0x0000761F
		[XmlElement(ElementName = "sfm")]
		[JsonProperty(PropertyName = "sfm")]
		public string _Sfm { get; set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00009428 File Offset: 0x00007628
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x0000943E File Offset: 0x0000763E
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

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0000944C File Offset: 0x0000764C
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x00009454 File Offset: 0x00007654
		[XmlElement(ElementName = "ipt")]
		[JsonProperty(PropertyName = "ipt")]
		public string _Ipt { get; set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0000945D File Offset: 0x0000765D
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x00009473 File Offset: 0x00007673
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
	}
}
