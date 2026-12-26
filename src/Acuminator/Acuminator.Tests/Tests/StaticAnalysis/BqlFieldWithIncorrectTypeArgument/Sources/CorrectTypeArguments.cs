using System;

using PX.Data;
using PX.Data.BQL;

namespace Acuminator.Tests.Tests.StaticAnalysis.BqlFieldWithIncorrectTypeArgument.Sources
{
	[PXHidden]
	public class ATMTerminal : PXBqlTable, IBqlTable
	{
		#region SublocationID
		public abstract class sublocationID : PX.Data.BQL.BqlInt.Field<ATMTerminal.sublocationID> { }

		[PXInt]
		public virtual int? SublocationID { get; set; }
		#endregion

		#region TerminalID
		public abstract class terminalID : BqlInt.Field<terminalID> { }

		[PXInt]
		public virtual int? TerminalID { get; set; }
		#endregion

		#region Status
		public abstract class status : IBqlField { }

		[PXString]
		public virtual string Status { get; set; }
		#endregion
	}

	// Does not redeclare the BQL field terminalID from the base DAC
	[PXHidden]
	public class DerivedTerminal : ATMTerminal
	{
		public new abstract class sublocationID : BqlInt.Field<sublocationID> { }
	}

	public sealed class ATMTerminalExt : PXCacheExtension<ATMTerminal>
	{
		public abstract class sublocationID : BqlInt.Field<ATMTerminalExt.sublocationID> { }
	}
}
