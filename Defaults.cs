using System;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisorDatabase.MainDataBase
{
	// Token: 0x02000029 RID: 41
	public static class Defaults
	{
		// Token: 0x040001B4 RID: 436
		public static ToolType DefaultToolType = new ToolType
		{
			Id = Enums.ToolTypes.Unknown,
			Name = "Unknown",
			Name_Translated = "Unknown",
			Short_name = "Unknown",
			Short_name_Translated = "Unknown",
			Priority = 1.0
		};

		// Token: 0x040001B5 RID: 437
		public static ToolMaterial DefaultToolMaterial = new ToolMaterial
		{
			Id = Enums.ToolMaterials.Unknown,
			Name = "Unknown",
			Name_Translated = "Unknown"
		};

		// Token: 0x040001B6 RID: 438
		public static ToolCoating DefaultToolCoating = new ToolCoating
		{
			Id = Enums.ToolCoatings.Unknown,
			Name = "Unknown",
			Name_Translated = "Unknown"
		};
	}
}
