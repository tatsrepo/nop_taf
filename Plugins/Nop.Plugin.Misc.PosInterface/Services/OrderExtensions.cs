using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using System;
using System.Linq;

namespace Nop.Plugin.Misc.PosInterface.Services
{
    public static class OrderExtensions
    {
        public static Shipment CreateSingleShipment(this Order order)
        {
            var shipment = new Shipment
            {
                CreatedOnUtc = DateTime.UtcNow,
                Order = order,
            };

            //convert order items to shipment items
            var shipmentItems = order.OrderItems.Select(oi => new ShipmentItem
            {
                OrderItemId = oi.Id,
                Quantity = oi.Quantity,
                Shipment = shipment,
            });

            foreach (var si in shipmentItems)
                shipment.ShipmentItems.Add(si);

            //calculate total weight

            decimal? totalWeight = null;

            foreach (var orderItem in order.OrderItems)
            {
                var orderItemTotalWeight = orderItem.ItemWeight.HasValue ? orderItem.ItemWeight * orderItem.Quantity : null;
                if (orderItemTotalWeight.HasValue)
                {
                    if (!totalWeight.HasValue)
					{
                        totalWeight = 0;
					}
                    totalWeight += orderItemTotalWeight.Value;
                }
            }

            shipment.TotalWeight = totalWeight;

            //all done
            return shipment;
        }
    }
}
