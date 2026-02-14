using TerminalGameEngine.Event;

namespace TerminalGameEngine.Components;

public class Events(): Component
{
	public Actions  actions  { get; } = new();
	public Triggers triggers { get; } = new();
}