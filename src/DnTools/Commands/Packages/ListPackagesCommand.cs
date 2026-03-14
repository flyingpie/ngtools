using ConsoleTables;
using DnTools.NuGet;
using DnTools.Utils;
using DnTools.Utils.OutputWriters;
using NuGet.Configuration;
using NuGet.Versioning;
using Spectre.Console;

namespace DnTools.Commands.Packages;

[Command("list", Parent = typeof(PackagesCommand), Description = "List packages referenced by projects in the specified directory.")]
public class ListPackagesCommand : AppBaseCommand, IAsyncCommand
{
	private readonly ILogger _log = Log.For<ListPackagesCommand>();

	[Option(Aliases = ["-p"], DefaultValue = ".", Description = "Where to look for .csproj files.")]
	public string PathToProjects { get; set; } = null!;

	[Option(Description = "Filter packages to update.")]
	public string? PackageId { get; set; }

	[Option(Description = "Show only packages that cannot be found in a source.")]
	public bool MissingOnly { get; set; }

	[Option(Description = "Show only packages that can be updated.")]
	public bool WithUpdatesOnly { get; set; }

	public async Task ExecuteAsync(CancellationToken ct = default)
	{
		// Resolve path.
		PathToProjects = Path.GetFullPath(PathToProjects);

		// Setup package filter.
		var packageIdFilter = new Filter(PackageId);

		// Find packages in project files.
		var packagesFromDirectory = CsProj
			.GetCSProjPackagesFromDirectory(PathToProjects)
			.Where(pkg => pkg.VersionParsed != null)
			.OrderBy(pkg => pkg.PackageId);

		var rows = new List<Row>();

		foreach (var packageRef in packagesFromDirectory.Where(p => p.VersionParsed != null))
		{
			// See if the package matches the filter.
			if (!packageIdFilter.IsMatch(packageRef.PackageId))
			{
				continue;
			}

			// Create NuGet client for the directory that contains the package reference.
			// This makes sure we get the same repository configuration (e.g. from nuget.config files).
			var nugetClient = NuGetClient.UsingSettingsFromDir(Path.GetDirectoryName(packageRef.PathToCsProj));

			var pkgUpd = await nugetClient.CheckForPackageUpdateAsync(packageRef.PackageId, packageRef.VersionParsed);

			// The "missing from repositories" filter
			if (MissingOnly && pkgUpd.LatestVersion != null)
			{
				continue;
			}

			// The "package with updates" filter.
			if (WithUpdatesOnly && !pkgUpd.HasUpdate && !pkgUpd.HasUpdateSameMajor)
			{
				continue;
			}

			var row1 = new Row()
			{
				PackageId = pkgUpd.PackageId,
				PathToCsProj = packageRef.PathToCsProj[(PathToProjects.Length + 1)..],
				CurrentVersion = pkgUpd.CurrentVersion,
				LatestVersion = pkgUpd.LatestVersion?.ToString() ?? "! (not found)",
				LatestVersionSameMajor = pkgUpd.LatestVersionSameMajor?.ToString() ?? "! (not found)",
			};

			row1.Sources = string.Join(", ", nugetClient.PackageSources.Select(src => src.Name));

			rows.Add(row1);

			if (pkgUpd.LatestVersion != null)
			{
				row1.LatestVersion = $"{(pkgUpd.HasUpdate ? "^ " : "  ")}{pkgUpd.LatestVersion}";
			}

			if (pkgUpd.LatestVersionSameMajor != null)
			{
				row1.LatestVersionSameMajor = $"{(pkgUpd.HasUpdateSameMajor ? "^ " : "  ")}{pkgUpd.LatestVersionSameMajor}";
			}

			if (pkgUpd.LatestVersion == null || pkgUpd.LatestVersionSameMajor == null)
			{
				row1.Upd = "!";
			}
		}

		Output.Print(rows);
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
