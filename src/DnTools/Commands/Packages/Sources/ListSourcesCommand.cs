using DnTools.NuGet;
using DnTools.Utils;
using DnTools.Utils.OutputWriters;

namespace DnTools.Commands.Packages.Sources;

[Command("list", Parent = typeof(SourcesCommand), Description = "List NuGet sources that are active in the specified directory.")]
public class ListSourcesCommand(IOutputWriter outp) : IAsyncCommand
{
	[Option(Aliases = ["-p"], DefaultValue = ".", Description = "Path to directory to check sources for.")]
	public string PathToDirectory { get; set; } = null!;

	public async Task ExecuteAsync(CancellationToken ct = default)
	{
		PathToDirectory = Path.GetFullPath(PathToDirectory);

		var nugetClient = NuGetClient.UsingSettingsFromDir(PathToDirectory);

		var res = new List<Row>();

		foreach (var source in nugetClient.PackageSources)
		{
			var flag = await nugetClient.IsPackageSourceQueryableAsync(source);

			res.Add(
				new ListSourcesCommand.Row()
				{
					IsEnabled = source.IsEnabled,
					IsQueryable = flag,
					Name = source.Name,
					SourceUrl = source.SourceUri.ToString(),
					Username = source.Credentials?.Username,
					Password = source.Credentials?.Password,
				}
			);
		}

		outp.Print(res);
	}

	public class Row
	{
		public bool IsEnabled { get; set; }

		public bool IsQueryable { get; set; }

		public string Name { get; set; }

		public string SourceUrl { get; set; }

		public string Username { get; set; }

		public string Password { get; set; }
	}
}
