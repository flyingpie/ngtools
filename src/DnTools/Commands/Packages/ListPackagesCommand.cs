using ConsoleTables;
using DnTools.NuGet;
using DnTools.Utils;
using NuGet.Configuration;
using NuGet.Versioning;
using Spectre.Console;

namespace DnTools.Commands.Packages;

[Command(Parent = typeof(PackagesCommand))]
public class ListPackagesCommand : IAsyncCommand
{
	[Option(Aliases = ["-p"], DefaultValue = ".", Description = "Where to look for .csproj files.")]
	public string PathToProjects { get; set; } = null!;

	[Option(Description = "Filter packages to update.")]
	public string? PackageId { get; set; }

	[Option(Aliases = ["-o"], Description = "Write list to a CSV file.")]
	public string? OutputCsv { get; set; }

	[Option(Description = "Show only packages that cannot be found in a source.")]
	public bool MissingOnly { get; set; }

	[Option(Description = "Show only packages that can be updated.")]
	public bool WithUpdatesOnly { get; set; }

	public async Task ExecuteAsync(CancellationToken ct = default)
	{
		Console.WriteLine("Stuff");

		await AnsiConsole.Status().StartAsync("Working on it...", c => DoStuffAsync());
	}

	private async Task DoStuffAsync()
	{
		PathToProjects = Path.GetFullPath(this.PathToProjects);

		var packageIdFilter = new Filter(this.PackageId);
		var packagesFromDirectory = CsProj.GetCSProjPackagesFromDirectory(this.PathToProjects);
		var rows = new List<Row>();

		foreach (var packageRef in packagesFromDirectory)
		{
			var package = packageRef;
			if (packageIdFilter.IsMatch(package.PackageId))
			{
				if (!NuGetVersion.TryParse(package.Version, out var version))
				{
					Console.WriteLine($"Nooo");
					// Log.Warning<string, string>(
					// 	"Could not parse NuGet package '{package}' version '{version}'",
					// 	package.PackageId,
					// 	package.Version
					// );
					continue;
				}

				var nugetClient = NuGetClient.UsingSettingsFromDir(Path.GetDirectoryName(package.PathToCsProj));

				try
				{
					NuGetPackageUpdate getPackageUpdate = await nugetClient.CheckForPackageUpdateAsync(package.PackageId, version);

					if (this.MissingOnly)
					{
						if ((SemanticVersion)getPackageUpdate.LatestVersion != (SemanticVersion)null)
							continue;
					}

					if (this.WithUpdatesOnly && !getPackageUpdate.HasUpdate)
					{
						if (!getPackageUpdate.HasUpdateSameMajor)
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
					row1.CurrentVersion = ((object)getPackageUpdate.CurrentVersion).ToString();
					row1.LatestVersion = ((object)getPackageUpdate.LatestVersion)?.ToString() ?? "! (not found)";
					row1.LatestVersionSameMajor = ((object)getPackageUpdate.LatestVersionSameMajor)?.ToString() ?? "! (not found)";
					row1.Sources = string.Join(
						", ",
						nugetClient.PackageSources.Select<PackageSource, string>((Func<PackageSource, string>)(src => src.Name))
					);
					ListPackagesCommand.Row row2 = row1;
					rows.Add(row2);
					if ((SemanticVersion)getPackageUpdate.LatestVersion != (SemanticVersion)null)
						row2.LatestVersion = $"{(getPackageUpdate.HasUpdate ? "^ " : "  ")}{getPackageUpdate.LatestVersion}";
					if ((SemanticVersion)getPackageUpdate.LatestVersionSameMajor != (SemanticVersion)null)
						row2.LatestVersionSameMajor =
							$"{(getPackageUpdate.HasUpdateSameMajor ? "^ " : "  ")}{getPackageUpdate.LatestVersionSameMajor}";
					if (
						(SemanticVersion)getPackageUpdate.LatestVersion == (SemanticVersion)null
						|| (SemanticVersion)getPackageUpdate.LatestVersionSameMajor == (SemanticVersion)null
					)
					{
						row2.Upd = "!";
					}
					else
					{
						if (!getPackageUpdate.HasUpdate)
						{
							if (!getPackageUpdate.HasUpdateSameMajor)
								goto label_24;
						}
						row2.Upd = "^";
					}
				}
				finally
				{
					nugetClient?.Dispose();
				}
				label_24:
				nugetClient = (NuGetClient)null;
				package = (PackageRef)null;
			}
		}
		ConsoleTable consoleTable = rows.ToConsoleTable<ListPackagesCommand.Row>();
		consoleTable.Print();
		if (string.IsNullOrWhiteSpace(this.OutputCsv))
		{
			packageIdFilter = (Filter)null;
			rows = (List<ListPackagesCommand.Row>)null;
		}
		else
		{
			consoleTable.ToCsvFile(this.OutputCsv);
			packageIdFilter = (Filter)null;
			rows = (List<ListPackagesCommand.Row>)null;
		}
	}

	public class Row
	{
		public string Upd { get; set; }

		public string PathToCsProj { get; set; }

		public string PackageId { get; set; }

		public string CurrentVersion { get; set; }

		public string? LatestVersionSameMajor { get; set; }

		public string? LatestVersion { get; set; }

		public string Sources { get; set; }
	}
}
