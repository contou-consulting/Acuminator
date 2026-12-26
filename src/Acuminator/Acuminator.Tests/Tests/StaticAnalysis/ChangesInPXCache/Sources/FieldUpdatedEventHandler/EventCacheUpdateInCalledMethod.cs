using PX.Data;

namespace Acuminator.Tests.Tests.StaticAnalysis.ChangesInPXCache.Sources
{
	public class SOInvoiceEntry : PXGraph<SOInvoiceEntry, SOInvoice>
	{
		protected virtual void _(Events.FieldUpdated<SOInvoice, SOInvoice.refNbr> e)
		{
			UpdateRow(e.Row, e.Cache);
			UpdateRow(cache: e.Cache, row: e.Row);
		}

		protected virtual void SOInvoice_RefNbr_FieldUpdated(PXCache sender, PXFieldUpdatedEventArgs e)
		{
			UpdateRow(e.Row, sender);
		}

		private void UpdateRow(object row, PXCache cache)
		{
			cache.Update(row);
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
