using System;
using System.Xml.Serialization;
using HSMAdvisorDatabase.ToolDataBase;
using Newtonsoft.Json;

namespace HSMAdvisorDatabase.MainDataBase
{
	// Token: 0x0200002A RID: 42
	public class ChipLoad
	{
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00008325 File Offset: 0x00006525
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0000832D File Offset: 0x0000652D
		[XmlElement(ElementName = "tool_type")]
		[JsonProperty(PropertyName = "tool_type")]
		public string _Tool_type { get; set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00008336 File Offset: 0x00006536
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00008345 File Offset: 0x00006545
		[XmlIgnore]
		[JsonIgnore]
		public Enums.ToolTypeNames Tool_type
		{
			get
			{
				return Parse.StringToEnum<Enums.ToolTypeNames>(this._Tool_type, Enums.ToolTypeNames.Unknown);
			}
			set
			{
				this._Tool_type = value.ToString();
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0000835A File Offset: 0x0000655A
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00008362 File Offset: 0x00006562
		[XmlElement(ElementName = "id")]
		[JsonProperty(PropertyName = "id")]
		public string _Id { get; set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0000836B File Offset: 0x0000656B
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00008379 File Offset: 0x00006579
		[XmlIgnore]
		[JsonIgnore]
		public int Id
		{
			get
			{
				return Parse.ToInteger(this._Id, 0);
			}
			set
			{
				this._Id = Parse.ToString(value);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00008387 File Offset: 0x00006587
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x0000838F File Offset: 0x0000658F
		[XmlElement(ElementName = "dia")]
		[JsonProperty(PropertyName = "dia")]
		public string _Dia { get; set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00008398 File Offset: 0x00006598
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x000083AE File Offset: 0x000065AE
		[XmlIgnore]
		[JsonIgnore]
		public double Dia
		{
			get
			{
				return Parse.ToDouble(this._Dia, 0.0);
			}
			set
			{
				this._Dia = Parse.ToString(value);
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x000083BC File Offset: 0x000065BC
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x000083C4 File Offset: 0x000065C4
		[XmlElement(ElementName = "ipt")]
		[JsonProperty(PropertyName = "ipt")]
		public string _Ipt { get; set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x000083CD File Offset: 0x000065CD
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x000083E3 File Offset: 0x000065E3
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
