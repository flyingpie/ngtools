using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using DnTools.Commands;
using DnTools.Commands.Packages;
using DnTools.Utils;
using DnTools.Utils.OutputWriters;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Packaging.Core;
using NuGet.Packaging.Signing;
using NuGet.ProjectModel;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;

namespace NgTools;

public static class Program
{
	public static async Task<int> Main(string[] args)
	{
		var p = new ServiceCollection()
			.AddCommands()
			.ConfigLogging()
			.AddSingleton<IOutputWriter, ConsoleTableOutputWriter>()
			.BuildServiceProvider()
			.ConfigLogging();

		return await new CommandBuilder().Build(t => p.GetRequiredService(t)).Parse(args).InvokeAsync();
	}
}

public static class ConfigurationExtensions
{
	public static IServiceCollection AddCommands(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);

		var types = typeof(AppRootCommand).Assembly.GetTypes().Where(t => !t.IsAbstract).ToList();

		foreach (var t in types)
		{
			services.AddTransient(t);
		}

		return services;
	}
}
