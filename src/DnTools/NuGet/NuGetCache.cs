using System.Collections.Generic;

namespace DnTools.NuGet;

public class NuGetCache
{
	public Dictionary<string, List<NuGetPackageVersion>> PackageVersions { get; set; } =
		new Dictionary<string, List<NuGetPackageVersion>>();
}
