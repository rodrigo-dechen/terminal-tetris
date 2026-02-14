using TerminalTetris.Components;
using TerminalGameEngine.Components;
using TerminalGameEngine.Scenes;
using TerminalGameEngine.Renderer;

namespace TerminalTetris.Scenes;

public class Main: Scene2D
{
	public Main()
	{
		name = "Main";
	}

	public override void CreateEntities()
	{
		var entity = NewEntity();
		entity.AddComponent((new Camera()).SetConfigs(0, 0, 45, 26));
		
		//NewEntity().AddComponent(new GameBase());
		
		entity = NewEntity();
		entity.Position.X = 16;
		entity.Position.Y = 2;

		var dot = new Pixel(" .");
		
		entity.AddComponent(new GameBase());
		entity.AddComponent(new Sprite(
			(new Image(0, 0, 12, 22, [
				new Pixel("<!"),
				dot,
				dot,
				dot,
				dot,
				dot,
				dot,
				dot,
				dot,
				dot,
				dot,
				new Pixel("!>")
			]))
		));
	}
}