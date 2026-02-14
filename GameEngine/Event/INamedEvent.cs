namespace TerminalGameEngine.Event;

public interface INamedEvent
{
	public string EventName { get; protected set; }
}