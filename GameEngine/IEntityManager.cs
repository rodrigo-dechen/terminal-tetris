namespace TerminalGameEngine;

public interface IEntityManager
{
	public Scene?  Scene  { get; set; }
	public Entity? Parent { get; }

	public IReadOnlyList<Entity> Entities { get; }

	public Entity AddEntity(Entity entity);
	
	public Entity AddPrefab<T>() where T: IPrefab, new();

	public void AddEntities(params Entity[] entities);

	public void RemoveEntity(Entity entity);

	public IEnumerable<T> GetEntities<T>() where T: Entity;

	public T? GetEntity<T>() where T: Entity;

	public IEnumerable<Entity> GetAllEntities();
}