namespace TerminalGameEngine;

public class ManagerBase<T>
{
	private readonly List<T> _items = new();

	public IReadOnlyList<T> Items => _items;

	public T Add(T item)
	{
		_items.Add(item);
		return item;
	}

	public void AddRange(params T[] items)
	{
		_items.AddRange(items);
	}

	public bool Remove(T item)
	{
		return _items.Remove(item);
	}

	public T1? Get<T1>() where T1: T => _items.OfType<T1>().FirstOrDefault();

	public (T1, T2)? Get<T1, T2>()
		where T1: T
		where T2: T
	{
		if(Get<T1>() is not T1 c1) return null;
		if(Get<T2>() is not T2 c2) return null;
		return (c1, c2);
	}

	public (T1, T2, T3)? Get<T1, T2, T3>()
		where T1: T
		where T2: T
		where T3: T
	{
		if(Get<T1>() is not T1 c1) return null;
		if(Get<T2>() is not T2 c2) return null;
		if(Get<T3>() is not T3 c3) return null;
		return (c1, c2, c3);
	}

	public IEnumerable<T1> GetAll<T1>() where T1: T => _items.OfType<T1>();
}