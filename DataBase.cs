using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisorDatabase.MainDataBase
{
	// Token: 0x0200002B RID: 43
	[XmlRoot("DataBase")]
	[Serializable]
	public class DataBase
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x000083F1 File Offset: 0x000065F1
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x000083F9 File Offset: 0x000065F9
		[XmlElement(typeof(Settings), ElementName = "skv_fswizard_maindb_settings")]
		public Settings Settings { get; set; } = new Settings();

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00008402 File Offset: 0x00006602
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0000840A File Offset: 0x0000660A
		[XmlArray(ElementName = "chiploads")]
		[XmlArrayItem(ElementName = "chipload")]
		public List<ChipLoad> ChipLoads { get; set; } = new List<ChipLoad>();

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00008413 File Offset: 0x00006613
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0000841B File Offset: 0x0000661B
		[XmlElement(typeof(Material), ElementName = "skv_fswizard_material")]
		public List<Material> Materials { get; set; } = new List<Material>();

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00008424 File Offset: 0x00006624
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0000842C File Offset: 0x0000662C
		[XmlElement(typeof(ToolCoating), ElementName = "skv_fswizard_tool_coating")]
		public List<ToolCoating> ToolCoatings { get; set; } = new List<ToolCoating>();

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00008435 File Offset: 0x00006635
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0000843D File Offset: 0x0000663D
		[XmlElement(typeof(ToolMaterial), ElementName = "skv_fswizard_tool_material")]
		public List<ToolMaterial> ToolMaterials { get; set; } = new List<ToolMaterial>();

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00008446 File Offset: 0x00006646
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0000844E File Offset: 0x0000664E
		[XmlElement(typeof(ToolType), ElementName = "skv_fswizard_tool_type")]
		public List<ToolType> ToolTypes { get; set; } = new List<ToolType>();

		// Token: 0x060005FD RID: 1533 RVA: 0x00008458 File Offset: 0x00006658
		public void TranslateCollections(Dictionary<string, Dictionary<string, string>> langs)
		{
			if (langs.ContainsKey("skv_fswizard_tool_type"))
			{
				this.ToolTypes.ForEach(delegate(ToolType t)
				{
					string name_Translated = "";
					if (langs["skv_fswizard_tool_type"].TryGetValue(t.Id.ToString(), out name_Translated))
					{
						t.Name_Translated = name_Translated;
						return;
					}
					t.Name_Translated = t.Name;
				});
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000849C File Offset: 0x0000669C
		public Material AddMaterial(Material material)
		{
			if (this.Materials.Contains(material))
			{
				throw new Exception("Material " + material.Name + " already exists in the database!");
			}
			int num = this.Materials.Max((Material m) => m.Id);
			material.Id = num + 1;
			this.Materials.Add(material);
			return material;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00008514 File Offset: 0x00006714
		public Material GetMaterial(int id)
		{
			return this.Materials.FirstOrDefault((Material m) => m.Id == id);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00008548 File Offset: 0x00006748
		public Material GetMaterialParent(Material material)
		{
			return this.Materials.FirstOrDefault((Material m) => m.Group == material.Group && m.Group_leader == 1);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0000857C File Offset: 0x0000677C
		public ToolType GetToolType(Enums.ToolTypes id)
		{
			return this.ToolTypes.FirstOrDefault((ToolType m) => m.Id == id);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000085B0 File Offset: 0x000067B0
		public List<ToolType> ToolTypesDropDown(string PlaceholderText = null, bool includeUnknown = false)
		{
			List<ToolType> list = (from tt in this.ToolTypes
			where includeUnknown || tt.Id != Enums.ToolTypes.Unknown
			select tt into o
			orderby o.Priority
			select o).ToList<ToolType>();
			for (int i = 0; i < list.Count; i++)
			{
				ToolType toolType = list[i];
				if (decimal.Truncate((decimal)toolType.Priority) == (decimal)toolType.Priority && i != 0)
				{
					list.Insert(i, new ToolType
					{
						Priority = toolType.Priority,
						Name = "==================",
						Name_Translated = "=================="
					});
					i++;
				}
			}
			if (PlaceholderText != null)
			{
				list.Insert(0, new ToolType
				{
					Name = PlaceholderText,
					Name_Translated = PlaceholderText
				});
			}
			return list;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0000869C File Offset: 0x0000689C
		public List<ToolCoating> ToolCoatingsDropDown(string PlaceholderText = null)
		{
			List<ToolCoating> list = this.ToolCoatings.ToList<ToolCoating>();
			if (PlaceholderText != null)
			{
				list.Insert(0, new ToolCoating
				{
					Name = PlaceholderText,
					Name_Translated = PlaceholderText
				});
			}
			return list;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000086D4 File Offset: 0x000068D4
		public List<ToolMaterial> ToolMaterialsDropDown(string PlaceholderText = null)
		{
			List<ToolMaterial> list = this.ToolMaterials.ToList<ToolMaterial>();
			if (PlaceholderText != null)
			{
				list.Insert(0, new ToolMaterial
				{
					Name = PlaceholderText,
					Name_Translated = PlaceholderText
				});
			}
			return list;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0000870C File Offset: 0x0000690C
		public ToolMaterial GetToolMaterial(Enums.ToolMaterials id)
		{
			return this.ToolMaterials.FirstOrDefault((ToolMaterial m) => m.Id == id);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00008740 File Offset: 0x00006940
		public ToolMaterial GetToolMaterial(int id)
		{
			return this.ToolMaterials.FirstOrDefault((ToolMaterial m) => m.Id == (Enums.ToolMaterials)id);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00008774 File Offset: 0x00006974
		public ToolCoating GetToolCoating(Enums.ToolCoatings id)
		{
			return this.ToolCoatings.FirstOrDefault((ToolCoating m) => m.Id == id);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x000087A8 File Offset: 0x000069A8
		public ToolCoating GetToolCoating(int id)
		{
			return this.ToolCoatings.FirstOrDefault((ToolCoating m) => m.Id == (Enums.ToolCoatings)id);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x000087DC File Offset: 0x000069DC
		public List<ChipLoad> GetChiploads(Enums.ToolTypeNames tool_type)
		{
			return (from m in this.ChipLoads
			where m.Tool_type == tool_type
			select m into o
			orderby o.Dia
			select o).ToList<ChipLoad>();
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00008838 File Offset: 0x00006A38
		public static DataBase FromXML(string xml)
		{
			DataBase dataBase = Serializer.FromXML<DataBase>(xml, false);
			foreach (ToolType toolType in dataBase.ToolTypes)
			{
				if (toolType.Shank_material_id > Enums.ToolMaterials.Unknown)
				{
					toolType.ShankMaterial = dataBase.GetToolMaterial(toolType.Shank_material_id);
				}
			}
			if (!dataBase.ToolTypes.Any((ToolType tt) => tt.Id == Enums.ToolTypes.Unknown))
			{
				dataBase.ToolTypes.Add(Defaults.DefaultToolType);
			}
			return dataBase;
		}
	}
}
