using PX.Data;

namespace Acuminator.Tests.Tests.StaticAnalysis.ChangesInPXCache.Sources
{
	public class SOInvoiceEntry : PXGraph<SOInvoiceEntry, SOInvoice>
	{
		protected virtual void _(Events.FieldUpdated<SOInvoice, SOInvoice.refNbr> e)
		{
			e.Row.Status = "N";
			e.Cache.SetValueExt<SOInvoice.status>(e.Row, "N");
			e.Cache.SetDefaultExt<SOInvoice.status>(e.Row);
		}

		protected virtual void _(Events.RowUpdated<SOInvoice> e)
		{
			e.Cache.Update(e.Row);
		}

		protected virtual void SOInvoice_RowUpdated(PXCache sender, PXRowUpdatedEventArgs e)
		{
			sender.Update(e.Row);
		}
	}

	[PXHidden]
	public class SOInvoice : PXBqlTable, IBqlTable
	{
		#region RefNbr
		[PXDBString(8, IsKey = true, InputMask = "")]
		public string RefNbr { get; set; }
		public abstract class refNbr : PX.Data.BQL.BqlString.Field<refNbr> { }
		#endregion

		#region Status
		[PXDBString(1)]
		public string Status { get; set; }
		public abstract class status : PX.Data.BQL.BqlString.Field<status> { }
		#endregion
	}
}
