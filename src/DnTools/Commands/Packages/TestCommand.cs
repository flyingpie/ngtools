// using Microsoft.Build.Evaluation;
// using Microsoft.Build.Locator;
//
// namespace DnTools.Commands.Packages;
//
// public class TestCommand : IAsyncCommand
// {
// 	public async Task ExecuteAsync(CancellationToken ct = default)
// 	{
// 		// var csproj = args.Length > 0 ? args[0] : throw new ArgumentException("Pass path to a .csproj");
// 		var csproj = "/home/marco/workspace/flyingpie/piper_1/src/10-App/Piper.UI";
// 		csproj = Path.GetFullPath(csproj);
//
// 		RegisterMsbuild();
//
// 		// Global properties matter. They can change what gets imported/evaluated.
// 		// Start minimal; add Configuration/TargetFramework if you need to pin results.
// 		var globalProps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
// 		{
// 			// These are common defaults; tweak as needed.
// 			["Configuration"] = "Debug",
// 			["Platform"] = "AnyCPU",
//
// 			// Optional: makes evaluation closer to VS design-time behavior sometimes.
// 			// ["DesignTimeBuild"] = "true",
// 			// ["BuildProjectReferences"] = "false",
// 		};
//
// 		using var projectCollection = new ProjectCollection(globalProps);
//
// 		var project = projectCollection.LoadProject(csproj);
//
// 		// PackageReference items are the declared deps.
// 		var packageRefs = project
// 			.GetItems("PackageReference")
// 			.Select(i => new
// 			{
// 				Id = i.EvaluatedInclude,
// 				Version = i.GetMetadataValue("Version"), // may be empty if not resolved at eval-time
// 				PrivateAssets = i.GetMetadataValue("PrivateAssets"),
// 				IncludeAssets = i.GetMetadataValue("IncludeAssets"),
// 				ExcludeAssets = i.GetMetadataValue("ExcludeAssets"),
// 				Condition = i.Xml?.Condition ?? "",
// 			})
// 			.OrderBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
// 			.ToList();
//
// 		Console.WriteLine($"Project: {csproj}");
// 		foreach (var p in packageRefs)
// 		{
// 			var v = string.IsNullOrWhiteSpace(p.Version) ? "(version not evaluated)" : p.Version;
// 			Console.WriteLine($"- {p.Id} {v}");
// 		}
//
// 		// If CPM is used, PackageVersion items come from Directory.Packages.props
// 		// (useful when PackageReference.Version is empty).
// 		var packageVersions = project
// 			.GetItems("PackageVersion")
// 			.Select(i => new { Id = i.EvaluatedInclude, Version = i.GetMetadataValue("Version") })
// 			.OrderBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
// 			.ToList();
//
// 		if (packageVersions.Count > 0)
// 		{
// 			Console.WriteLine();
// 			Console.WriteLine("Central Package Versions (PackageVersion items):");
// 			foreach (var pv in packageVersions)
// 				Console.WriteLine($"- {pv.Id} {pv.Version}");
// 		}
// 	}
//
// 	private static void RegisterMsbuild()
// 	{
// 		if (MSBuildLocator.IsRegistered)
// 			return;
//
// 		// This picks an installed VS/MSBuild instance. In CI you might prefer dotnet SDK instance.
// 		var instances = MSBuildLocator.QueryVisualStudioInstances().ToArray();
// 		var best = instances.OrderByDescending(i => i.Version).FirstOrDefault();
//
// 		if (best is null)
// 			throw new InvalidOperationException("No MSBuild instances found. Install VS Build Tools or use dotnet SDK MSBuild.");
//
// 		MSBuildLocator.RegisterInstance(best);
// 	}
// }
