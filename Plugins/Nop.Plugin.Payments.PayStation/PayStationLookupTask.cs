using Nop.Core.Infrastructure;
using Nop.Core.Plugins;
using Nop.Plugin.Payments.PayStation.Services;
using Nop.Services.Tasks;

namespace Nop.Plugin.Payments.PayStation
{
	public class PayStationLookupTask : ITask
	{
		public void Execute()
		{
			IPluginFinder pluginFinder = EngineContext.Current.Resolve<IPluginFinder>();

			var pluginDescriptor = pluginFinder.GetPluginDescriptorBySystemName("Payments.PayStation");

			if (pluginDescriptor == null || !pluginDescriptor.Installed)
				return;

			PayStationTaskService taskService = EngineContext.Current.Resolve<PayStationTaskService>();

			taskService.Execute();
		}
	}
}

