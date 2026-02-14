namespace TerminalGameEngine;

public abstract class Scene(): IEntityManager, IComponentQuery
{
	public string name { get; set; } = "Scene";

	public static readonly SceneManager Manager  = new();
	private                bool         _running = false;
	public                 bool         Running => _running;

	protected List<ISystem> systems = new();

	public abstract void CreateComponents();
	
	public abstract void CreateEntities();

	public void Run()
	{
		_running = true;
	}

	public void Pause()
	{
		_running = false;
	}

	public void Update()
	{
		foreach (var system in systems) system.Update(this);
	}

	public void Draw()
	{
		//Terminal.Log("Scene: " + name + " | Draw " + systems.Count + " systems");
		
		foreach (var system in systems) system.Draw(this);
	}


	Scene? IEntityManager.Scene
	{
		get => this;
		set
		{
			/* Ignora o set */
		}
	}

	private readonly ManagerBase<Entity>   entities = new();
	public           Entity?               Parent   => null;
	public           IReadOnlyList<Entity> Entities => entities.Items;


	public Entity NewEntity()
	{
		return AddEntity(new Entity());
	}
	
	public Entity AddEntity(Entity entity)
	{
		// Remove de outro pai, se houver
		entity.Parent?.RemoveEntity(entity);

		entity.Scene = this;

		entities.Add(entity);

		// Inicializa components pendentes (entity + descendentes)
		Entity.InitializeEntity(entity, this);

		return entity;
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
			Entity.DestroyEntity(entity);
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

	public IEnumerable<T> QueryComponents<T>(bool all = false)
		where T: Component
	{
		foreach (var entity in GetAllEntities()){
			foreach (var comp in entity.GetComponents<T>()){
				if (!all && !comp.Active) continue;
				yield return comp;
			}
		}
	}

	public IEnumerable<(T1, T2)> QueryComponents<T1, T2>(bool all = false)
		where T1: Component
		where T2: Component
	{
		foreach (var entity in GetAllEntities()){
			if (entity.GetComponent<T1>() is not{} c1 || (!all && !c1.Active)) continue;
			if (entity.GetComponent<T2>() is not{} c2 || (!all && !c2.Active)) continue;
			yield return (c1, c2);
		}
	}


	public IEnumerable<(T1, T2, T3)> QueryComponents<T1, T2, T3>(bool all = false)
		where T1: Component
		where T2: Component
		where T3: Component
	{
		foreach (var entity in GetAllEntities()){
			if (entity.GetComponent<T1>() is not{} c1 || (!all && !c1.Active)) continue;
			if (entity.GetComponent<T2>() is not{} c2 || (!all && !c2.Active)) continue;
			if (entity.GetComponent<T3>() is not{} c3 || (!all && !c3.Active)) continue;
			yield return (c1, c2, c3);
		}
	}
}