using TerminalGameEngine.Interfaces;

namespace TerminalGameEngine;

public abstract class Component: IGameLoop, IGameDraw
{
	/// <summary>
	/// Nome opcional do component. Usado pelo [Auto] para resolver dependencias
	/// quando existem multiplos components do mesmo tipo na mesma Entity.
	/// Pode ser setado via YAML ou codigo.
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// Scene derivada do Entity — escala pela hierarquia automaticamente.
	/// </summary>
	public Scene?  Scene => Entity?.Scene;
	public Entity? Entity { get; internal set; }

	/// <summary>
	/// Indica se o component já foi inicializado (OnCreate chamado com sucesso).
	/// Gerenciado automaticamente pela engine — não setar manualmente.
	/// </summary>
	public bool Initialized { get; internal set; } = false;

	/// <summary>
	/// Components inativos são ignorados pelos Systems via QueryComponents.
	/// Default: true (ativo). Setar false para desabilitar sem remover.
	/// </summary>
	public bool Active { get; set; } = true;

	public virtual void OnCreate()   {}
	public virtual void OnGameLoop() {}
	public virtual void OnGameDraw() {}
	public virtual void OnDestroy()  {}
}