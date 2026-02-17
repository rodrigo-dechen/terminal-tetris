namespace TerminalGameEngine.Scenes;

/// <summary>
/// Template de cena para jogos 2D em C#.
/// Systems sao injetados automaticamente pelo pipeline global da engine.
/// Use para cenas criadas em codigo (sem YAML).
/// </summary>
public abstract class Scene2D: Scene
{
	public override void CreateComponents()
	{
		// Systems vem do pipeline global (Game.SystemPipeline)
		foreach (var (_, factory) in Game.SystemPipeline)
			systems.Add(factory());
	}
}