using System.Collections.Generic;
using System.Linq;
using Nop.Core.Data;
using Nop.Plugin.Misc.PosInterface.Domain;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.PosInterface.Services
{
	public class PosSizeRangeService
	{
		IRepository<PosSizeRange> repository;
		ILogger logger;

		public PosSizeRangeService(IRepository<PosSizeRange> repository, ILogger logger)
		{
			this.repository = repository;
			this.logger = logger;
		}

		public List<PosSizeRange> GetAllMappings()
		{
			return repository.Table.ToList();
		}

		public int RangeSize(string dept, string size)
		{
			return repository.Table.Where(m => m.Dept == dept && m.Size == size).ToList().Count();
		}
	}
}
