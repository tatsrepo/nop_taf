using System;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.PosInterface.Services
{
	public class AltLoggerService
	{
		readonly ILogger logger;

		public AltLoggerService(ILogger logger)
		{
			this.logger = logger;
		}

		public void Information(string format, params object[] args)
		{
			logger.Information(String.Format(format, args));
		}

		public void Warning(string format, params object[] args)
		{
			logger.Warning(String.Format(format, args));
		}

		public void Error(string format, params object[] args)
		{
			logger.Error(String.Format(format, args));
		}

		public void Fatal(string format, params object[] args)
		{
			logger.Fatal(String.Format(format, args));
		}

		public void Debug(string format, params object[] args)
		{
			logger.Debug(String.Format(format, args));
		}
	}
}