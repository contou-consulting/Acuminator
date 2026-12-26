using System;

using PX.Data;
using PX.Data.BQL;

namespace Acuminator.Tests.Tests.StaticAnalysis.BqlFieldWithIncorrectTypeArgument.Sources
{
	[PXHidden]
	public class GenericDac<T> : PXBqlTable, IBqlTable
	{
		// The type argument is a type parameter, the BQL field is specified by the derived type
		public abstract class IntField<TSelf> : BqlInt.Field<TSelf>
		where TSelf : IntField<TSelf>
		{ }

		public abstract class terminalID : IntField<terminalID> { }

		public abstract class sublocationID : BqlInt.Field<sublocationID> { }
	}
}
