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
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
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
	public static async Task Main(string[] args)
	{
		await new TestCommand().ExecuteAsync();
		return;

		// var p = new ServiceCollection()
		// 	// .AddTransient<IOutput, ConsoleOutput>()
		// 	.AddCommands()
		// 	.BuildServiceProvider();
		//
		// return await new CommandBuilder().Build(t => p.GetRequiredService(t)).Parse(args).InvokeAsync();

		// Console.WriteLine("Hello, World!");
		//
		// // MSBuildLocator.RegisterDefaults();
		//
		// var rootDir = "/home/marco/workspace/flyingpie/wtq_1";
		//
		// var ngLibs = GetProjectReferences(rootDir);
		//
		// var assemblies = await GetAssembliesFromProjectReferencesAsync(ngLibs);
		//
		// var analyzers = GetAnalyzersFromAssemblies(assemblies).GroupBy(a => a.Id).Select(g => g.First()).ToList();
		//
		// var editorconfig = CreateEditorconfig(analyzers);
		// await File.WriteAllTextAsync(Path.Combine(rootDir, ".globalconfig"), editorconfig);
		//
		// var dbg = 2;
	}

	private static IEnumerable<LockFileLibrary> GetProjectReferences(string rootDir)
	{
		var projectAssetJsons = Directory.GetFiles(rootDir, "project.assets.json", SearchOption.AllDirectories);
		foreach (var projectAssetJson in projectAssetJsons)
		{
			var lockFile = LockFileUtilities.GetLockFile(projectAssetJson, NullLogger.Instance);
			foreach (var lib in lockFile.Libraries)
			{
				yield return lib;
			}
		}
	}

	private static async Task<IEnumerable<Assembly>> GetAssembliesFromProjectReferencesAsync(IEnumerable<LockFileLibrary> ngLibs)
	{
		var asses = new List<Assembly>();
		foreach (var lib in ngLibs.GroupBy(l => l.Name).Select(g => g.First()))
		{
			if (!lib.Type.Equals("package", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			// Console.WriteLine($"LIB:[{lib.Type}] {lib.Name} {lib.Version}");

			var ass = await GetAnalyzerReferences(lib.Name, lib.Version);
			asses.AddRange(ass);
		}

		return asses.GroupBy(a => a.FullName).Select(g => g.First()).ToList();
	}

	private static IEnumerable<AnalyzerRule> GetAnalyzersFromAssemblies(IEnumerable<Assembly> assemblies)
	{
		foreach (var type in assemblies.SelectMany(a => a.GetTypes()))
		{
			if (type.IsAbstract || type.IsInterface || !typeof(DiagnosticAnalyzer).IsAssignableFrom(type))
			{
				continue;
			}

			var analyzer = (DiagnosticAnalyzer)Activator.CreateInstance(type)!;
			foreach (var diagnostic in analyzer.SupportedDiagnostics)
			{
				yield return new AnalyzerRule(
					diagnostic.Id,
					diagnostic.Title.ToString(CultureInfo.InvariantCulture),
					diagnostic.HelpLinkUri,
					diagnostic.IsEnabledByDefault,
					diagnostic.DefaultSeverity,
					diagnostic.IsEnabledByDefault ? diagnostic.DefaultSeverity : null
				);
			}
		}
	}

	private static async Task<Assembly[]> GetAnalyzerReferences(string packageId, NuGetVersion version)
	{
		var logger = NullLogger.Instance;
		var cancellationToken = CancellationToken.None;

		var settings = Settings.LoadDefaultSettings(null);
		var globalPackagesFolder = SettingsUtility.GetGlobalPackagesFolder(settings);
		var source = "https://api.nuget.org/v3/index.json";

		var cache = new SourceCacheContext();
		var repository = Repository.Factory.GetCoreV3(source);
		var resource = await repository.GetResourceAsync<FindPackageByIdResource>();

		// Get the package from the global cache or download it
		var package = GlobalPackagesFolderUtility.GetPackage(new PackageIdentity(packageId, version), globalPackagesFolder);
		if (package is null || package.Status is DownloadResourceResultStatus.NotFound)
		{
			// Download the package
			using var packageStream = new MemoryStream();
			_ = await resource.CopyNupkgToStreamAsync(packageId, version, packageStream, cache, logger, cancellationToken);

			_ = packageStream.Seek(0, SeekOrigin.Begin);

			// Add it to the global package folder
			package = await GlobalPackagesFolderUtility.AddPackageAsync(
				source,
				new PackageIdentity(packageId, version),
				packageStream,
				globalPackagesFolder,
				parentId: Guid.Empty,
				ClientPolicyContext.GetClientPolicy(settings, logger),
				logger,
				cancellationToken
			);
		}

		// Load all analyzers DLLs from the NuGet packages
		var result = new List<Assembly>();
		var groups = package.PackageReader.GetFiles("analyzers").GroupBy(Path.GetDirectoryName).ToArray();
		foreach (var group in groups)
		{
			var context = new AssemblyLoadContext(null);
			foreach (var file in group)
			{
				try
				{
					using var stream = package.PackageReader.GetStream(file);
					result.Add(context.LoadFromStream(stream));
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex);
				}
			}
		}

		return [.. result];
	}

	private static string CreateEditorconfig(IEnumerable<AnalyzerRule> rules)
	{
		var maxIdLength = rules.Max(r => r.Id.Length);
		var sb = new StringBuilder();
		foreach (var rule in rules.OrderBy(rule => rule.Id).ThenBy(rule => rule.Title))
		{
			// var currentRuleConfiguration = currentConfiguration.Rules.FirstOrDefault(r => r.Id == rule.Id);
			// var severity = currentRuleConfiguration != null ? currentRuleConfiguration.Severity : rule.DefaultEffectiveSeverity;
			var severity = rule.DefaultEffectiveSeverity;

			// sb.AppendLine($"# {rule.Id}: {rule.Title?.TrimEnd()}".TrimEnd());
			// if (!string.IsNullOrEmpty(rule.Url))
			// {
			// 	sb.AppendLine($"# Help link: {rule.Url?.TrimEnd()}");
			// }
			//
			// sb.AppendLine($"# Enabled: {rule.Enabled}, Severity: {GetSeverity(rule.DefaultSeverity)}");

			var prefix = $"dotnet_diagnostic.{rule.Id}.severity";
			sb.AppendLine(
				$"{prefix.PadRight(40 + maxIdLength, ' ')} = {GetSeverity(severity).PadRight(15, ' ')} # {rule.Id.PadRight(maxIdLength + 4, ' ')}: {rule.Title?.Trim()}"
			);
			// sb.AppendLine();
		}

		var text = sb.ToString().ReplaceLineEndings("\n");
		// if (File.Exists(configurationFilePath))
		// {
		// 	if ((await File.ReadAllTextAsync(configurationFilePath, cancellationToken)).ReplaceLineEndings("\n") == text)
		// 	{
		// 		return;
		// 	}
		// }

		// configurationFilePath.CreateParentDirectory();
		// await File.WriteAllTextAsync(configurationFilePath, text, cancellationToken);
		// _ = Interlocked.Increment(ref writtenFiles);

		static string GetSeverity(DiagnosticSeverity? severity)
		{
			return severity switch
			{
				null => "none",
				DiagnosticSeverity.Hidden => "silent",
				DiagnosticSeverity.Info => "suggestion",
				DiagnosticSeverity.Warning => "warning",
				DiagnosticSeverity.Error => "error",
				_ => throw new Exception($"Severity '{severity}' is not supported"),
			};
		}

		return sb.ToString();
	}

	private static (AnalyzerConfiguration[] Rules, string[] Unknowns) GetConfiguration(string editorconfig)
	{
		var rules = new List<AnalyzerConfiguration>();
		var unknowns = new List<string>();

		var currentComment = new List<string>();
		try
		{
			var lines = File.ReadAllLines(editorconfig);

			foreach (var line in lines)
			{
				try
				{
					if (line.StartsWith('#'))
					{
						if (line.StartsWith("# Enabled: ", StringComparison.Ordinal))
						{
							continue;
						}

						if (line.StartsWith("# Default severity: ", StringComparison.Ordinal))
						{
							continue;
						}

						if (line.StartsWith("# Help link: ", StringComparison.Ordinal))
						{
							continue;
						}

						currentComment.Add(line);
						continue;
					}

					if (line.StartsWith("is_global", StringComparison.Ordinal))
					{
						continue;
					}

					if (line.StartsWith("global_level", StringComparison.Ordinal))
					{
						continue;
					}

					var match = Regex.Match(line, @"^dotnet_diagnostic\.(?<RuleId>.+?).severity\s*=\s*(?<Severity>[a-z]+)");
					if (match.Success)
					{
						DiagnosticSeverity? diagnosticSeverity = null;
						var severityValue = match.Groups["Severity"].Value;
						if (severityValue == "silent")
						{
							diagnosticSeverity = DiagnosticSeverity.Hidden;
						}
						else if (severityValue == "suggestion")
						{
							diagnosticSeverity = DiagnosticSeverity.Info;
						}
						else if (Enum.TryParse<DiagnosticSeverity>(severityValue, ignoreCase: true, out var severity))
						{
							diagnosticSeverity = severity;
						}

						rules.Add(
							new AnalyzerConfiguration(match.Groups["RuleId"].Value, currentComment.Skip(1).ToArray(), diagnosticSeverity)
						);
					}
					else
					{
						foreach (var comment in currentComment)
						{
							unknowns.Add(comment);
						}

						if (rules.Count == 0 || !string.IsNullOrEmpty(line))
						{
							unknowns.Add(line);
						}
					}
				}
				finally
				{
					if (!line.StartsWith('#'))
					{
						currentComment.Clear();
					}
				}
			}
		}
		catch { }

		return (rules.ToArray(), unknowns.ToArray());
	}
}

internal sealed record AnalyzerConfiguration(string Id, string[] Comments, DiagnosticSeverity? Severity);

internal sealed record AnalyzerRule(
	string Id,
	string Title,
	string? Url,
	bool Enabled,
	DiagnosticSeverity DefaultSeverity,
	DiagnosticSeverity? DefaultEffectiveSeverity
);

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
