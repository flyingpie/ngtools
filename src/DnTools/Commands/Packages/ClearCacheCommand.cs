// using DnTools.NuGet;
//
// namespace DnTools.Commands.Packages;
//
// [Command(Parent = typeof(PackagesCommand))]
// public class ClearCacheCommand : ICommand
// {
// 	public void Execute()
// 	{
// 		using var client = NuGetClient.UsingSettingsFromDir(".");
// 		client.ClearCache();
// 	}
// }
