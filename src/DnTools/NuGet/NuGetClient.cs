using DnTools.Utils;
using Newtonsoft.Json;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;

namespace DnTools.NuGet;

public class NuGetClient //: IDisposable
{
	// private readonly string _pathToCacheFile = Path.Combine(
	// 	Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
	// 	"ngtoolscache.json"
	// );
	// private readonly NuGetCache _cache = new NuGetCache();
	// private bool _isDisposed;

	public ISettings Settings { get; private set; }

	public List<PackageSource> PackageSources { get; private set; }

	public NuGetClient(ISettings settings, List<PackageSource> packageSources)
	{
		// string environmentVariable1 = Environment.GetEnvironmentVariable("NGTOOLS_USERNAME");
		// string environmentVariable2 = Environment.GetEnvironmentVariable("NGTOOLS_PASSWORD");
		// if (!string.IsNullOrWhiteSpace(environmentVariable1) && !string.IsNullOrWhiteSpace(environmentVariable2))
		// {
		// 	foreach (PackageSource packageSource in packageSources)
		// 		packageSource.Credentials = new PackageSourceCredential(
		// 			packageSource.Source,
		// 			environmentVariable1,
		// 			environmentVariable2,
		// 			true,
		// 			(string)null
		// 		);
		// }
		Settings = settings ?? throw new ArgumentNullException(nameof(settings));
		PackageSources = packageSources ?? throw new ArgumentNullException(nameof(packageSources));
		// if (!File.Exists(this._pathToCacheFile))
		// 	return;
		// Log.Verbose<string>("Loading NuGet cache file from '{path}'...", this._pathToCacheFile);
		// this._cache = JsonConvert.DeserializeObject<NuGetCache>(File.ReadAllText(this._pathToCacheFile));
	}

	public static NuGetClient UsingSettingsFromDir(string directory)
	{
		var settings = global::NuGet.Configuration.Settings.LoadDefaultSettings(directory);

		return new NuGetClient(settings, PackageSourceProvider.LoadPackageSources(settings).ToList<PackageSource>());
	}

	public async Task<NuGetPackageUpdate> CheckForPackageUpdateAsync(string packageId, NuGetVersion currentVersion)
	{
		// List<NuGetPackageVersion> packageVersionsAsync = await this.GetPackageVersionsAsync(packageId);
		//
		// NuGetPackageVersion getPackageVersion1 = packageVersionsAsync
		// 	.Where<NuGetPackageVersion>((Func<NuGetPackageVersion, bool>)(v => !v.NuGetVersion.IsPrerelease))
		// 	.OrderByDescending<NuGetPackageVersion, NuGetVersion>((Func<NuGetPackageVersion, NuGetVersion>)(v => v.NuGetVersion))
		// 	.FirstOrDefault<NuGetPackageVersion>();
		//
		// NuGetPackageVersion getPackageVersion2 = packageVersionsAsync
		// 	.Where<NuGetPackageVersion>((Func<NuGetPackageVersion, bool>)(v => !v.NuGetVersion.IsPrerelease))
		// 	.Where<NuGetPackageVersion>((Func<NuGetPackageVersion, bool>)(v => v.NuGetVersion.Major == currentVersion.Major))
		// 	.OrderByDescending<NuGetPackageVersion, NuGetVersion>((Func<NuGetPackageVersion, NuGetVersion>)(v => v.NuGetVersion))
		// 	.FirstOrDefault<NuGetPackageVersion>();

		return new NuGetPackageUpdate()
		{
			PackageId = packageId,
			CurrentVersion = currentVersion,
			// LatestVersion = getPackageVersion1?.NuGetVersion,
			// LatestVersionSameMajor = getPackageVersion2?.NuGetVersion,
		};
	}

	// public void ClearCache() => this._cache.PackageVersions.Clear();

	public async Task<List<NuGetPackageVersion>> GetPackageVersionsAsync(string packageId)
	{
		packageId = !string.IsNullOrWhiteSpace(packageId)
			? packageId.ToLowerInvariant()
			: throw new ArgumentNullException(nameof(packageId));

		List<NuGetPackageVersion> packageVersionsAsync;

		// if (this._cache.PackageVersions.TryGetValue(packageId, out packageVersionsAsync) && packageVersionsAsync.Count > 0)
		// {
		// 	// Log.Verbose<string>("Got versions for package '{package}' from cache", packageId);
		// 	return packageVersionsAsync;
		// }
		var versions = new List<NuGetPackageVersion>();

		foreach (PackageSource source in this.PackageSources)
		{
			// Log.Verbose<string, Uri>("Fetching package versions from source '{name}' ('{src}')...", source.Name, source.SourceUri);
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
			// Log.Verbose<string, int>("Source '{name}' returned {count} package(s)", source.Name, list.Count);
			versions.AddRange(
				list.Select<NuGetVersion, NuGetPackageVersion>(
					(Func<NuGetVersion, NuGetPackageVersion>)(ng => new NuGetPackageVersion() { SemVerVersion = ng.ToFullString() })
				)
			);
		}

		// this._cache.PackageVersions[packageId] = versions;

		return versions;
	}

	// public async Task<List<NuGetPackageVersion>> GetPackageVersionsAsync(string packageId)
	// {
	// 	packageId = !string.IsNullOrWhiteSpace(packageId)
	// 		? packageId.ToLowerInvariant()
	// 		: throw new ArgumentNullException(nameof(packageId));
	// 	List<NuGetPackageVersion> packageVersionsAsync;
	// 	if (this._cache.PackageVersions.TryGetValue(packageId, out packageVersionsAsync) && packageVersionsAsync.Count > 0)
	// 	{
	// 		// Log.Verbose<string>("Got versions for package '{package}' from cache", packageId);
	// 		return packageVersionsAsync;
	// 	}
	// 	List<NuGetPackageVersion> versions = new List<NuGetPackageVersion>();
	// 	foreach (PackageSource source in this.PackageSources)
	// 	{
	// 		// Log.Verbose<string, Uri>("Fetching package versions from source '{name}' ('{src}')...", source.Name, source.SourceUri);
	// 		List<NuGetVersion> list = (
	// 			await Repository
	// 				.Factory.GetCoreV3(source)
	// 				.GetResource<FindPackageByIdResource>()
	// 				.GetAllVersionsAsync(
	// 					packageId,
	// 					new SourceCacheContext(),
	// 					(global::NuGet.Common.ILogger)new NuGetLogger(),
	// 					new CancellationToken()
	// 				)
	// 		).ToList<NuGetVersion>();
	// 		// Log.Verbose<string, int>("Source '{name}' returned {count} package(s)", source.Name, list.Count);
	// 		versions.AddRange(
	// 			list.Select<NuGetVersion, NuGetPackageVersion>(
	// 				(Func<NuGetVersion, NuGetPackageVersion>)(ng => new NuGetPackageVersion() { SemVerVersion = ng.ToFullString() })
	// 			)
	// 		);
	// 	}
	// 	this._cache.PackageVersions[packageId] = versions;
	// 	return versions;
	// }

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

	// public void Dispose()
	// {
	// 	if (this._isDisposed)
	// 		return;
	// 	// Log.Verbose<string>("Saving NuGet cache file to '{path}'...", this._pathToCacheFile);
	// 	File.WriteAllText(this._pathToCacheFile, JsonConvert.SerializeObject((object)this._cache));
	// 	this._isDisposed = true;
	// }
}
