using PX.Data;

namespace Acuminator.Tests.Tests.StaticAnalysis.ChangesInPXCache.Sources
{
	public class SOInvoiceEntry : PXGraph<SOInvoiceEntry, SOInvoice>
	{
		public PXSelect<SOInvoice> Invoices;

		protected virtual void _(Events.FieldUpdated<SOInvoice, SOInvoice.refNbr> e)
		{
			Invoices.Update(e.Row);
			Invoices.Cache.Update(e.Row);
			this.Caches[typeof(SOInvoice)].Update(e.Row);
			this.Caches<SOInvoice>().Update(e.Row);
		}

		protected virtual void SOInvoice_RefNbr_FieldUpdated(PXCache sender, PXFieldUpdatedEventArgs e)
		{
			Invoices.Update((SOInvoice)e.Row);
			Caches[typeof(SOInvoice)].Update(e.Row);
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
