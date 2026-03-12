using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace HSMAdvisorDatabase.ToolDataBase
{
	// Token: 0x0200000D RID: 13
	public class CustomSFM
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000045 RID: 69 RVA: 0x0000297C File Offset: 0x00000B7C
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002984 File Offset: 0x00000B84
		[XmlIgnore]
		[JsonIgnore]
		public bool isNew { get; set; }

		// Token: 0x06000047 RID: 71 RVA: 0x0000298D File Offset: 0x00000B8D
		public CustomSFM()
		{
			this.Create_date = DateTime.UtcNow;
			this.Update_date = DateTime.UtcNow;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000029B8 File Offset: 0x00000BB8
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000029F1 File Offset: 0x00000BF1
		[XmlIgnore]
		[JsonIgnore]
		public string Guid
		{
			get
			{
				if (string.IsNullOrEmpty(this._Guid))
				{
					this._Guid = System.Guid.NewGuid().ToString();
				}
				return this._Guid;
			}
			set
			{
				this._Guid = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000029FA File Offset: 0x00000BFA
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002A02 File Offset: 0x00000C02
		[XmlElement(ElementName = "guid")]
		[JsonProperty(PropertyName = "guid")]
		public string _Guid { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002A0B File Offset: 0x00000C0B
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002A13 File Offset: 0x00000C13
		[XmlElement(ElementName = "create_date")]
		[JsonProperty(PropertyName = "create_date")]
		public DateTime Create_date { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002A1C File Offset: 0x00000C1C
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002A24 File Offset: 0x00000C24
		[XmlElement(ElementName = "update_date")]
		[JsonProperty(PropertyName = "update_date")]
		public DateTime Update_date { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002A2D File Offset: 0x00000C2D
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002A35 File Offset: 0x00000C35
		[XmlElement(ElementName = "user_id")]
		[JsonProperty(PropertyName = "user_id")]
		public string _User_id { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002A3E File Offset: 0x00000C3E
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002A4C File Offset: 0x00000C4C
		[XmlIgnore]
		[JsonIgnore]
		public int User_id
		{
			get
			{
				return Parse.ToInteger(this._User_id, 0);
			}
			set
			{
				this._User_id = Parse.ToString(value);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002A5A File Offset: 0x00000C5A
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002A62 File Offset: 0x00000C62
		[XmlElement(ElementName = "ToolType")]
		[JsonProperty(PropertyName = "ToolType")]
		public string _ToolType { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002A6B File Offset: 0x00000C6B
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002A80 File Offset: 0x00000C80
		[XmlIgnore]
		[JsonIgnore]
		public Enums.ToolTypes ToolType
		{
			get
			{
				return Parse.IntToEnum<Enums.ToolTypes>(Parse.ToInteger(this._ToolType, 0));
			}
			set
			{
				this._ToolType = Parse.EnumToInt(value).ToString();
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002AA6 File Offset: 0x00000CA6
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002AAE File Offset: 0x00000CAE
		[XmlElement(ElementName = "Brand")]
		[JsonProperty(PropertyName = "Brand")]
		public string Brand { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002AB7 File Offset: 0x00000CB7
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002ABF File Offset: 0x00000CBF
		[XmlElement(ElementName = "Series")]
		[JsonProperty(PropertyName = "Series")]
		public string Series { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002AC8 File Offset: 0x00000CC8
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00002AD0 File Offset: 0x00000CD0
		[XmlElement(ElementName = "Insert")]
		[JsonProperty(PropertyName = "Insert")]
		public string Insert { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002AD9 File Offset: 0x00000CD9
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00002AE1 File Offset: 0x00000CE1
		[XmlElement(ElementName = "Material")]
		[JsonProperty(PropertyName = "Material")]
		public string _Material { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002AEA File Offset: 0x00000CEA
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00002AF8 File Offset: 0x00000CF8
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002B06 File Offset: 0x00000D06
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002B0E File Offset: 0x00000D0E
		[XmlElement(ElementName = "SFM")]
		[JsonProperty(PropertyName = "SFM")]
		public string _SFM { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002B17 File Offset: 0x00000D17
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002B2D File Offset: 0x00000D2D
		[XmlIgnore]
		[JsonIgnore]
		public double SFM
		{
			get
			{
				return Parse.ToDouble(this._SFM, 0.0);
			}
			set
			{
				this._SFM = Parse.ToString(value);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002B3B File Offset: 0x00000D3B
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00002B43 File Offset: 0x00000D43
		[XmlArray(ElementName = "CustomIPTs")]
		[XmlArrayItem(ElementName = "CustomIPT")]
		public List<CustomIPT> CustomIPTs { get; set; } = new List<CustomIPT>();

		// Token: 0x06000068 RID: 104 RVA: 0x00002B4C File Offset: 0x00000D4C
		public CustomSFM Copy(bool CreateNewGuid = false)
		{
			CustomSFM customSFM = Serializer.FromXML<CustomSFM>(Serializer.ToXML<CustomSFM>(this, "UTF-8"), true);
			if (CreateNewGuid)
			{
				customSFM.Guid = "";
				customSFM.isNew = true;
			}
			return customSFM;
		}
	}
}
