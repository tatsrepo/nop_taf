using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Services.Logging;
using Nop.Services.Orders;
using System;

namespace Nop.Plugin.Payments.Afterpay.Services
{
	class AfterpayTaskService
	{
		ILogger logger;
		IOrderService orderService;
		IOrderProcessingService orderProcessingService;
		IStoreContext storeContext;
		AfterpayPaymentSettings settings;

		public AfterpayTaskService(
			ILogger logger,
			IOrderService orderService,
			IOrderProcessingService orderProcessingService,
			IStoreContext storeContext,
			AfterpayPaymentSettings settings)
		{
			this.logger = logger;
			this.orderService = orderService;
			this.orderProcessingService = orderProcessingService;
			this.storeContext = storeContext;
			this.settings = settings;

		}

		public void Execute()
		{
			try
			{
				if (settings.PurgeAfter == 0)
					return;

				logger.Information("Afterpay: Running Timeout Task");
				var orders = orderService.SearchOrders(
					storeId: storeContext.CurrentStore.Id, 
					createdToUtc: DateTime.UtcNow.AddDays(settings.PurgeAfter * -1).Date,
					paymentMethodSystemName: "Payments.Afterpay",
					os: OrderStatus.Pending, 
					ps: PaymentStatus.Pending);

				foreach (var order in orders)
				{
					if (order.PaymentMethodSystemName != "Payments.Afterpay")
						continue;

					logger.Information(String.Format("Afterpay: Order {0} : {1} is still unpaid after {2} day/s - cancelling now.", order.Id, order.CreatedOnUtc, settings.PurgeAfter));
					//cannot set notifyCustomer to true, it gives an exception
					orderProcessingService.CancelOrder(order, false);
				}
			}
			catch (Exception ex)
			{
				logger.Error("Afterpay: Timeout Task Error", ex);
				throw;
			}
		}
	}
}
