using Autofac;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using Nop.Plugin.Misc.CorpQueryPlugin.Services;

namespace Nop.Plugin.Misc.CorpQueryPlugin
{
	public class DependencyRegistrar : IDependencyRegistrar
	{
		public void Register(ContainerBuilder builder, ITypeFinder typeFinder)
		{
			builder.RegisterType<CorpQueryService>();
		}

		public int Order
		{
			get { return 0; }
		}
	}
}