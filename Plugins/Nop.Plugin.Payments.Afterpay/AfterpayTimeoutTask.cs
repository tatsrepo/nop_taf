using Nop.Core.Infrastructure;
using Nop.Core.Plugins;
using Nop.Plugin.Payments.Afterpay.Services;
using Nop.Services.Tasks;

namespace Nop.Plugin.Payments.Afterpay
{
	public class AfterpayTimeoutTask : ITask
	{
		public void Execute()
		{
			IPluginFinder pluginFinder = EngineContext.Current.Resolve<IPluginFinder>();

			var pluginDescriptor = pluginFinder.GetPluginDescriptorBySystemName("Payments.Afterpay");

			if (pluginDescriptor == null || !pluginDescriptor.Installed)
				return;

			AfterpayTaskService taskService = EngineContext.Current.Resolve<AfterpayTaskService>();

			taskService.Execute();
		}
	}
}

