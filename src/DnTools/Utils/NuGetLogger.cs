using NuGet.Common;

namespace DnTools.Utils;

public class NuGetLogger : LoggerBase
{
	public override void Log(ILogMessage message)
	{
		// Serilog.Log.Verbose<LogLevel, string>("[NuGet] {level} {msg}", message.Level, message.FormatWithCode());
	}

	// public virtual Task LogAsync(ILogMessage message)
	// {
	// 	// Serilog.Log.Verbose<LogLevel, string>("[NuGet] {level} {msg}", message.Level, message.FormatWithCode());
	// 	return Task.CompletedTask;
	// }

	public override Task LogAsync(ILogMessage message)
	{
		return Task.CompletedTask;
	}
}
