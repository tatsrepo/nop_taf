using Autofac;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;

namespace Nop.Plugin.Payments.Afterpay.Services
{
	public class DependencyRegistrar : IDependencyRegistrar
	{
		public void Register(ContainerBuilder builder, ITypeFinder typeFinder)
		{
			builder.RegisterType<AfterpayTaskService>().InstancePerRequest();
		}

		public int Order
		{
			get { return 0; }
		}
	}
}