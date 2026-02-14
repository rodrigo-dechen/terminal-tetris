namespace TerminalGameEngine.Event;

public interface ITimedEvent
{
	public double Interval { get; protected set; }
	public void   Reset(double? newInterval = null);
}