using ConsoleTables;
using DnTools.NuGet;
using DnTools.Utils;
using DnTools.Utils.OutputWriters;
using NuGet.Configuration;
using NuGet.Versioning;
using Spectre.Console;

namespace DnTools.Commands.Packages;

[Command("list", Parent = typeof(PackagesCommand))]
public class ListPackagesCommand(IOutputWriter outp) : AppBaseCommand, IAsyncCommand
{
	private readonly ILogger _log = Log.For<ListPackagesCommand>();

	[Option(Aliases = ["-p"], DefaultValue = ".", Description = "Where to look for .csproj files.")]
	public string PathToProjects { get; set; } = null!;

	[Option(Description = "Filter packages to update.")]
	public string? PackageId { get; set; }

	// [Option(Aliases = ["-o"], Description = "Write list to a CSV file.")]
	// public string? OutputCsv { get; set; }

	[Option(Description = "Show only packages that cannot be found in a source.")]
	public bool MissingOnly { get; set; }

	[Option(Description = "Show only packages that can be updated.")]
	public bool WithUpdatesOnly { get; set; }

	public async Task ExecuteAsync(CancellationToken ct = default)
	{
		PathToProjects = Path.GetFullPath(this.PathToProjects);

		var packageIdFilter = new Filter(this.PackageId);
		var packagesFromDirectory = CsProj
			.GetCSProjPackagesFromDirectory(this.PathToProjects)
			.Where(pkg => pkg.VersionParsed != null)
			.GroupBy(pkg => pkg.PackageId).Select(grp => grp.First())
			.OrderBy(pkg => pkg.PackageId)
		;
		var rows = new List<Row>();

		foreach (var packageRef in packagesFromDirectory.Where(p => p.VersionParsed != null))
		{
			_log.LogInformation("Pkg: {Package} {Version}", packageRef.PackageId, packageRef.VersionParsed?.Version);

			var package = packageRef;
			if (packageIdFilter.IsMatch(package.PackageId))
			{
				var nugetClient = NuGetClient.UsingSettingsFromDir(Path.GetDirectoryName(package.PathToCsProj));

				var getPackageUpdate = await nugetClient.CheckForPackageUpdateAsync(package.PackageId, package.VersionParsed);

				if (MissingOnly && (SemanticVersion)getPackageUpdate.LatestVersion != (SemanticVersion)null)
				{
					continue;
				}

				if (WithUpdatesOnly && !getPackageUpdate.HasUpdate && !getPackageUpdate.HasUpdateSameMajor)
				{
					continue;
				}

				ListPackagesCommand.Row row1 = new ListPackagesCommand.Row();
				row1.PackageId = getPackageUpdate.PackageId;
				string pathToCsProj = package.PathToCsProj;
				int length1 = pathToCsProj.Length;
				int length2 = this.PathToProjects.Length;
				int num = length2;
				int length3 = length1 - num;
				row1.PathToCsProj = pathToCsProj.Substring(length2, length3);
				row1.CurrentVersion = getPackageUpdate.CurrentVersion;
				row1.LatestVersion = ((object)getPackageUpdate.LatestVersion)?.ToString() ?? "! (not found)";
				row1.LatestVersionSameMajor = ((object)getPackageUpdate.LatestVersionSameMajor)?.ToString() ?? "! (not found)";
				row1.Sources = string.Join(
					", ",
					nugetClient.PackageSources.Select<PackageSource, string>((Func<PackageSource, string>)(src => src.Name))
				);
				rows.Add(row1);
				if ((SemanticVersion)getPackageUpdate.LatestVersion != (SemanticVersion)null)
					row1.LatestVersion = $"{(getPackageUpdate.HasUpdate ? "^ " : "  ")}{getPackageUpdate.LatestVersion}";
				if ((SemanticVersion)getPackageUpdate.LatestVersionSameMajor != (SemanticVersion)null)
					row1.LatestVersionSameMajor =
						$"{(getPackageUpdate.HasUpdateSameMajor ? "^ " : "  ")}{getPackageUpdate.LatestVersionSameMajor}";
				if (
					(SemanticVersion)getPackageUpdate.LatestVersion == (SemanticVersion)null
					|| (SemanticVersion)getPackageUpdate.LatestVersionSameMajor == (SemanticVersion)null
				)
				{
					row1.Upd = "!";
				}
			}
		}

		outp.Print(rows);
	}

	public class Row
	{
		public string Upd { get; set; }

		public string PathToCsProj { get; set; }

		public string PackageId { get; set; }

		public NuGetVersion? CurrentVersion { get; set; }

		public string? LatestVersionSameMajor { get; set; }

		public string? LatestVersion { get; set; }

		public string Sources { get; set; }
	}
}
