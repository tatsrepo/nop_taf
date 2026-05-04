using Autofac;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;

namespace Nop.Plugin.Payments.PayStation.Services
{
	public class DependencyRegistrar : IDependencyRegistrar
	{
		public void Register(ContainerBuilder builder, ITypeFinder typeFinder)
		{
			builder.RegisterType<PayStationTaskService>();
			builder.RegisterType<PayStationPaymentProcessor>();
		}

		public int Order
		{
			get { return 0; }
		}
	}
}