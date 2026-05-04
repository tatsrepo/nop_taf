using Nop.Core.Infrastructure;
using Nop.Core.Plugins;
using Nop.Plugin.Payments.Laybuy.Services;
using Nop.Services.Tasks;

namespace Nop.Plugin.Payments.Laybuy
{
	public class LaybuyTimeoutTask : ITask
	{
		public void Execute()
		{
			IPluginFinder pluginFinder = EngineContext.Current.Resolve<IPluginFinder>();

			var pluginDescriptor = pluginFinder.GetPluginDescriptorBySystemName("Payments.Laybuy");

			if (pluginDescriptor == null || !pluginDescriptor.Installed)
				return;

			LaybuyTaskService taskService = EngineContext.Current.Resolve<LaybuyTaskService>();

			taskService.Execute();
		}
	}
}

