namespace TerminalGameEngine;

public interface IComponentQuery
{
	public IEnumerable<T> QueryComponents<T>(bool all = false)
		where T: Component;

	public IEnumerable<(T1, T2)> QueryComponents<T1, T2>(bool all = false)
		where T1: Component
		where T2: Component;

	public IEnumerable<(T1, T2, T3)> QueryComponents<T1, T2, T3>(bool all = false)
		where T1: Component
		where T2: Component
		where T3: Component;
}