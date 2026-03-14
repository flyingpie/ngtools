using DnTools.Utils.OutputWriters;

namespace DnTools.Commands;

public abstract class AppBaseCommand
{
	private IOutputWriter? _outpWr;

	[Option]
	public bool Csv { get; set; }

	[Option]
	public bool Json { get; set; }

	public IOutputWriter Output
	{
		get
		{
			if (_outpWr != null)
			{
				return _outpWr;
			}

			if (Csv)
			{
				return _outpWr = new CsvOutputWriter();
			}

			if (Json)
			{
				return _outpWr = new JsonOutputWriter();
			}

			return _outpWr = new ConsoleTableOutputWriter();
		}
	}
}
