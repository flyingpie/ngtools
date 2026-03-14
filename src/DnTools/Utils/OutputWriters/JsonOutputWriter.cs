using System.Text.Json;

namespace DnTools.Utils.OutputWriters;

/// <summary>
/// Writes tabular output as JSON.
/// </summary>
public class JsonOutputWriter : IOutputWriter
{
	private readonly JsonSerializerOptions _options = new() { WriteIndented = false };

	public void Print<T>(ICollection<T> items)
	{
		Guard.Against.Null(items);

		Console.WriteLine(Write(items));
	}

	public string Write<T>(ICollection<T> items)
	{
		Guard.Against.Null(items);

		return JsonSerializer.Serialize(items, _options);
	}
}