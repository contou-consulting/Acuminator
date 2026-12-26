using System;

using PX.Data;
using PX.Data.BQL;

namespace Acuminator.Tests.Tests.StaticAnalysis.BqlFieldWithIncorrectTypeArgument.Sources
{
	[PXHidden]
	public class ATMTerminal : PXBqlTable, IBqlTable
	{
		#region SublocationID
		public abstract class sublocationID : PX.Data.BQL.BqlInt.Field<ATMSublocation.sublocationID> { }

		[PXInt]
		public virtual int? SublocationID { get; set; }
		#endregion

		#region BranchID
		public abstract class branchID : BqlInt.Field<branchID> { }

		[PXInt]
		public virtual int? BranchID { get; set; }
		#endregion

		#region TerminalID
		public abstract class terminalID : BqlInt.Field<branchID> { }

		[PXInt]
		public virtual int? TerminalID { get; set; }
		#endregion
	}

	[PXHidden]
	public class ATMSublocation : PXBqlTable, IBqlTable
	{
		#region SublocationID
		public abstract class sublocationID : PX.Data.BQL.BqlInt.Field<sublocationID> { }

		[PXInt]
		public virtual int? SublocationID { get; set; }
		#endregion
	}
}
