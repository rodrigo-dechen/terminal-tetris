using TerminalGameEngine;
using TerminalGameEngine.Components;
using TerminalGameEngine.Event;
using TerminalGameEngine.Input;
using TerminalGameEngine.Loader;

namespace TerminalTetris.Components;

public class GameBase: Component
{
	private readonly Events events    = new();
	private          Entity tetromino = new();

	private double          cicleTime     = 1.0; // 1 segundo por padrão
	private IScheduleEvent? scheduleFigureMove;

	public override void OnCreate()
	{
		Entity?.AddComponent(events);

		events.actions.On("DownMove", DownMove);
		events.actions.On("FigureMove", FigureMove);

		events.triggers.Bind(Key.A.Down(), "DownMove");

		// Carrega peça do prefab YAML
		tetromino = PrefabLoader.Instantiate("assets/prefabs/tetromino-o.prefab.yaml");
		Scene!.AddEntity(tetromino); // engine inicializa components automaticamente

		tetromino.Position.X = 22;
		tetromino.Position.Y = 10;

		scheduleFigureMove = events.triggers.Schedule("FigureMove", cicleTime);
	}

	private void FigureMove()
	{
		DownMove();
		scheduleFigureMove = events.triggers.Schedule("FigureMove", cicleTime);
	}

	private void DownMove()
	{
		tetromino.Position.Y += 1;

		if (tetromino.Position.Y > 24){
			tetromino.Position.Y = 2;
		}
	}
}
