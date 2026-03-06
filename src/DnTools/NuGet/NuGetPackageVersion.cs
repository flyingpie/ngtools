using System.Text.Json.Serialization;
using NuGet.Versioning;

namespace DnTools.NuGet;

public class NuGetPackageVersion
{
	private NuGetVersion? _ver;

	public string SemVerVersion { get; set; }

	[JsonIgnore]
	public NuGetVersion NuGetVersion => this._ver ?? NuGetVersion.Parse(this.SemVerVersion);
}
