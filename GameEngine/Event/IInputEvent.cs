using TerminalGameEngine.Input;

namespace TerminalGameEngine.Event;

public interface IInputEvent: IManagedEvent
{
	KeyEvent KeyEvent { get; protected set; }
}