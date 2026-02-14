namespace TerminalGameEngine;

public interface IComponentManager
{
	public IReadOnlyList<Component> Components { get; }

	public Component AddComponent(Component component);

	public void AddComponents(params Component[] comps);

	public void RemoveComponent(Component component);

	// trans um componente da entidade atual
	public T? GetComponent<T>() where T: Component;

	// trans varios componentes da entidade atual
	public IEnumerable<T> GetComponents<T>()
		where T: Component;
}