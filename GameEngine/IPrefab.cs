namespace TerminalGameEngine;

public interface IPrefab
{
	/// <summary>
	/// Nome único do prefab (útil para debug e registro).
	/// </summary>
	public string Name { get; }
	
	/// <summary>
	/// Cria uma instância da entidade configurada pelo prefab.
	/// </summary>
	public Entity Entity();
}