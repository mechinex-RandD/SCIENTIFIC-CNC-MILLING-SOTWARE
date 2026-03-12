using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor.Modules.Calculators
{
	// Token: 0x020001A6 RID: 422
	[LicenseProvider(typeof(Class41))]
	internal static class FluteRecommendation
	{
		// Token: 0x06001341 RID: 4929 RVA: 0x000A1B30 File Offset: 0x0009FD30
		[return: TupleElementNames(new string[]
		{
			"MinFlutes",
			"MaxFlutes"
		})]
		public static ValueTuple<int, int> GetRecommendedFluteRange(Enums.ToolTypes toolType, double group)
		{
			if (toolType == Enums.ToolTypes.ThreadMill)
			{
				return new ValueTuple<int, int>(0, 0);
			}
			if (toolType == Enums.ToolTypes.VbitEngraver)
			{
				return new ValueTuple<int, int>(1, 1);
			}
			if (toolType == Enums.ToolTypes.ChamferMill)
			{
				return new ValueTuple<int, int>(2, 5);
			}
			if (toolType == Enums.ToolTypes.HPEndMill)
			{
				if (FluteRecommendation.smethod_0(group, 16.0, 0.0001))
				{
					return new ValueTuple<int, int>(1, 3);
				}
				if (FluteRecommendation.smethod_0(group, 16.1, 0.0001))
				{
					return new ValueTuple<int, int>(1, 3);
				}
			}
			else
			{
				if (FluteRecommendation.smethod_0(group, 16.0, 0.0001))
				{
					return new ValueTuple<int, int>(2, 3);
				}
				if (FluteRecommendation.smethod_0(group, 16.1, 0.0001))
				{
					return new ValueTuple<int, int>(2, 3);
				}
			}
			if (toolType == Enums.ToolTypes.WoodRuff)
			{
				return new ValueTuple<int, int>(4, 0);
			}
			if (toolType == Enums.ToolTypes.IndexedDrill)
			{
				return new ValueTuple<int, int>(1, 1);
			}
			Enums.ToolTypes[] array = new Enums.ToolTypes[5];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.EF1F767A7F3442B6FD74845D56EA00F75B52F71267FF326D905DAFD60DD3F750).FieldHandle);
			if (array.Contains(toolType))
			{
				return new ValueTuple<int, int>(2, 2);
			}
			if (toolType == Enums.ToolTypes.Counterbore)
			{
				return new ValueTuple<int, int>(3, 6);
			}
			if (toolType == Enums.ToolTypes.Reamer)
			{
				return new ValueTuple<int, int>(4, 8);
			}
			if (toolType == Enums.ToolTypes.IndexedFaceMill)
			{
				return new ValueTuple<int, int>(3, 8);
			}
			if (toolType == Enums.ToolTypes.HelicalIndexedEndMill)
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (toolType == Enums.ToolTypes.HighFeedMill)
			{
				return new ValueTuple<int, int>(2, 6);
			}
			if (new Enums.ToolTypes[]
			{
				Enums.ToolTypes.SolidBallMill,
				Enums.ToolTypes.IndexedBallMill
			}.Contains(toolType))
			{
				return new ValueTuple<int, int>(2, 4);
			}
			if (FluteRecommendation.smethod_0(group, 30.0, 0.0001))
			{
				return new ValueTuple<int, int>(1, 2);
			}
			if (FluteRecommendation.smethod_0(group, 30.1, 0.0001))
			{
				return new ValueTuple<int, int>(1, 2);
			}
			if (FluteRecommendation.smethod_0(group, 30.2, 0.0001))
			{
				return new ValueTuple<int, int>(1, 3);
			}
			if (FluteRecommendation.smethod_0(group, 18.0, 0.0001))
			{
				return new ValueTuple<int, int>(2, 4);
			}
			if (FluteRecommendation.smethod_0(group, 18.1, 0.0001))
			{
				return new ValueTuple<int, int>(3, 4);
			}
			if (FluteRecommendation.smethod_0(group, 18.2, 0.0001))
			{
				return new ValueTuple<int, int>(3, 5);
			}
			if (FluteRecommendation.smethod_0(group, 13.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (FluteRecommendation.smethod_0(group, 1.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 4);
			}
			if (FluteRecommendation.smethod_0(group, 2.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 5);
			}
			if (FluteRecommendation.smethod_0(group, 3.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 5);
			}
			if (FluteRecommendation.smethod_0(group, 3.1, 0.0001))
			{
				return new ValueTuple<int, int>(4, 5);
			}
			if (FluteRecommendation.smethod_0(group, 3.2, 0.0001))
			{
				return new ValueTuple<int, int>(4, 5);
			}
			if (FluteRecommendation.smethod_0(group, 3.5, 0.0001))
			{
				return new ValueTuple<int, int>(4, 5);
			}
			if (FluteRecommendation.smethod_0(group, 4.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (FluteRecommendation.smethod_0(group, 4.1, 0.0001))
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (FluteRecommendation.smethod_0(group, 5.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (FluteRecommendation.smethod_0(group, 5.1, 0.0001))
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (FluteRecommendation.smethod_0(group, 6.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 7);
			}
			if (FluteRecommendation.smethod_0(group, 7.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 8);
			}
			if (FluteRecommendation.smethod_0(group, 7.1, 0.0001))
			{
				return new ValueTuple<int, int>(4, 7);
			}
			if (FluteRecommendation.smethod_0(group, 7.2, 0.0001))
			{
				return new ValueTuple<int, int>(4, 7);
			}
			if (FluteRecommendation.smethod_0(group, 8.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (FluteRecommendation.smethod_0(group, 9.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (FluteRecommendation.smethod_0(group, 10.0, 0.0001))
			{
				return new ValueTuple<int, int>(5, 7);
			}
			if (FluteRecommendation.smethod_0(group, 20.0, 0.0001))
			{
				return new ValueTuple<int, int>(5, 7);
			}
			if (FluteRecommendation.smethod_0(group, 21.0, 0.0001))
			{
				return new ValueTuple<int, int>(5, 8);
			}
			if (FluteRecommendation.smethod_0(group, 22.0, 0.0001))
			{
				return new ValueTuple<int, int>(4, 6);
			}
			if (FluteRecommendation.smethod_0(group, 22.1, 0.0001))
			{
				return new ValueTuple<int, int>(5, 7);
			}
			if (FluteRecommendation.smethod_0(group, 22.2, 0.0001))
			{
				return new ValueTuple<int, int>(6, 8);
			}
			return new ValueTuple<int, int>(3, 5);
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x00008EEA File Offset: 0x000070EA
		private static bool smethod_0(double double_0, double double_1, double double_2 = 0.0001)
		{
			return Math.Abs(double_0 - double_1) < double_2;
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x000A206C File Offset: 0x000A026C
		static FluteRecommendation()
		{
			LicenseManager.Validate(typeof(FluteRecommendation));
		}
	}
}
