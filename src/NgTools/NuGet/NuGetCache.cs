using System.Collections.Generic;

namespace Dnt.NuGet;

public class NuGetCache
{
	public Dictionary<string, List<NuGetPackageVersion>> PackageVersions { get; set; } =
		new Dictionary<string, List<NuGetPackageVersion>>();
}
