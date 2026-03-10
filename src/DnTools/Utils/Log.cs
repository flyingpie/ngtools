using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;

namespace DnTools.Utils;

public static class Log
{
	private const string LogTemplate = "[{Timestamp:HH:mm:ss} {Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}";

	private const string LogLevelEnvVar = "WTQ_LOG_LEVEL";

	private static ILoggerFactory _factory = NullLoggerFactory.Instance;

	public static ILoggerProvider Provider { get; private set; } = NullLoggerProvider.Instance;

	public static IServiceCollection ConfigLogging(this IServiceCollection services)
	{
		return Guard
			.Against.Null(services)
			.Configure<SimpleConsoleFormatterOptions>(opts =>
			{
				//
				opts.SingleLine = true;
			})
			.AddLogging(conf =>
			{
				conf.SetMinimumLevel(LogLevel.Trace)
					.AddConsole(opts =>
					{
						//
						// Use standard error for all log messages, so we keep standard out clear for piping to a file.
						// E.g. "dtr tenants list > tenants.txt", will not put any log messages in "tenants.txt".
						opts.LogToStandardErrorThreshold = LogLevel.Trace;
						opts.FormatterName = "simple";
					});
			});
	}

	public static IServiceProvider ConfigLogging(this IServiceProvider provider)
	{
		Guard.Against.Null(provider);

		_factory = provider.GetRequiredService<ILoggerFactory>();

		return provider;
	}

	public static ILogger For<T>()
	{
		return _factory.CreateLogger<T>();
	}

	public static ILogger For(Type type)
	{
		Guard.Against.Null(type);

		return _factory.CreateLogger(type);
	}

	public static ILogger For(string category)
	{
		Guard.Against.NullOrWhiteSpace(category);

		return _factory.CreateLogger(category);
	}
}
