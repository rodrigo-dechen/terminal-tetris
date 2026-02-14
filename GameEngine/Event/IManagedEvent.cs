namespace TerminalGameEngine.Event;

public interface IManagedEvent: INamedEvent, IControllable, IRemovable
{
	bool   IsActive  { get; protected set; } // Indica se o evento ainda está ativo e sendo gerenciado
}