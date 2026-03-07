using NuGet.Versioning;

namespace DnTools.Utils;

public class PackageRef
{
	public PackageRefType PackageRefType { get; set; }

	public string PathToCsProj { get; set; }

	public string PackageId { get; set; }

	public string Version
	{
		get;
		set
		{
			field = value;

			if (NuGetVersion.TryParse(value, out var version))
			{
				VersionParsed = version;
			}
		}
	}

	public NuGetVersion? VersionParsed { get; set; }
}

public enum PackageRefType
{
	None = 0,

	PackageReference,
	PackageVersion,
}
