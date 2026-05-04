using Autofac;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using Nop.Plugin.Misc.PaymentNotifications.Services;

namespace Nop.Plugin.Misc.PaymentNotifications
{
	public class DependencyRegistrar : IDependencyRegistrar
	{
		public void Register(ContainerBuilder builder, ITypeFinder typeFinder)
		{
			builder.RegisterType<PaymentNotificationsService>();
		}

		public int Order
		{
			get { return 0; }
		}
	}
}