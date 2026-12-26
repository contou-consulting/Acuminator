using PX.Data;

namespace Acuminator.Tests.Tests.StaticAnalysis.ChangesInPXCache.Sources
{
	public class SOInvoiceEntry : PXGraph<SOInvoiceEntry, SOInvoice>
	{
		public PXSelect<Customer> Customers;

		protected virtual void _(Events.FieldUpdated<SOInvoice, SOInvoice.refNbr> e)
		{
			Customer customer = Customers.Select();

			Customers.Update(customer);
			Customers.Cache.Update(customer);
			this.Caches[typeof(Customer)].Update(customer);
			this.Caches<Customer>().Update(customer);
			UpdateRow(customer, Customers.Cache);

			var cache = Customers.Cache;
			cache.Update(customer);
		}

		protected virtual void SOInvoice_RefNbr_FieldUpdated(PXCache sender, PXFieldUpdatedEventArgs e)
		{
			Customer customer = Customers.Select();

			Customers.Update(customer);
			sender.Graph.Caches[typeof(Customer)].Update(customer);
			UpdateRow(customer, Customers.Cache);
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

	[PXHidden]
	public class Customer : PXBqlTable, IBqlTable
	{
		#region AcctCD
		[PXDBString(8, IsKey = true, InputMask = "")]
		public string AcctCD { get; set; }
		public abstract class acctCD : PX.Data.BQL.BqlString.Field<acctCD> { }
		#endregion
	}
}
