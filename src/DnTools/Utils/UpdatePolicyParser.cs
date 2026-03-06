namespace DnTools.Utils;

public static class UpdatePolicyParser
{
	public static UpdatePolicy Parse(string policy)
	{
		switch (policy.ToLowerInvariant())
		{
			case "latest-stable":
				return UpdatePolicy.LatestStable;
			case "same-major":
				return UpdatePolicy.SameMajor;
			default:
				throw new InvalidOperationException($"Unknown policy '{policy}'.");
		}
	}
}
