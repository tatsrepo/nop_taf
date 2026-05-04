using System;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Services.Logging;
using Nop.Services.Orders;

namespace Nop.Plugin.Payments.Laybuy.Services
{
	class LaybuyTaskService
	{
		ILogger logger;
		IOrderService orderService;
		IOrderProcessingService orderProcessingService;
		IStoreContext storeContext;
		LaybuyPaymentSettings settings;

		public LaybuyTaskService(
			ILogger logger,
			IOrderService orderService,
			IOrderProcessingService orderProcessingService,
			IStoreContext storeContext,
			LaybuyPaymentSettings settings)
		{
			this.logger = logger;
			this.orderService = orderService;
			this.orderProcessingService = orderProcessingService;
			this.storeContext = storeContext;
			this.settings = settings;

		}

		public void Execute()
		{
			if (settings.PurgeAfter == 0)
				return;

			logger.Information("Laybuy: Running Timeout Task");
			try
			{
				var orders = orderService.SearchOrders(
					storeId: storeContext.CurrentStore.Id, 
					createdToUtc: DateTime.UtcNow.AddDays(settings.PurgeAfter * -1),
					paymentMethodSystemName: "Payments.Laybuy",
					os: OrderStatus.Pending,
					ps:PaymentStatus.Pending);

				foreach (var order in orders)
				{
					if (order.PaymentMethodSystemName != "Payments.Laybuy")
						continue;

					logger.Information(String.Format("Laybuy: Order {0} : {1} is still unpaid after {2} day/s - cancelling now.", order.Id, order.CreatedOnUtc, settings.PurgeAfter));
					//cannot set notifyCustomer to true, it gives an exception
					orderProcessingService.CancelOrder(order, false);
				}
			}
			catch (Exception ex)
			{
				logger.Error("Laybuy: Timeout Task Error", ex);
				throw;
			}
		}
	}
}
