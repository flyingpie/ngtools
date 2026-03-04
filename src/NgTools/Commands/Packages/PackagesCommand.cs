using System;
using System.Threading;
using System.Threading.Tasks;
using DeclarativeCommandLine;

namespace Dnt.Commands.Packages;

[Command(Parent = typeof(AppRootCommand), Aliases = ["p"])]
public class PackagesCommand : IAsyncCommand
{
	public async Task ExecuteAsync(CancellationToken ct = default)
	{
		Console.WriteLine("Sup!");
	}
}
