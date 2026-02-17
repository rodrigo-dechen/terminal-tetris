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

		// Carrega peça do schema YAML (1 entity com todas as rotações como frames)
		tetromino = SchemaRegistry.Instantiate("assets/tetrominoes/o.tetromino.yaml");
		Scene!.AddEntity(tetromino);

		// Com origin (1,2): Position é onde o pivot da peça fica
		// Board começa em (16,2), área jogável colunas 17-26
		// Coluna 5 do campo = 16 + 5 = 21
		tetromino.Position.X = 21;
		tetromino.Position.Y = 0;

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

		// Board: Y=2 (topo) até Y=21 (fundo = 2 + 20 - 1)
		if (tetromino.Position.Y > 20){
			tetromino.Position.Y = 0;
		}
	}
}
