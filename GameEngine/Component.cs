using TerminalGameEngine.Interfaces;

namespace TerminalGameEngine;

public abstract class Component: IGameLoop, IGameDraw
{
	public Scene?  Scene;
	public Entity? Entity;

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