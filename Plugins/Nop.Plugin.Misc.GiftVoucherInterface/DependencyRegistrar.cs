using Autofac;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using Nop.Plugin.Misc.GiftVoucherInterface.Services;
using Nop.Services.Orders;

namespace Nop.Plugin.Misc.GiftVoucherInterface
{
	public class DependencyRegistrar : IDependencyRegistrar
	{
		public void Register(ContainerBuilder builder, ITypeFinder typeFinder)
		{
			builder.RegisterType<CustomGiftCardService>().As<IGiftCardService>().AsSelf(); // register as both IGiftCardService and CustomGiftCardService
		}

		public int Order
		{
			get { return 1; } //important
		}
	}
}