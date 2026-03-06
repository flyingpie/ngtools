using System.Collections.Generic;
using System.Reflection;
using ConsoleTables;
using System;
using System.IO;
using System.Text;
using System.Linq;

namespace DnTools.Utils;

public static class CliExtensions
{
	public static ConsoleTable AddColumns<T>(this ConsoleTable table)
	{
		table.AddColumn(
			((IEnumerable<PropertyInfo>)typeof(T).GetProperties()).Select<PropertyInfo, string>((Func<PropertyInfo, string>)(p => p.Name))
		);
		return table;
	}

	public static ConsoleTable AddColumns<T>(this ConsoleTable table, IEnumerable<T> items)
	{
		table.AddColumn(
			((IEnumerable<PropertyInfo>)typeof(T).GetProperties()).Select<PropertyInfo, string>((Func<PropertyInfo, string>)(p => p.Name))
		);
		return table;
	}

	public static ConsoleTable AddRow<T>(this ConsoleTable table, T obj)
	{
		table.AddRow(
			((IEnumerable<PropertyInfo>)typeof(T).GetProperties())
				.Select<PropertyInfo, object>((Func<PropertyInfo, object>)(p => p.GetValue((object)(T)obj)))
				.ToArray<object>()
		);
		return table;
	}

	public static ConsoleTable AddRows<T>(this ConsoleTable table, IEnumerable<T> objs)
	{
		foreach (T obj in objs)
			table.AddRow<T>(obj);
		return table;
	}

	public static void Print(this ConsoleTable table)
	{
		Console.WriteLine();
		Console.WriteLine(table.ToMinimalString());
		Console.WriteLine();
	}

	public static ConsoleTable ToConsoleTable<T>(this IEnumerable<T> items)
	{
		return new ConsoleTable(Array.Empty<string>()).AddColumns<T>().AddRows<T>(items);
	}

	public static string[] IsVerboseSwitchEnabled(this string[] args, out bool isVerboseEnabled)
	{
		isVerboseEnabled = false;
		List<string> stringList = new List<string>();
		foreach (string str in args)
		{
			if (!string.IsNullOrWhiteSpace(str))
			{
				if (str.Trim().Equals("--verbose", StringComparison.OrdinalIgnoreCase))
					isVerboseEnabled = true;
				else
					stringList.Add(str);
			}
		}
		return stringList.ToArray();
	}

	public static void ToCsvFile(this ConsoleTable table, string path, string separator = ",")
	{
		File.WriteAllText(path, table.ToCsv(separator));
	}

	public static string ToCsv(this ConsoleTable table, string separator = ",")
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Join<object>(separator, (IEnumerable<object>)table.Columns));
		foreach (object[] row in (IEnumerable<object[]>)table.Rows)
			stringBuilder.AppendLine(string.Join(separator, row));
		return stringBuilder.ToString();
	}
}
