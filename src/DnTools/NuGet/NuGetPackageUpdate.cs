using NuGet.Versioning;

namespace DnTools.NuGet;

public class NuGetPackageUpdate
{
	public string PackageId { get; set; }

	public NuGetVersion CurrentVersion { get; set; }

	public NuGetVersion? LatestVersionSameMajor { get; set; }

	public bool HasUpdateSameMajor
	{
		get
		{
			return (SemanticVersion)this.LatestVersionSameMajor != (SemanticVersion)null
				&& (SemanticVersion)this.LatestVersionSameMajor > (SemanticVersion)this.CurrentVersion;
		}
	}

	public NuGetVersion? LatestVersion { get; set; }

	public bool HasUpdate
	{
		get
		{
			return (SemanticVersion)this.LatestVersion != (SemanticVersion)null
				&& (SemanticVersion)this.LatestVersion > (SemanticVersion)this.CurrentVersion;
		}
	}
}
