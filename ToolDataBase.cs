using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Xml.Serialization;

namespace HSMAdvisorDatabase.ToolDataBase
{
	// Token: 0x02000019 RID: 25
	[XmlRoot("DataBase")]
	[Serializable]
	public class DataBase
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0000519E File Offset: 0x0000339E
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000051A6 File Offset: 0x000033A6
		[XmlElement(typeof(Tool), ElementName = "skv_fswizard_tool")]
		public ObservableCollection<Tool> Tools_1 { get; set; } = new ObservableCollection<Tool>();

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000051AF File Offset: 0x000033AF
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000051B7 File Offset: 0x000033B7
		[XmlArray(ElementName = "Tools")]
		[XmlArrayItem(ElementName = "Tool")]
		public ObservableCollection<Tool> Tools { get; set; } = new ObservableCollection<Tool>();

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600037C RID: 892 RVA: 0x000051C0 File Offset: 0x000033C0
		// (set) Token: 0x0600037D RID: 893 RVA: 0x000051C8 File Offset: 0x000033C8
		[XmlElement(typeof(Cut), ElementName = "skv_fswizard_calculation")]
		public ObservableCollection<Cut> Cuts_1 { get; set; } = new ObservableCollection<Cut>();

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000051D1 File Offset: 0x000033D1
		// (set) Token: 0x0600037F RID: 895 RVA: 0x000051D9 File Offset: 0x000033D9
		[XmlElement(typeof(Library), ElementName = "skv_fswizard_tool_library")]
		public ObservableCollection<Library> Libraries_1 { get; set; } = new ObservableCollection<Library>();

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000051E2 File Offset: 0x000033E2
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000051EA File Offset: 0x000033EA
		[XmlArray(ElementName = "Libraries")]
		[XmlArrayItem(ElementName = "Library")]
		public ObservableCollection<Library> Libraries { get; set; } = new ObservableCollection<Library>();

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000382 RID: 898 RVA: 0x000051F3 File Offset: 0x000033F3
		// (set) Token: 0x06000383 RID: 899 RVA: 0x000051FB File Offset: 0x000033FB
		[XmlElement(typeof(CustomSFM), ElementName = "skv_fswizard_custom_sfm")]
		public ObservableCollection<CustomSFM> CustomSFM1 { get; set; } = new ObservableCollection<CustomSFM>();

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00005204 File Offset: 0x00003404
		// (set) Token: 0x06000385 RID: 901 RVA: 0x0000520C File Offset: 0x0000340C
		[XmlElement(typeof(CustomIPT), ElementName = "skv_fswizard_custom_ipt")]
		public ObservableCollection<CustomIPT> CustomIPT1 { get; set; } = new ObservableCollection<CustomIPT>();

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00005215 File Offset: 0x00003415
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0000521D File Offset: 0x0000341D
		[XmlArray(ElementName = "CustomSFMs")]
		[XmlArrayItem(ElementName = "CustomSFM")]
		public ObservableCollection<CustomSFM> CustomSFM { get; set; } = new ObservableCollection<CustomSFM>();

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00005226 File Offset: 0x00003426
		// (set) Token: 0x06000389 RID: 905 RVA: 0x0000522E File Offset: 0x0000342E
		[XmlElement(typeof(ToolRequest), ElementName = "hsmadvisor_request")]
		public ObservableCollection<ToolRequest> ToolRequests_1 { get; set; } = new ObservableCollection<ToolRequest>();

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00005237 File Offset: 0x00003437
		// (set) Token: 0x0600038B RID: 907 RVA: 0x0000523F File Offset: 0x0000343F
		[XmlElement(typeof(ToolRequestItem), ElementName = "hsmadvisor_request_item")]
		public ObservableCollection<ToolRequestItem> ToolRequestItems_1 { get; set; } = new ObservableCollection<ToolRequestItem>();

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00005248 File Offset: 0x00003448
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00005250 File Offset: 0x00003450
		[XmlArray(ElementName = "ToolRequests")]
		[XmlArrayItem(ElementName = "ToolRequest")]
		public ObservableCollection<ToolRequest> ToolRequests { get; set; } = new ObservableCollection<ToolRequest>();

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00005259 File Offset: 0x00003459
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00005261 File Offset: 0x00003461
		[XmlElement(typeof(Settings), ElementName = "settings")]
		public Settings Settings { get; set; } = new Settings();

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0000526A File Offset: 0x0000346A
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00005272 File Offset: 0x00003472
		[XmlArray(ElementName = "Holders")]
		[XmlArrayItem(ElementName = "Holder")]
		public ObservableCollection<Holder> Holders { get; set; } = new ObservableCollection<Holder>();

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0000527B File Offset: 0x0000347B
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00005283 File Offset: 0x00003483
		[XmlArray(ElementName = "MachineInterfaces")]
		[XmlArrayItem(ElementName = "MachineInterface")]
		public ObservableCollection<MachineInterface> MachineInterfaces { get; set; } = new ObservableCollection<MachineInterface>();

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0000528C File Offset: 0x0000348C
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00005294 File Offset: 0x00003494
		[XmlIgnore]
		public ObservableCollection<string> Currencies { get; set; } = new ObservableCollection<string>();

