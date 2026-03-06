using System.Text.RegularExpressions;

namespace DnTools.Utils;

public class Filter
{
	private string? _expression;

	public Filter(string? expression) => this._expression = expression;

	public bool IsMatch(string source)
	{
		if (string.IsNullOrWhiteSpace(this._expression))
			return true;
		if (string.IsNullOrWhiteSpace(source))
			return false;
		string expression = this._expression;
		string[] separator = new string[1] { "," };
		foreach (string str in expression.Split(separator, StringSplitOptions.RemoveEmptyEntries))
		{
			string pattern = $"^{Regex.Escape(str).Replace("\\*", ".*").Replace("\\?", ".")}$";
			if (Regex.Match(source, pattern, RegexOptions.IgnoreCase).Success)
				return true;
		}
		return false;
	}
}
