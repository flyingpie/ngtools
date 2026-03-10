// namespace DnTools.Utils.OutputWriters;
//
// /// <summary>
// /// Writes tabular output as CSV.
// /// </summary>
// public class CsvOutputWriter : IOutputWriter
// {
// 	public void Print<T>(ICollection<T> items)
// 	{
// 		Guard.Against.Null(items);
//
// 		Console.WriteLine(Write(items));
// 	}
//
// 	public string Write<T>(ICollection<T> items)
// 	{
// 		Guard.Against.Null(items);
//
// 		using var str = new StringWriter();
// 		using var wr = new CsvWriter(str, new CsvConfiguration(CultureInfo.InvariantCulture));
//
// 		wr.WriteRecords(items.ToList());
//
// 		wr.Flush();
// 		str.Flush();
//
// 		return str.ToString();
// 	}
// }