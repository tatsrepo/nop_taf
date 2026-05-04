using Nop.Core.Infrastructure;
using Nop.Core.Plugins;
using Nop.Plugin.Misc.GiftVoucherInterface.Services;
using Nop.Services.Tasks;

namespace Nop.Plugin.Misc.GiftVoucherInterface
{
	public class BackgroundTask : ITask
	{
		public void Execute()
		{
			var pluginFinder = EngineContext.Current.Resolve<IPluginFinder>();
			var pluginDescriptor = pluginFinder.GetPluginDescriptorBySystemName("Misc.GiftVoucherInterface");

			if (pluginDescriptor == null || !pluginDescriptor.Installed)
				return;

			var giftCardService = EngineContext.Current.Resolve<CustomGiftCardService>();
			giftCardService.ExecuteBackgroundTask();
		}
	}
}

