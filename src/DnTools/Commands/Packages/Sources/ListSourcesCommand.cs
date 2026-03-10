using DnTools.NuGet;
using DnTools.Utils;

namespace DnTools.Commands.Packages.Sources;

[Command("list", Parent = typeof(SourcesCommand))]
public class ListSourcesCommand : IAsyncCommand
{
	public Task ExecuteAsync(CancellationToken ct = default)
	{
		return Task.CompletedTask;
	}

	[Option("-p", "path-to-directory", DefaultValue = ".", Description = "Path to directory to check sources for.")]
	public string? PathToDirectory { [return: NotNull] get; set; }

	public async Task ExecuteAsync()
	{
		this.PathToDirectory = Path.GetFullPath(this.PathToDirectory);
		List<ListSourcesCommand.Row> res;
		var nugetClient = NuGetClient.UsingSettingsFromDir(this.PathToDirectory);

		res = new List<ListSourcesCommand.Row>();
		foreach (var source in nugetClient.PackageSources)
		{
			bool flag = await nugetClient.IsPackageSourceQueryableAsync(source);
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

		res.ToConsoleTable<ListSourcesCommand.Row>().Print();

		res = (List<ListSourcesCommand.Row>)null;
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
