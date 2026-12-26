using System;

using PX.Data;
using PX.Data.BQL;

namespace Acuminator.Tests.Tests.StaticAnalysis.BqlFieldWithIncorrectTypeArgument.Sources
{
	public sealed class ATMTerminalExt : PXCacheExtension<ATMTerminal>
	{
		#region SublocationID
		public abstract class sublocationID : BqlInt.Field<ATMTerminal.sublocationID> { }

		[PXInt]
		public int? SublocationID { get; set; }
		#endregion

		#region UsrBranchID
		public abstract class usrBranchID : BqlInt.Field<usrBranchID> { }

		[PXInt]
		public int? UsrBranchID { get; set; }
		#endregion

		#region UsrSublocationID
		public abstract class usrSublocationID : BqlInt.Field<usrBranchID> { }

		[PXInt]
		public int? UsrSublocationID { get; set; }
		#endregion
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
