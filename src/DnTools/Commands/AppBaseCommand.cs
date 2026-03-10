namespace DnTools.Commands;

public abstract class AppBaseCommand
{
	[Option]
	public bool Csv { get; set; }
}
