using PX.Common;

namespace Acuminator.Tests.Tests.StaticAnalysis.Localization.Sources
{
	[PXLocalizable]
	public class NonStaticMessages
	{
		public const string First = "First", Second = "Second";

		public static readonly int Code = 0;

		public static int CodeProperty => 1;

		public static int GetCode()
		{
			const int code = 2;
			return code;
		}
	}

	[PXLocalizable]
	public static class StaticMessages
	{
		public const string Name = "Name";
	}
}