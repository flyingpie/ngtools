namespace DnTools.Commands.Packages;

[Command(Parent = typeof(AppRootCommand), Aliases = ["p"])]
public class PackagesCommand : IAsyncCommand
{
	public async Task ExecuteAsync(CancellationToken ct = default)
	{
		Console.WriteLine("Sup!");
	}
}
