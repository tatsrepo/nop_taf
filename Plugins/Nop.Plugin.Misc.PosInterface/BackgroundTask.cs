using Nop.Core.Infrastructure;
using Nop.Core.Plugins;
using Nop.Plugin.Misc.PosInterface.Services;
using Nop.Services.Tasks;

namespace Nop.Plugin.Misc.PosInterface
{
	public class BackgroundTask : ITask
	{
		public void Execute()
		{
			var pluginFinder = EngineContext.Current.Resolve<IPluginFinder>();
			var pluginDescriptor = pluginFinder.GetPluginDescriptorBySystemName("Misc.PosInterface");

			if (pluginDescriptor == null || !pluginDescriptor.Installed)
				return;

			var changeTrackerService = EngineContext.Current.Resolve<ChangeTrackerService>();

			changeTrackerService.Purge();
		}
	}
}