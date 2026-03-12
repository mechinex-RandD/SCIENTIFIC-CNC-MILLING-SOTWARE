using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HSMAdvisor
{
	// Token: 0x02000003 RID: 3
	[LicenseProvider(typeof(Class41))]
	public class FieldWarning
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000022BF File Offset: 0x000004BF
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000022C7 File Offset: 0x000004C7
		public string FieldName { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000022D0 File Offset: 0x000004D0
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000022D8 File Offset: 0x000004D8
		public string Message { get; set; }

		// Token: 0x06000010 RID: 16 RVA: 0x0000A7A4 File Offset: 0x000089A4
		public FieldWarning(string fieldName, string message)
		{
			this.FieldName = fieldName;
			this.Message = message;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022E1 File Offset: 0x000004E1
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000A7C8 File Offset: 0x000089C8
		static FieldWarning()
		{
			LicenseManager.Validate(typeof(FieldWarning));
		}

		// Token: 0x04000006 RID: 6
		[CompilerGenerated]
		private string string_0;

		// Token: 0x04000007 RID: 7
		[CompilerGenerated]
		private string string_1;
	}
}
