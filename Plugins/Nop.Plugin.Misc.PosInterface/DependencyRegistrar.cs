using Autofac;
using Autofac.Core;
using Nop.Core.Data;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using Nop.Data;
using Nop.Plugin.Misc.PosInterface.Data;
using Nop.Plugin.Misc.PosInterface.Domain;
using Nop.Plugin.Misc.PosInterface.Services;
using Nop.Web.Framework.Mvc;

namespace Nop.Plugin.Misc.PosInterface
{
	public class DependencyRegistrar : IDependencyRegistrar
	{
		private const string CONTEXT_NAME = "nop_object_context_pos_interface";

		public void Register(ContainerBuilder builder, ITypeFinder typeFinder)
		{
			this.RegisterPluginDataContext<PosInterfaceObjectContext>(builder, CONTEXT_NAME);

			builder.RegisterType<EfRepository<TrackedChange>>().As<IRepository<TrackedChange>>().WithParameter(ResolvedParameter.ForNamed<IDbContext>(CONTEXT_NAME)).InstancePerRequest();
			builder.RegisterType<EfRepository<PosMapping>>().As<IRepository<PosMapping>>().WithParameter(ResolvedParameter.ForNamed<IDbContext>(CONTEXT_NAME)).InstancePerRequest();
			builder.RegisterType<EfRepository<PosSizeRange>>().As<IRepository<PosSizeRange>>().WithParameter(ResolvedParameter.ForNamed<IDbContext>(CONTEXT_NAME)).InstancePerRequest();

			builder.RegisterType<PosInterfaceService>().InstancePerRequest();
			builder.RegisterType<AltLoggerService>().InstancePerRequest();
			builder.RegisterType<ChangeTrackerService>().InstancePerRequest();
			builder.RegisterType<PosMappingService>().InstancePerRequest();
			builder.RegisterType<PosSizeRangeService>().InstancePerRequest();
		}

		public int Order
		{
			get { return 0; }
		}
	}
}