using PX.Data;

namespace Acuminator.Tests.Tests.StaticAnalysis.ChangesInPXCache.Sources
{
	public class SOInvoiceEntry : PXGraph<SOInvoiceEntry, SOInvoice>
	{
		// Generic event handlers
		protected virtual void _(Events.FieldUpdated<SOInvoice.refNbr> e)
		{
			var row = (SOInvoice)e.Row;
			row.Status = "N";
			row = (SOInvoice)e.Cache.Update(row);
		}

		protected virtual void _(Events.FieldUpdated<SOInvoice, SOInvoice.refNbr> e)
		{
			e.Cache?.Update(e.Row);
			((PXCache<SOInvoice>)e.Cache).Update(e.Row);

			var cache = e.Cache;
			cache.Update(e.Row);
		}

		// Classic event handler
		protected virtual void SOInvoice_RefNbr_FieldUpdated(PXCache sender, PXFieldUpdatedEventArgs e)
		{
			sender.Update(e.Row);
		}
	}

	public class StatusAttribute : PXEventSubscriberAttribute, IPXFieldUpdatedSubscriber
	{
		public void FieldUpdated(PXCache sender, PXFieldUpdatedEventArgs e)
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
