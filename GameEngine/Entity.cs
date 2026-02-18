using TerminalGameEngine.Components;

namespace TerminalGameEngine;

public class Entity: IEntityManager, IComponentManager
{
	private IEntityManager? parent;
	private Position        position;

	public Entity? Parent => (this.parent is Entity parent? parent: null);

	public string? Name { get; set; }

	public Scene? Scene
	{
		get => GetScene();
		set => parent = value;
	}

	public Position Position => position;

	// === Tags ===
	private readonly HashSet<string> tags = new();

	public Entity AddTag(string tag)    { tags.Add(tag); return this; }
	public Entity RemoveTag(string tag) { tags.Remove(tag); return this; }
	public bool   HasTag(string tag)    => tags.Contains(tag);

	public Entity AddTags(params string[] newTags)
	{
		foreach (var tag in newTags) tags.Add(tag);
		return this;
	}

	public void OnDestroy() {}

	/// <summary>
	/// Inicializa components pendentes de uma entity e seus descendentes.
	/// Chamado quando a entity entra numa Scene (diretamente ou via hierarquia).
	/// </summary>
	internal static void InitializeEntity(Entity entity, Scene scene)
	{
		// Snapshot: OnCreate() pode adicionar novos components à entity
		var pending = entity.Components.Where(c => !c.Initialized).ToList();
		foreach (var comp in pending)
		{
			AutoInjector.Inject(comp);
			comp.OnCreate();
			comp.Initialized = true;
		}

		// Snapshot: OnCreate() pode adicionar filhos à entity
		var children = entity.Entities.ToList();
		foreach (var child in children)
			InitializeEntity(child, scene);
	}

	/// <summary>
	/// Destrói components de uma entity e seus descendentes.
	/// Chamado quando a entity sai de uma Scene.
	/// </summary>
	internal static void DestroyEntity(Entity entity)
	{
		foreach (var comp in entity.Components)
		{
			if (!comp.Initialized) continue;
			comp.OnDestroy();
			comp.Initialized = false;
		}

		foreach (var child in entity.Entities)
			DestroyEntity(child);
	}


	public Entity()
	{
		AddComponent(position = new Position());
	}

	public Entity(float x, float y): this()
	{
		position.X = x;
		position.Y = y;
	}

	public Entity(int x, int y): this((float) x, (float) y) {}


	private Scene? GetScene()
	{
		return parent switch{
			Scene scene   => scene,
			Entity entity => entity.GetScene(),
			_             => null
		};
	}


	private readonly ManagerBase<Component>   components = new();
	public           IReadOnlyList<Component> Components => components.Items;

	public Component AddComponent(Component component)
	{
		component.Entity = this;
		components.Add(component);

		if (Scene == null)
			return component;

		AutoInjector.Inject(component);
		component.OnCreate();
		component.Initialized = true;

		return component;
	}

	public void AddComponents(params Component[] comps)
	{
		foreach (var component in comps)
			component.Entity = this;

		components.AddRange(comps);

		// somente se a entidade estiver atrelada a uma sena os componentes serão iniciados
		if (Scene != null){
			foreach (var component in comps){
				AutoInjector.Inject(component);
				component.OnCreate();
				component.Initialized = true;
			}
		}
	}

	public void RemoveComponent(Component component)
	{
		if (components.Remove(component))
		{
			component.OnDestroy();
			component.Initialized = false;
		}
	}

	public IEnumerable<T> GetComponents<T>()
		where T: Component
		=> components.GetAll<T>();

	public T? GetComponent<T>() where T: Component => components.Get<T>();

	public IEnumerable<T> GetAllComponents<T>() where T: Component
	{
		foreach (var component in GetComponents<T>())
			yield return component;

		foreach (var child in Entities){
			foreach (var comp in child.GetAllComponents<T>())
				yield return comp;
		}
	}


	private readonly ManagerBase<Entity>   entities = new();
	public           IReadOnlyList<Entity> Entities => entities.Items;

	/// <summary>
	/// Verifica se 'entity' é ancestral de 'this' (pai, avô, bisavô...).
	/// Se for, adicionar como filho criaria um ciclo na hierarquia.
	/// </summary>
	private bool IsAncestor(Entity entity)
	{
		var current = this as IEntityManager;
		while (current is Entity e)
		{
			if (e == entity) return true;
			current = e.parent;
		}
		return false;
	}

	public Entity AddEntity(Entity entity)
	{
		if (entity == this)
			throw new InvalidOperationException("Um Entity não pode ser filho de si mesmo.");

		if (IsAncestor(entity))
			throw new InvalidOperationException(
				$"Referência circular detectada: '{entity.Name ?? "Entity"}' já é ancestral de '{Name ?? "Entity"}'.");

		if (entity.parent == this) return this; // já é filho

		// Remove de outro pai, se houver
		entity.parent?.RemoveEntity(entity);

		entity.parent = this;
		entities.Add(entity);

		// Se esta entity está numa Scene, inicializa components pendentes da filha
		if (Scene != null)
			InitializeEntity(entity, Scene);

		return this;
	}

	public Entity AddPrefab<T>() where T: IPrefab, new()
	{
		var prefab = new T();
		return AddEntity(prefab.Entity());
	}

	public void AddEntities(params Entity[] entities)
	{
		foreach (var entity in entities) AddEntity(entity);
	}

	public void RemoveEntity(Entity entity)
	{
		if (entities.Remove(entity))
			DestroyEntity(entity);
	}

	public IEnumerable<T> GetEntities<T>() where T: Entity => entities.GetAll<T>();

	public T? GetEntity<T>() where T: Entity => entities.Get<T>();

	public IEnumerable<Entity> GetAllEntities()
	{
		foreach (var entity in Entities){
			yield return entity;
		}

		foreach (var entity in Entities){
			foreach (var descendant in entity.GetAllEntities())
				yield return descendant;
		}
	}
}