using System.Collections.Generic;
using System.Text.Json;
using DnTools.Utils;
using NuGet.Common;

namespace DnTools.NuGet;

public class NuGetCache
{
	private readonly string _pathToCacheFile = Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"dnt-nuget-cache.json"
	);

	private readonly Microsoft.Extensions.Logging.ILogger _log = Log.For<NuGetCache>();

	public static NuGetCache Instance { get; } = new();

	private Dictionary<string, NuGetCacheEntry>? _packageVersions;

	public void Store(string packageId, ICollection<NuGetPackageVersion> versions)
	{
		Guard.Against.NullOrWhiteSpace(packageId);
		Guard.Against.Null(versions);

		_packageVersions[packageId] = new()
		{
			//
			CheckedUtc = DateTimeOffset.UtcNow,
			Versions = versions.ToList(),
		};

		Save();
	}

	public bool TryGetVersions(string packageId, out IReadOnlyCollection<NuGetPackageVersion>? entry)
	{
		Guard.Against.NullOrWhiteSpace(packageId);

		if (_packageVersions == null)
		{
			_packageVersions = Load();
		}

		entry = null;

		if (!_packageVersions.TryGetValue(packageId, out var res))
		{
			return false;
		}

		if (res.CheckedUtc < DateTimeOffset.UtcNow.Subtract(TimeSpan.FromHours(4)))
		{
			return false;
		}

		Console.WriteLine($"PATH:{_pathToCacheFile}");

		entry = res.Versions;
		return true;
	}

	private Dictionary<string, NuGetCacheEntry> Load()
	{
		if (!File.Exists(_pathToCacheFile))
		{
			return [];
		}

		_log.LogDebug("Loading NuGet cache file from '{Path}'", _pathToCacheFile);

		return JsonSerializer
			.Deserialize<Dictionary<string, NuGetCacheEntry>>(File.ReadAllText(_pathToCacheFile))
			.ToDictionary(e => e.Key, e => e.Value, StringComparer.OrdinalIgnoreCase);
	}

	private void Save()
	{
		_log.LogDebug("Saving NuGet cache file to '{Path}'", _pathToCacheFile);

		File.WriteAllText(_pathToCacheFile, JsonSerializer.Serialize(_packageVersions));
	}
}

public class NuGetCacheEntry
{
	// public string PackageId { get; set; }

	public List<NuGetPackageVersion> Versions { get; set; } = [];

	public DateTimeOffset CheckedUtc { get; set; } = DateTimeOffset.UtcNow;
}
