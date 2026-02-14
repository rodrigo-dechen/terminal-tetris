namespace TerminalGameEngine.Event;

public interface IEventLister
{
	public Dictionary<string, SortedDictionary<int, List<IEventHandler>>> EventList { get; }
}