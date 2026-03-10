using DnTools.Utils;
using Newtonsoft.Json;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;

namespace DnTools.NuGet;

public class NuGetClient(ISettings settings, List<PackageSource> packageSources)
{
	private readonly Microsoft.Extensions.Logging.ILogger _log = Log.For<NuGetClient>();

	public IReadOnlyCollection<PackageSource> PackageSources { get; } = Guard.Against.Null(packageSources);

	public ISettings Settings { get; } = Guard.Against.Null(settings);

	public static NuGetClient UsingSettingsFromDir(string directory)
	{
		var settings = global::NuGet.Configuration.Settings.LoadDefaultSettings(directory);

		return new NuGetClient(settings, PackageSourceProvider.LoadPackageSources(settings).ToList<PackageSource>());
	}

	public async Task<NuGetPackageUpdate> CheckForPackageUpdateAsync(string packageId, NuGetVersion currentVersion)
	{
		Guard.Against.NullOrWhiteSpace(packageId);
		Guard.Against.Null(currentVersion);

		var packageVersionsAsync = await this.GetPackageVersionsAsync(packageId);

		var pkgsAll = packageVersionsAsync.Where(v => !v.NuGetVersion.IsPrerelease).OrderByDescending(v => v.NuGetVersion).FirstOrDefault();

		var pkgsSameMajor = packageVersionsAsync
			.Where(v => !v.NuGetVersion.IsPrerelease && v.NuGetVersion.Major == currentVersion.Major)
			.OrderByDescending(v => v.NuGetVersion)
			.FirstOrDefault();

		return new NuGetPackageUpdate()
		{
			PackageId = packageId,
			CurrentVersion = currentVersion,
			LatestVersion = pkgsAll?.NuGetVersion,
			LatestVersionSameMajor = pkgsSameMajor?.NuGetVersion,
		};
	}

	public async Task<List<NuGetPackageVersion>> GetPackageVersionAsync(string packageId)
	{
		packageId = !string.IsNullOrWhiteSpace(packageId)
			? packageId.ToLowerInvariant()
			: throw new ArgumentNullException(nameof(packageId));

		List<NuGetPackageVersion> packageVersionsAsync;

		var versions = new List<NuGetPackageVersion>();

		foreach (PackageSource source in this.PackageSources)
		{
			_log.LogDebug("Fetching package versions from source '{name}' ('{src}')...", source.Name, source.SourceUri);

			var list = (
				await Repository
					.Factory.GetCoreV3(source)
					.GetResource<FindPackageByIdResource>()
					.GetAllVersionsAsync(
						packageId,
						new SourceCacheContext() { MaxAge = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromHours(1)) },
						(global::NuGet.Common.ILogger)new NuGetLogger(),
						new CancellationToken()
					)
			).ToList<NuGetVersion>();
			// Log.Verbose<string, int>("Source '{name}' returned {count} package(s)", source.Name, list.Count);
			versions.AddRange(
				list.Select<NuGetVersion, NuGetPackageVersion>(
					(Func<NuGetVersion, NuGetPackageVersion>)(ng => new NuGetPackageVersion() { SemVerVersion = ng.ToFullString() })
				)
			);
		}

		return versions;
	}

	public async Task<List<NuGetPackageVersion>> GetPackageVersionsAsync(string packageId)
	{
		packageId = !string.IsNullOrWhiteSpace(packageId)
			? packageId.ToLowerInvariant()
			: throw new ArgumentNullException(nameof(packageId));

		List<NuGetPackageVersion> packageVersionsAsync;

		var versions = new List<NuGetPackageVersion>();

		foreach (PackageSource source in this.PackageSources)
		{
			_log.LogDebug("Fetching package versions from source '{name}' ('{src}')...", source.Name, source.SourceUri);

			var list = (
				await Repository
					.Factory.GetCoreV3(source)
					.GetResource<FindPackageByIdResource>()
					.GetAllVersionsAsync(
						packageId,
						new SourceCacheContext(),
						(global::NuGet.Common.ILogger)new NuGetLogger(),
						new CancellationToken()
					)
			).ToList<NuGetVersion>();

			_log.LogDebug("Source '{name}' returned {count} package(s)", source.Name, list.Count);

			versions.AddRange(
				list.Select<NuGetVersion, NuGetPackageVersion>(
					(Func<NuGetVersion, NuGetPackageVersion>)(ng => new NuGetPackageVersion() { SemVerVersion = ng.ToFullString() })
				)
			);
		}

		return versions;
	}

	public async Task<bool> IsPackageSourceQueryableAsync(PackageSource source)
	{
		try
		{
			IEnumerable<NuGetVersion> allVersionsAsync = await Repository
				.Factory.GetCoreV3(source)
				.GetResource<FindPackageByIdResource>()
				.GetAllVersionsAsync(
					"NonExistentPackageOrOneWithAnIncrediblyWeirdName",
					new SourceCacheContext(),
					(global::NuGet.Common.ILogger)new NullLogger(),
					new CancellationToken()
				);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
