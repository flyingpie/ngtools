using System.Threading;
using System.Threading.Tasks;
using Dnt.NuGet;

namespace Dnt.Commands.Packages;

[Command(Parent = typeof(PackagesCommand))]
public class ClearCacheCommand : ICommand
{
	public void Execute()
	{
		using var client = NuGetClient.UsingSettingsFromDir(".");
		client.ClearCache();
	}
}
