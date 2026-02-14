using TerminalGameEngine.System;

namespace TerminalGameEngine.Scenes;

public abstract class Scene2D: Scene
{
	public override void CreateComponents()
	{
		systems.Add(new EventSystem());
		systems.Add(new RenderSystem());
	}
}