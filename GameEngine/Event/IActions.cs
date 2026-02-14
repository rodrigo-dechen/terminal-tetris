namespace TerminalGameEngine.Event;

public interface IActions
{
	public IEventHandler On(string   eventName, Action handler);
	public IEventHandler Once(string eventName, Action handler);
	public void          Off(string  eventName, Action handler);
	public IEventHandler Layer(int   drawLayer, Action handler);
}