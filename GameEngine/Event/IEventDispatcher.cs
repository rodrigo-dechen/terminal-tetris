using TerminalGameEngine.Input;

namespace TerminalGameEngine.Event;

public interface IEventDispatcher
{
	
	// Associação de eventos com teclas
	void Bind(KeyEvent keyEvent, string eventName);

	// Agendadores de manipuladores
	IScheduleEvent Schedule(string eventName, double delay);
	IRepeatingEvent Repeat(string eventName, double interval);
	
	
}