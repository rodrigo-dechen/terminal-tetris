namespace TerminalGameEngine.Event;

public interface IEventHandler : IControllable, IRemovable
{
	string      EventName  { get; }
	int         EventLayer { get; }
	public void Execute();
}