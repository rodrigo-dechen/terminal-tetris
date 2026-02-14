using TerminalGameEngine.Input;

namespace TerminalGameEngine.Event;

public interface ITriggers
{
	IInputEvent Bind(KeyEvent keyEvent, string eventName);
	IScheduleEvent  Schedule(string eventName, double interval);
	IRepeatingEvent Repeat(string   eventName, double interval);
}