using DnTools.NuGet;
using DnTools.Utils;
using NuGet.Versioning;

namespace DnTools.Commands.Packages;

[Command("update", Parent = typeof(PackagesCommand))]
public class UpdatePackagesCommand : AppBaseCommand, IAsyncCommand
{
	private readonly ILogger _log = Log.For<UpdatePackagesCommand>();

	[Option(Aliases = ["-p"], DefaultValue = ".", Description = "Where to look for .csproj files.")]
	public string PathToProjects { [return: NotNull] get; set; } = null!;

	[Option("package-id", Description = "Filter packages to update.")]
	public string? PackageIdFilter { get; set; }

	[Option(
		"update-policy",
		DefaultValue = "same-major",
		Description = "How to choose a new package version. Can be 'latest-stable' or 'same-major'."
	)]
	public string? UpdatePolicy { [return: NotNull] get; set; }

	[Option(Aliases = ["-y"], Description = "Confirm applying any changes to csproj files. Does a dry run when not specified.")]
	public bool Yes { get; set; }

	public async Task ExecuteAsync(CancellationToken ct = default)
	{
		if (!this.Yes)
		{
			_log.LogWarning("-y or --yes was not specified, running without actually changing anything.");
		}

		var updatePolicy = UpdatePolicyParser.Parse(this.UpdatePolicy);
		var packageIdFilter = new Filter(this.PackageIdFilter);

		_log.LogInformation("Using update policy '{policy}'", updatePolicy);

		this.PathToProjects = Path.GetFullPath(this.PathToProjects);
		IEnumerable<PackageRef> packagesFromDirectory = CsProj.GetCSProjPackagesFromDirectory(this.PathToProjects);
		List<UpdatePackagesCommand.Row> result = new List<UpdatePackagesCommand.Row>();
		foreach (var packageRef in packagesFromDirectory.Where(p => p.VersionParsed != null && packageIdFilter.IsMatch(p.PackageId)))
		{
			PackageRef package = packageRef;
			if (packageIdFilter.IsMatch(package.PackageId))
			{
				var nugetClient = NuGetClient.UsingSettingsFromDir(Path.GetDirectoryName(package.PathToCsProj));

				NuGetPackageUpdate package1 = await nugetClient.CheckForPackageUpdateAsync(package.PackageId, packageRef.VersionParsed);
				NuGetVersion newVersion = UpdatePackagesCommand.GetNewVersion(package1, updatePolicy);
				if ((SemanticVersion)newVersion != (SemanticVersion)package1.CurrentVersion)
				{
					if (this.Yes)
						CsProj.UpdatePackage(package.PathToCsProj, package.PackageId, newVersion.ToFullString());
					List<UpdatePackagesCommand.Row> rowList = result;
					UpdatePackagesCommand.Row row = new UpdatePackagesCommand.Row();
					string pathToCsProj = package.PathToCsProj;
					int length1 = pathToCsProj.Length;
					int length2 = this.PathToProjects.Length;
					int num = length2;
					int length3 = length1 - num;
					row.PathToCsProj = pathToCsProj.Substring(length2, length3);
					row.PackageId = package.PackageId;
					row.OldVersion = ((object)package1.CurrentVersion).ToString();
					row.NewVersion = ((object)newVersion).ToString();
					rowList.Add(row);
				}

				package = (PackageRef)null;
			}
		}
		Output.Print(result);
		// result.ToConsoleTable<UpdatePackagesCommand.Row>().Print();
		packageIdFilter = (Filter)null;
		result = (List<UpdatePackagesCommand.Row>)null;
	}

	private static NuGetVersion GetNewVersion(NuGetPackageUpdate package, UpdatePolicy policy)
	{
		NuGetVersion currentVersion = package.CurrentVersion;
		NuGetVersion latestVersion = package.LatestVersion;
		NuGetVersion versionSameMajor = package.LatestVersionSameMajor;
		switch (policy)
		{
			case Utils.UpdatePolicy.LatestStable:
				if (
					(SemanticVersion)latestVersion != (SemanticVersion)null
					&& (SemanticVersion)latestVersion > (SemanticVersion)currentVersion
				)
					return latestVersion;
				return
					(SemanticVersion)versionSameMajor != (SemanticVersion)null
					&& (SemanticVersion)versionSameMajor > (SemanticVersion)currentVersion
					? versionSameMajor
					: currentVersion;
			case Utils.UpdatePolicy.SameMajor:
				return
					(SemanticVersion)versionSameMajor != (SemanticVersion)null
					&& (SemanticVersion)versionSameMajor > (SemanticVersion)currentVersion
					? versionSameMajor
					: currentVersion;
			default:
				return currentVersion;
		}
	}

	public class Row
	{
		public string PathToCsProj { get; set; }

		public string PackageId { get; set; }

		public string OldVersion { get; set; }

		public string NewVersion { get; set; }
	}
}
