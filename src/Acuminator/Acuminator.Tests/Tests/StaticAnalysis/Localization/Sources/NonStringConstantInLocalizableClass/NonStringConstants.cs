using System;

using PX.Common;

namespace Acuminator.Tests.Tests.StaticAnalysis.Localization.Sources
{
	[PXLocalizable]
	public class NonStaticMessages
	{
		public const int Code = 0;
		public const int First = 1, Second = 2;
		public const string Name = "Name";
	}

	public static class Container
	{
		[PXLocalizable("Prefix")]
		public static class StaticMessages
		{
			public const object NullObject = null;
			public const DayOfWeek FirstDay = DayOfWeek.Monday;
			public const string Name = "Name";
		}
	}

	[PXLocalizable]
	public abstract class AbstractMessages
	{
		public const string Name = "Name";
		public const decimal Rate = 1.5m;
	}
}