using System;

using PX.Data;
using PX.Data.BQL;

namespace Acuminator.Tests.Tests.StaticAnalysis.BqlFieldWithIncorrectTypeArgument.Sources
{
	[PXHidden]
	public class DerivedTerminal : ATMTerminal
	{
		public new abstract class sublocationID : BqlInt.Field<ATMTerminal.sublocationID> { }
	}

	[PXHidden]
	public class ATMTerminal : PXBqlTable, IBqlTable
	{
		#region SublocationID
		public abstract class sublocationID : BqlInt.Field<sublocationID> { }

		[PXInt]
		public virtual int? SublocationID { get; set; }
		#endregion
	}
}
