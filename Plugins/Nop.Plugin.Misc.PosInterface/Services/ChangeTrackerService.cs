using System;
using System.Collections.Generic;
using System.Linq;
using Nop.Core.Data;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Events;
using Nop.Plugin.Misc.PosInterface.Domain;
using Nop.Services.Events;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.PosInterface.Services
{
	public class ChangeTrackerService :
		IConsumer<EntityUpdated<Customer>>,
		IConsumer<EntityUpdated<Order>>
	{
		IRepository<TrackedChange> repository;
		ILogger logger;
		PosInterfaceSettings settings;

		public ChangeTrackerService(IRepository<TrackedChange> repository, ILogger logger, PosInterfaceSettings settings)
		{
			this.repository = repository;
			this.logger = logger;
			this.settings = settings;
		}

		public void HandleEvent(EntityUpdated<Customer> updateEvent)
		{
			//ignore guest users
			if (!updateEvent.Entity.IsRegistered())
				return;

			var change = repository.Table
				.Where(c => c.CustomerId == updateEvent.Entity.Id)
				.FirstOrDefault();

			if (change != null)
			{
				change.ChangeDate = DateTime.Now;
				change.Received = false;
				repository.Update(change);
			}
			else
			{
				repository.Insert(new TrackedChange
				{
					ChangeDate = DateTime.Now,
					CustomerId = updateEvent.Entity.Id,
				});
			}
		}

		public void HandleEvent(EntityUpdated<Order> updateEvent)
		{
			//WDV031 - Included Refunds
			switch (updateEvent.Entity.PaymentStatus)
			{
				case PaymentStatus.Pending:
				case PaymentStatus.Authorized:
				case PaymentStatus.Voided:
					return;
			}

			var change = repository.Table
				.Where(c => c.OrderId == updateEvent.Entity.Id)
				.FirstOrDefault();

			if (change != null)
			{
				change.ChangeDate = DateTime.Now;
				change.Received = false;
				repository.Update(change);
			}
			else
			{
				repository.Insert(new TrackedChange
				{
					ChangeDate = DateTime.Now,
					OrderId = updateEvent.Entity.Id,
				});
			}
		}

		public List<TrackedChange> GetCustomerChanges()
		{
			return repository.Table
				.Where(c => c.CustomerId != null)
				.Where(c => !c.Received)
				.ToList();
		}

		public List<TrackedChange> GetOrderChanges()
		{
			return repository.Table
				.Where(c => c.OrderId != null)
				.Where(c => !c.Received)
				.ToList();
		}

		public void DiscardCustomerChange(Customer customer)
		{
			foreach (var change in repository.Table.Where(c => c.CustomerId == customer.Id).ToList())
			{
				repository.Delete(change);
			}
		}

		public void DiscardTrackedChange(TrackedChange change)
		{
			repository.Delete(change);
		}

		public void SetReceived(List<int> changeIDs)
		{
			foreach (var c in repository.Table
				.Where(c => changeIDs.Contains(c.Id))
				.ToList())
			{
				c.Received = true;
				repository.Update(c);
			}
		}

		public void Purge()
		{
			var cutoff = DateTime.Today - new TimeSpan(settings.PurgeAfter, 0, 0, 0);

			foreach (var change in repository.Table.Where(c => c.ChangeDate <= cutoff).ToList())
			{ 
				repository.Delete(change);
			}
		}
	}
}