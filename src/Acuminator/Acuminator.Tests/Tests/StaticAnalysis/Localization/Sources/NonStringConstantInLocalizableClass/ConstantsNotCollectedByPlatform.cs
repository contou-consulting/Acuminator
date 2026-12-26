using PX.Common;

namespace Acuminator.Tests.Tests.StaticAnalysis.Localization.Sources
{
	[PXLocalizable]
	public class NonPublicConstants
	{
		private const int PrivateCode = 0;
		protected const int ProtectedCode = 1;
		internal const int InternalCode = 2;
		protected internal const int ProtectedInternalCode = 3;
	}

	[PXLocalizable]
	public static class NestedTypesWithoutAttribute
	{
		public const string Name = "Name";

		public static class Nested
		{
			public const int Code = 0;
		}

		public enum NestedEnum
		{
			First,
			Second
		}
	}

	[PXLocalizable]
	public class BaseMessages
	{
		public const string Name = "Name";
	}

	public class DerivedWithoutAttribute : BaseMessages
	{
		public const int Code = 0;
	}

	[PXLocalizable]
	internal static class InternalMessages
	{
		public const int Code = 0;
	}

	internal static class InternalContainer
	{
		[PXLocalizable]
		public static class Messages
		{
			public const int Code = 0;
		}
	}

	public static class NotLocalizable
	{
		public const int Code = 0;
	}
}