// using DnTools.NuGet;
// using DnTools.Utils;
//
// namespace DnTools.Commands.Packages;
//
// [Command(Parent = typeof(PackagesCommand))]
// public class ReplacePackageCommand {
//
//
//   [Option("-p", "path-to-projects", DefaultValue = ".", Description = "Where to look for .csproj files.")]
//   public string? PathToProjects { [return: NotNull] get; set; }
//
//   [Option("old-package-id", Required = true, Description = "Package id to replace.")]
//   public string? OldPackageId { [return: NotNull] get; set; }
//
//   [Option("old-package-version", Description = "Only replace a specific version of a package. Leave empty to replace any version.")]
//   public string? OldPackageVersion { [return: NotNull] get; set; }
//
//   [Option("new-package-id", Required = true, Description = "Package to replace the original with.")]
//   public string? NewPackageId { [return: NotNull] get; set; }
//
//   [Option("new-package-version", Description = "Version of the new package to use. Leave empty to use the latest stable version.")]
//   public string? NewPackageVersion { get; set; }
//
//   [Option("-y", "yes", Description = "Confirm applying any changes to csproj files. Does a dry run when not specified.")]
//   public bool Confirm { get; set; }
//
//   public async Task ExecuteAsync()
//   {
//     ReplacePackageCommand replacePackageCommand = this;
//     if (!replacePackageCommand.Confirm)
// 	{
//       // Log.Warning("-y or --yes was not specified, running without actually changing anything.");
// 	}
//     replacePackageCommand.PathToProjects = Path.GetFullPath(replacePackageCommand.PathToProjects);
//     IEnumerable<PackageRef> packagesFromDirectory = CsProj.GetCSProjPackagesFromDirectory(replacePackageCommand.PathToProjects);
//     List<ReplacePackageCommand.Row> result = new List<ReplacePackageCommand.Row>();
//
//     foreach (var package in packagesFromDirectory.Where()
//     {
//       // Log.Verbose<string>("Found to-migrate package at '{path}'", package.PathToCsProj);
//       using (NuGetClient nugetClient = NuGetClient.UsingSettingsFromDir(Path.GetDirectoryName(package.PathToCsProj)))
//       {
//         string versionAsync = await ReplacePackageCommand.GetVersionAsync(nugetClient, replacePackageCommand.NewPackageId, replacePackageCommand.NewPackageVersion);
//         ReplacePackageCommand.Row row = new ReplacePackageCommand.Row()
//         {
//           PathToCsProj = package.PathToCsProj,
//           OldPackageId = package.PackageId,
//           OldVersion = package.Version.ToString(),
//           NewPackageId = replacePackageCommand.NewPackageId,
//           NewVersion = versionAsync
//         };
//         if (replacePackageCommand.Confirm)
//           CsProj.ReplacePackage(package.PathToCsProj, package.PackageId, replacePackageCommand.NewPackageId, versionAsync);
//         result.Add(row);
//       }
//     }
//     result.ToConsoleTable<ReplacePackageCommand.Row>().Print();
//     result = (List<ReplacePackageCommand.Row>) null;
//   }
//
//   private static async Task<string> GetVersionAsync(
//     NuGetClient nugetClient,
//     string packageId,
//     string? versionFromCli)
//   {
//     string versionAsync1 = versionFromCli;
//     if (!string.IsNullOrWhiteSpace(versionAsync1))
//       return versionAsync1;
//     // Log.Information($"Fetching latest stable version of package with id '{packageId}'...");
//     List<NuGetPackageVersion> packageVersionsAsync = await nugetClient.GetPackageVersionsAsync(packageId);
//     string versionAsync2 = ((object) packageVersionsAsync.Where<NuGetPackageVersion>((Func<NuGetPackageVersion, bool>) (p => !p.NuGetVersion.IsPrerelease)).OrderByDescending<NuGetPackageVersion, NuGetVersion>((Func<NuGetPackageVersion, NuGetVersion>) (p => p.NuGetVersion)).FirstOrDefault<NuGetPackageVersion>()?.NuGetVersion)?.ToString();
//     if (versionAsync2 == null)
//       throw new InvalidOperationException($"No (stable) versions found for package with id '{packageId}'.\n\nFound:\n{string.Join<NuGetVersion>(Environment.NewLine, packageVersionsAsync.Select<NuGetPackageVersion, NuGetVersion>((Func<NuGetPackageVersion, NuGetVersion>) (v => v.NuGetVersion)))}\n\nSources:\n{string.Join(Environment.NewLine, nugetClient.PackageSources.Select<PackageSource, string>((Func<PackageSource, string>) (src => src.Name)))}");
//     // Log.Information($"Found latest stable package version '{versionAsync2}'.");
//     return versionAsync2;
//   }
//
//   public class Row
//   {
//     public string PathToCsProj { get; set; }
//
//     public string OldPackageId { get; set; }
//
//     public string OldVersion { get; set; }
//
//     public string NewPackageId { get; set; }
//
//     public string NewVersion { get; set; }
//   }
//
// }
