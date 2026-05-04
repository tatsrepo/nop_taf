using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Services.Logging;
using Nop.Services.Orders;
using System;

namespace Nop.Plugin.Payments.PayStation.Services
{
	class PayStationTaskService
	{
		ILogger logger;
		IOrderService orderService;
		PayStationPaymentProcessor payStationPaymentProcessor;

		public PayStationTaskService(ILogger logger, IOrderService orderService, PayStationPaymentProcessor payStationPaymentProcessor)
		{
			this.logger = logger;
			this.orderService = orderService;
			this.payStationPaymentProcessor = payStationPaymentProcessor;
		}

		public void Execute()
		{
			//logger.Information("PayStation: Running Lookup Task");
			//orders that are still pending after 15 minutes
			//var orders = orderService.SearchOrders(0, 0, 0, 0, 0, 0, 0, null, DateTime.UtcNow.AddMinutes(-15), DateTime.UtcNow.AddMinutes(-15), null, null, null,null, null, null,0, 1337);
			var orders = orderService.SearchOrders(
				//createdFromUtc: DateTime.UtcNow.AddMinutes(-15), //WDV040
				createdToUtc: DateTime.UtcNow.AddMinutes(-15), 
				paymentMethodSystemName: "Payments.PayStation",
				os: OrderStatus.Pending,
				ps:	PaymentStatus.Pending);

			foreach (var order in orders)
			{
				if (order.PaymentMethodSystemName != "Payments.PayStation")
					continue;

				logger.Information(String.Format("PayStation: Order {0} is still pending after 15 minutes - running quicklookup now", order.Id));
				try
				{
					payStationPaymentProcessor.QuickLookup(order);
				}
				catch (Exception ex)
				{
					logger.Error("PayStation: Lookup Task Error", ex);
					//throw;
				}
			}
		}
	}
}
