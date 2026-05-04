using System.Collections.Generic;
using System.Linq;
using Nop.Core.Data;
using Nop.Plugin.Misc.PosInterface.Domain;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.PosInterface.Services
{
	public class PosMappingService
	{
		IRepository<PosMapping> repository;
		ILogger logger;

		public PosMappingService(IRepository<PosMapping> repository, ILogger logger)
		{
			this.repository = repository;
			this.logger = logger;
		}

		public List<PosMapping> GetMappingsByTypeAndKey(string type, string key)
		{
			return repository.Table.Where(m => m.FromType == type && m.FromKey == key).ToList();
		}

		public List<PosMapping> GetAllMappings()
		{
			return repository.Table
				.OrderBy(m => m.FromType)
				.ThenBy(m => m.FromKey)
				.ThenBy(m => m.ToType)
				.ThenBy(m => m.ToId)
				.ToList();
		}
	}
}
