using System;
using System.ComponentModel;

namespace HSMAdvisor
{
	// Token: 0x0200009F RID: 159
	[LicenseProvider(typeof(Class41))]
	public class HSMAdvisorEnums
	{
		// Token: 0x060007C2 RID: 1986 RVA: 0x000336D8 File Offset: 0x000318D8
		static HSMAdvisorEnums()
		{
			LicenseManager.Validate(typeof(HSMAdvisorEnums));
		}

		// Token: 0x020000A0 RID: 160
		[LicenseProvider(typeof(Class41))]
		public enum SilentMode
		{
			// Token: 0x040004AF RID: 1199
			All,
			// Token: 0x040004B0 RID: 1200
			ErrorsOnly,
			// Token: 0x040004B1 RID: 1201
			None,
			// Token: 0x040004B2 RID: 1202
			NoneTrueIfUnreachable
		}
	}
}
