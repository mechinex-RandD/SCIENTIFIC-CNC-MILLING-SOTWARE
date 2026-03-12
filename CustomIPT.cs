using System;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace HSMAdvisorDatabase.ToolDataBase
{
	// Token: 0x0200000C RID: 12
	public class CustomIPT
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002872 File Offset: 0x00000A72
		// (set) Token: 0x0600002F RID: 47 RVA: 0x0000287A File Offset: 0x00000A7A
		[XmlElement(ElementName = "ToolType")]
		[JsonProperty(PropertyName = "ToolType")]
		public string _ToolType { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002883 File Offset: 0x00000A83
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002891 File Offset: 0x00000A91
		[XmlIgnore]
		[JsonIgnore]
		public int ToolType
		{
			get
			{
				return Parse.ToInteger(this._ToolType, 0);
			}
			set
			{
				this._ToolType = Parse.ToString(value);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000032 RID: 50 RVA: 0x0000289F File Offset: 0x00000A9F
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000028A7 File Offset: 0x00000AA7
		[XmlElement(ElementName = "Brand")]
		[JsonProperty(PropertyName = "Brand")]
		public string Brand { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000028B0 File Offset: 0x00000AB0
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000028B8 File Offset: 0x00000AB8
		[XmlElement(ElementName = "Series")]
		[JsonProperty(PropertyName = "Series")]
		public string Series { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000028C1 File Offset: 0x00000AC1
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000028C9 File Offset: 0x00000AC9
		[XmlElement(ElementName = "Insert")]
		[JsonProperty(PropertyName = "Insert")]
		public string Insert { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000028D2 File Offset: 0x00000AD2
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000028DA File Offset: 0x00000ADA
		[XmlElement(ElementName = "Material")]
		[JsonProperty(PropertyName = "Material")]
		public string _Material { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000028E3 File Offset: 0x00000AE3
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000028F1 File Offset: 0x00000AF1
		[XmlIgnore]
		[JsonIgnore]
		public int Material
		{
			get
			{
				return Parse.ToInteger(this._Material, 0);
			}
			set
			{
				this._Material = Parse.ToString(value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000028FF File Offset: 0x00000AFF
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002907 File Offset: 0x00000B07
		[XmlElement(ElementName = "dia")]
		[JsonProperty(PropertyName = "dia")]
		public string _Dia { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002910 File Offset: 0x00000B10
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002926 File Offset: 0x00000B26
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002934 File Offset: 0x00000B34
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000293C File Offset: 0x00000B3C
		[XmlElement(ElementName = "ipt")]
		[JsonProperty(PropertyName = "ipt")]
		public string _Ipt { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002945 File Offset: 0x00000B45
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000295B File Offset: 0x00000B5B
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

		// Token: 0x06000044 RID: 68 RVA: 0x00002969 File Offset: 0x00000B69
		public CustomIPT Copy()
		{
			return Serializer.FromXML<CustomIPT>(Serializer.ToXML<CustomIPT>(this, "UTF-8"), true);
		}
	}
}
