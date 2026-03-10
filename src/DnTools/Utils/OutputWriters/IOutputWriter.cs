namespace DnTools.Utils.OutputWriters;

public interface IOutputWriter
{
	void Print<T>(ICollection<T> items);

	string Write<T>(ICollection<T> items);
}