		// Token: 0x06000396 RID: 918 RVA: 0x000052A0 File Offset: 0x000034A0
		public void ExportToolToDB(Tool Tool, DataBase tempDB)
		{
			tempDB.AddTool(Tool);
			foreach (Cut cut in Tool.Cuts)
			{
				if (!string.IsNullOrEmpty(cut.Holder_guid) && tempDB.GetHolderByGuid(cut.Holder_guid) == null)
				{
					Holder holderByGuid = this.GetHolderByGuid(cut.Holder_guid);
					if (holderByGuid != null)
					{
						tempDB.Holders.Add(holderByGuid);
						tempDB.AddMachineInterface(holderByGuid.MachineInterface);
					}
				}
			}
			foreach (CustomSFM customSFM in (from csf in this.CustomSFM
			where csf.ToolType == Tool.Tool_type_id && csf.Brand == Tool.Brand_name && csf.Series == Tool.Series_name
			select csf).ToList<CustomSFM>())
			{
				if (customSFM != null)
				{
					tempDB.AddCustomSFM(customSFM.Copy(true));
				}
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000053B0 File Offset: 0x000035B0
		public void RenameToolLibrary(Library dbLibrary, string newName)
		{
			string oldName = dbLibrary.Name;
			dbLibrary.Name = newName;
			(from t in this.Tools
			where t.Library == oldName
			select t).SetValue(delegate(Tool e)
			{
				e.Version++;
				e.Library = newName;
			});
			(from t in this.Holders
			where t.Library == oldName
			select t).SetValue(delegate(Holder e)
			{
				e.Version++;
				e.Library = newName;
			});
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00005434 File Offset: 0x00003634
		public List<InventoryItem> GetAllInventoryItems()
		{
			List<InventoryItem> list = new List<InventoryItem>();
			list.AddRange(this.Tools);
			list.AddRange(this.Holders);
			return list;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00005454 File Offset: 0x00003654
		public InventoryItem GetInventoryItemByGuid(string guid)
		{
			InventoryItem inventoryItem = this.Tools.FirstOrDefault((Tool e) => e.Guid == guid);
			if (inventoryItem == null)
			{
				inventoryItem = this.Holders.FirstOrDefault((Holder e) => e.Guid == guid);
			}
			return inventoryItem;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000054A2 File Offset: 0x000036A2
		public void DeleteInventoryItem(InventoryItem item)
		{
			if (item is Tool)
			{
				this.DeleteTool((Tool)item);
			}
			if (item is Holder)
			{
				this.DeleteHolder(item);
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000054C8 File Offset: 0x000036C8
		private void DeleteHolder(InventoryItem item)
		{
			this.Holders.Remove((Holder)item);
			(from c in this.GetAllCuts()
			where c.Holder_guid == item.Guid
			select c).ToList<Cut>().ForEach(delegate(Cut c)
			{
				c.Holder = null;
				c.Holder_guid = null;
			});
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000553C File Offset: 0x0000373C
		public Tool GetToolByGuid(string guid)
		{
			return this.Tools.FirstOrDefault((Tool e) => e.Guid == guid);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00005570 File Offset: 0x00003770
		public Cut GetCutByGuid(string guid)
		{
			return this.GetAllCuts().FirstOrDefault((Cut e) => e.Guid == guid);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000055A4 File Offset: 0x000037A4
		public Holder GetHolderByGuid(string guid)
		{
			return this.Holders.FirstOrDefault((Holder e) => e.Guid == guid);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000055D8 File Offset: 0x000037D8
		public MachineInterface GetMachineInterfaceByName(string name)
		{
			return this.MachineInterfaces.FirstOrDefault((MachineInterface e) => e.Name == name);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00005609 File Offset: 0x00003809
		public List<Cut> GetAllCuts()
		{
			return this.Tools.SelectMany((Tool e) => e.Cuts).ToList<Cut>();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000563C File Offset: 0x0000383C
		public void AddTool(Tool tool)
		{
			if (this.GetToolByGuid(tool.Guid) != null)
			{
				throw new Exception("Tool '" + tool.Guid + "' already exists in the DataBase");
			}
			tool.isNew = false;
			this.Tools.Add(tool);
			if (tool.Cuts.Count > 0)
			{
				foreach (Cut cut in tool.Cuts)
				{
					cut.Tool_guid = tool.Guid;
					cut.isNew = false;
				}
			}
			this.AddLibrary(tool.Library, false);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000056EC File Offset: 0x000038EC
		public void UpdateTool(Tool tool)
		{
			Tool toolByGuid = this.GetToolByGuid(tool.Guid);
			if (toolByGuid == null)
			{
				throw new Exception("Tool '" + tool.Guid + "' not found in the DataBase!");
			}
			tool.Cuts = toolByGuid.Cuts;
			tool.Update_date = DateTime.UtcNow;
			tool.CopyProperties(toolByGuid);
			this.AddLibrary(tool.Library, false);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000574F File Offset: 0x0000394F
		public bool DeleteTool(Tool tool)
		{
			if (tool == null)
			{
				throw new Exception("Tool '" + tool.Guid + "' not found in the DataBase!");
			}
			return this.Tools.Remove(tool);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000577C File Offset: 0x0000397C
		public bool DeleteToolTry(string guid)
		{
			Tool toolByGuid = this.GetToolByGuid(guid);
			return toolByGuid != null && this.Tools.Remove(toolByGuid);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x000057A4 File Offset: 0x000039A4
		public void UpdateCut(Cut cut)
		{
			Tool toolByGuid = this.GetToolByGuid(cut.Tool_guid);
			if (toolByGuid == null)
			{
				throw new Exception("Tool '" + cut.Tool_guid + "' not found in the DataBase!");
			}
			toolByGuid.Update_date = DateTime.UtcNow;
			Cut cut2 = toolByGuid.Cuts.FirstOrDefault((Cut e) => e.Guid == cut.Guid);
			if (cut2 != null)
			{
				cut.Update_date = DateTime.UtcNow;
				cut.CopyProperties(cut2);
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00005834 File Offset: 0x00003A34
		public void AddCut(Cut cut)
		{
			Tool toolByGuid = this.GetToolByGuid(cut.Tool_guid);
			if (toolByGuid == null)
			{
				throw new Exception("Tool '" + cut.Tool_guid + "' not found in the DataBase!");
			}
			toolByGuid.Update_date = DateTime.UtcNow;
			cut.Update_date = DateTime.UtcNow;
			this.AddCut(toolByGuid, cut);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000588C File Offset: 0x00003A8C
		public void AddCut(Tool tool, Cut cut)
		{
			if (this.GetCutByGuid(cut.Guid) != null)
			{
				throw new Exception("Cut '" + cut.Guid + "' already exits in the DataBase!");
			}
			cut.Tool_guid = tool.Guid;
			cut.isNew = false;
			tool.Update_date = DateTime.UtcNow;
			cut.Update_date = DateTime.UtcNow;
			tool.Cuts.Add(cut);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000058F7 File Offset: 0x00003AF7
		public void AddCustomSFM(CustomSFM csfm)
		{
			if (this.GetCustomSFMFirst(csfm) == null)
			{
				this.CustomSFM.Add(csfm);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000590E File Offset: 0x00003B0E
		public void DeleteCustomSFM(CustomSFM csfm)
		{
			csfm.CustomIPTs.Clear();
			this.CustomSFM.Remove(csfm);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00005928 File Offset: 0x00003B28
		public void DeleteCustomIPTs(CustomSFM csfm)
		{
			csfm.CustomIPTs.Clear();
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00005938 File Offset: 0x00003B38
		public void DeleteCut(Cut cut)
		{
			Tool tool = this.Tools.FirstOrDefault((Tool e) => e.Guid == cut.Tool_guid);
			tool.Update_date = DateTime.UtcNow;
			tool.Cuts.Remove(cut);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00005988 File Offset: 0x00003B88
		public Library FindLibrary(string libName)
		{
			return this.Libraries.FirstOrDefault((Library e) => e.Name == libName);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000059BC File Offset: 0x00003BBC
		public void AddLibrary(string name, bool isCloud = false)
		{
			if (!string.IsNullOrEmpty(name) && this.Libraries.FirstOrDefault((Library e) => e.Name == name) == null)
			{
				this.Libraries.Add(new Library
				{
					Name = name,
					isCloud = isCloud
				});
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00005A20 File Offset: 0x00003C20
		public bool AddMachineInterface(string name)
		{
			if (!string.IsNullOrEmpty(name) && !this.MachineInterfaces.Any((MachineInterface i) => i.Name == name))
			{
				this.MachineInterfaces.Add(new MachineInterface
				{
					Name = name
				});
				return true;
			}
			return false;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00005A80 File Offset: 0x00003C80
		public bool AddMachineInterface(MachineInterface mi)
		{
			if (mi != null && !this.MachineInterfaces.Any((MachineInterface i) => i.Name == mi.Name))
			{
				this.MachineInterfaces.Add(mi);
				return true;
			}
			return false;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00005AD0 File Offset: 0x00003CD0
		public List<Holder> GetCutHolders()
		{
			return (from e in this.GetAllCuts().DistinctBy((Cut e) => e.Holder)
			select new Holder
			{
				Comment = e.Holder
			}).ToList<Holder>();
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00005B30 File Offset: 0x00003D30
		public List<string> GetCurrencies(string UnShiftItem = null)
		{
			List<string> list = (from e in this.Tools.DistinctBy((Tool e) => e.Stock.Currency)
			where e.Stock.Currency != null
			select e.Stock.Currency).ToList<string>();
			if (UnShiftItem != null)
			{
				list.Insert(0, UnShiftItem);
			}
			return list;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00005BC4 File Offset: 0x00003DC4
		public List<string> GetBrandNames(string UnShiftItem = null)
		{
			List<string> list = (from e in this.Tools.DistinctBy((Tool e) => e.Brand_name)
			where e.Brand_name != null
			select e.Brand_name).ToList<string>();
			if (UnShiftItem != null)
			{
				list.Insert(0, UnShiftItem);
			}
			return list;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00005C58 File Offset: 0x00003E58
		public List<string> GetSeriesNames(string UnShiftItem = null)
		{
			List<string> list = (from e in this.Tools.DistinctBy((Tool e) => e.Series_name)
			where e.Series_name != null
			select e.Series_name).ToList<string>();
			if (UnShiftItem != null)
			{
				list.Insert(0, UnShiftItem);
			}
			return list;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00005CEC File Offset: 0x00003EEC
		public List<string> GetInsertNames(string UnShiftItem = null)
		{
			List<string> list = (from e in this.Tools.DistinctBy((Tool e) => e.Insert_name)
			where e.Insert_name != null
			select e.Insert_name).ToList<string>();
			if (UnShiftItem != null)
			{
				list.Insert(0, UnShiftItem);
			}
			return list;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00005D80 File Offset: 0x00003F80
		public List<CustomSFM> GetCustomSFMs(Enums.ToolTypes ToolType, string Brand, string Series, string Insert)
		{
			return (from e in this.CustomSFM
			where e.ToolType == ToolType && e.Brand == Brand && e.Series == Series && e.Insert == Insert
			select e).ToList<CustomSFM>();
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00005DCC File Offset: 0x00003FCC
		public CustomSFM GetCustomSFMFirst(Enums.ToolTypes ToolType, string Brand, string Series, string Insert, int MaterialId)
		{
			return this.CustomSFM.FirstOrDefault((CustomSFM e) => e.ToolType == ToolType && e.Brand == Brand && e.Series == Series && e.Insert == Insert && e.Material == MaterialId);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00005E1C File Offset: 0x0000401C
		public CustomSFM GetCustomSFMFirst(CustomSFM csfm)
		{
			return this.CustomSFM.FirstOrDefault((CustomSFM e) => e.ToolType == csfm.ToolType && e.Brand == csfm.Brand && e.Series == csfm.Series && e.Insert == csfm.Insert && e.Material == csfm.Material);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00005E50 File Offset: 0x00004050
		public static void CopyToolFromAtoB(Tool tool, DataBase A, ref DataBase B, string new_library_name = null, bool CreateNewGuids = false)
		{
			Tool tool2 = tool.Copy(CreateNewGuids, true);
			if (!string.IsNullOrEmpty(new_library_name))
			{
				tool2.Library = new_library_name;
			}
			B.AddTool(tool2);
			IEnumerable<CustomSFM> enumerable = from e in A.CustomSFM
			where e.Brand == tool.Brand_name && e.Series == tool.Series_name && e.Insert == tool.Insert_name
			select e;
			if (enumerable.Count<CustomSFM>() > 0)
			{
				using (IEnumerator<CustomSFM> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CustomSFM c = enumerator.Current;
						if (enumerable.Count<CustomSFM>() > 0 && (from e in B.CustomSFM
						where e.Material == c.Material && e.Brand == c.Brand && e.Series == c.Series && e.Insert == c.Insert
						select e).Count<CustomSFM>() == 0)
						{
							B.AddCustomSFM(c.Copy(CreateNewGuids));
						}
					}
				}
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00005F30 File Offset: 0x00004130
		public static string ToXML(DataBase ent)
		{
			foreach (Tool tool in ent.Tools)
			{
				tool.Instock = tool.Stock.Qty;
				tool.Stock_Currency = tool.Stock.Currency;
				tool.Stock_MaxQty = tool.Stock.MaxQty;
				tool.Stock_MinQty = tool.Stock.MinQty;
				tool.Stock_Received = tool.Stock.Received;
				tool.Stock_Price = tool.Stock.Price;
				tool.Stock_OnOrderQty = tool.Stock.OnOrderQty;
			}
			return Serializer.ToXML<DataBase>(ent, "UTF-8");
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00005FFC File Offset: 0x000041FC
		public static DataBase FromXML(string xml)
		{
			xml = xml.Replace("skv_fswizard_custom_SFM", "skv_fswizard_custom_sfm").Replace("skv_fswizard_custom_IPT", "skv_fswizard_custom_ipt");
			DataBase dataBase = Serializer.FromXML<DataBase>(xml, true);
			if (dataBase.Libraries_1.Count > 0 && dataBase.Libraries.Count == 0)
			{
				dataBase.Libraries = dataBase.Libraries_1;
				dataBase.Libraries_1 = null;
			}
			if (dataBase.Tools_1.Count > 0 && dataBase.Tools.Count == 0)
			{
				dataBase.Tools = new ObservableCollection<Tool>(from t in dataBase.Tools_1
				where t.Tool_material_id > Enums.ToolMaterials.Unknown
				select t);
				dataBase.Tools_1 = null;
			}
			if (dataBase.Settings.Version < 2.0)
			{
				foreach (Tool tool3 in dataBase.Tools)
				{
					tool3.Stock.Qty = tool3.Instock;
					tool3.Stock.Currency = tool3.Stock_Currency;
					tool3.Stock.MaxQty = tool3.Stock_MaxQty;
					tool3.Stock.MinQty = tool3.Stock_MinQty;
					tool3.Stock.Received = tool3.Stock_Received;
					tool3.Stock.Price = tool3.Stock_Price;
					tool3.Stock.OnOrderQty = tool3.Stock_OnOrderQty;
				}
			}
			foreach (Tool tool2 in dataBase.Tools)
			{
				if (string.IsNullOrEmpty(tool2._Guid))
				{
					tool2.Guid = null;
					tool2.isNew = false;
				}
			}
			if (dataBase.Cuts_1.Count > 0)
			{
				using (IEnumerator<Tool> enumerator = dataBase.Tools.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Tool tool = enumerator.Current;
						if (tool.Cuts.Count == 0)
						{
							tool.Cuts = new ObservableCollection<Cut>(dataBase.Cuts_1.Where(delegate(Cut e)
							{
								if (e.Tool_id == tool.Id)
								{
									e.Tool_guid = tool.Guid;
									return true;
								}
								return false;
							}).ToList<Cut>());
							using (IEnumerator<Cut> enumerator2 = tool.Cuts.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									Cut cut = enumerator2.Current;
									if (!string.IsNullOrEmpty(cut.Holder) && string.IsNullOrEmpty(cut.Holder_guid) && !dataBase.Holders.Any((Holder h) => h.Comment == cut.Holder))
									{
										Holder holder = new Holder
										{
											Comment = cut.Holder,
											Library = tool.Library,
											Shank_Dia = tool.Shank_Dia,
											Units_m = tool.Shank_Dia_m
										};
										dataBase.Holders.Add(holder);
										cut.Holder_guid = holder.Guid;
									}
								}
							}
						}
					}
				}
				dataBase.Cuts_1 = null;
			}
			if (dataBase.CustomSFM1.Count > 0)
			{
				dataBase.CustomSFM.AddRange(dataBase.CustomSFM1);
				dataBase.CustomSFM1 = null;
			}
			if (dataBase.CustomIPT1.Count > 0)
			{
				using (IEnumerator<CustomSFM> enumerator3 = dataBase.CustomSFM.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						CustomSFM csfm = enumerator3.Current;
						if (csfm.CustomIPTs.Count <= 0)
						{
							csfm.CustomIPTs = (from e in dataBase.CustomIPT1
							where e.Brand == csfm.Brand && e.Series == csfm.Series && e.Insert == csfm.Insert && e.Material == csfm.Material
							select e).ToList<CustomIPT>();
						}
					}
				}
				dataBase.CustomIPT1 = null;
			}
			dataBase.CustomSFM = new ObservableCollection<CustomSFM>(from e in dataBase.CustomSFM
			where !string.IsNullOrEmpty(e.Brand) && !string.IsNullOrEmpty(e.Series)
			select e);
			if (dataBase.ToolRequests_1.Count > 0)
			{
				dataBase.ToolRequests = dataBase.ToolRequests_1;
				dataBase.ToolRequests_1 = null;
				using (IEnumerator<ToolRequest> enumerator4 = dataBase.ToolRequests.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						ToolRequest item = enumerator4.Current;
						item.Items = (from e in dataBase.ToolRequestItems_1
						where e.Request_id == item.Id.ToString()
						select e).ToList<ToolRequestItem>();
					}
				}
				dataBase.ToolRequestItems_1 = null;
			}
			return dataBase;
		}
	}
}
