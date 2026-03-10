using ConsoleTables;

namespace DnTools.Utils.OutputWriters;

/// <summary>
/// Writes tabular output as console tables.
/// </summary>
public class ConsoleTableOutputWriter : IOutputWriter
{
	public void Print<T>(ICollection<T> items)
	{
		Guard.Against.Null(items);

		Console.WriteLine(Write(items));
	}

	public string Write<T>(ICollection<T> items)
	{
		Guard.Against.Null(items);

		var table = new ConsoleTable() { MaxWidth = 999 };
		table.AddColumn(typeof(T).GetProperties().Select(p => p.Name));

		foreach (var item in items)
		{
			table.AddRow(typeof(T).GetProperties().Select(p => p.GetValue(item)).ToArray());
		}

		return table.ToMarkDownString();
	}
}