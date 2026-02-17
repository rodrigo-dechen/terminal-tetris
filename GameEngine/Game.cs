using System.Text;
using TerminalGameEngine.Input;
using TerminalGameEngine.Loader;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace TerminalGameEngine;

public class Game
{
	private InputListener inputListener = new();
	private Scene? initialScene;
	private string? initialScenePath;
	private YamlGameConfig? config;

	/// <summary>
	/// Largura default do pixel em caracteres do terminal.
	/// Configuravel via game.yaml (settings.pixelWidth). Default: 2.
	/// </summary>
	public static int DefaultPixelWidth { get; private set; } = 2;

	public Game() {}

	public Game(Scene scene)
	{
		initialScene = scene;
	}

	/// <summary>
	/// Cria Game a partir de um arquivo game.yaml
	/// </summary>
	public static Game FromConfig(string path)
	{
		var yaml = File.ReadAllText(path);
		var deserializer = new DeserializerBuilder()
			.WithNamingConvention(CamelCaseNamingConvention.Instance)
			.Build();

		var config = deserializer.Deserialize<YamlGameConfig>(yaml);

		var game = new Game
		{
			config = config,
			initialScenePath = config.InitialScene
		};

		return game;
	}

	/// <summary>
	/// Define a cena inicial do jogo (alternativa ao construtor)
	/// </summary>
	public Game SetScene(Scene scene)
	{
		initialScene = scene;
		initialScenePath = null; // cena em código tem prioridade
		return this;
	}

	/// <summary>
	/// Define a cena inicial por caminho YAML
	/// </summary>
	public Game SetScene(string scenePath)
	{
		initialScenePath = scenePath;
		initialScene = null;
		return this;
	}

	private void Setup()
	{
		Terminal.Setup();
		_ = inputListener.StartAsync();

		// Aplica configurações
		Loop.Fps = config?.Settings?.Fps ?? 60;
		DefaultPixelWidth = config?.Settings?.PixelWidth ?? 2;

		// Redireciona logs pra arquivo se configurado
		if (!string.IsNullOrEmpty(config?.Settings?.LogFile))
			Terminal.SetLogFile(config.Settings.LogFile);

		// Carrega cena inicial
		Scene? scene = null;

		if (initialScene != null)
		{
			scene = initialScene;
		}
		else if (!string.IsNullOrEmpty(initialScenePath))
		{
			scene = SceneLoader.Load(initialScenePath);
		}

		if (scene != null)
		{
			scene.Run();
			Scene.Manager.AddScene(scene);
		}
	}

	public void Run()
	{
		Setup();

		Loop.Init();
		while (true) // loop principal
		{
			Terminal.MoveToOrigin();

			try
			{
				Scene.Manager.Update();
				Scene.Manager.Draw();
			}
			catch (Exception e)
			{
				Terminal.Write("FATAL", e.Message, new(ConsoleColor.Red));
				Terminal.Flush();
				Terminal.DrawConsole();
				throw;
			}

			// Mostra FPS no canto
			Loop.DrawFps();

			Terminal.Flush();
			Terminal.DrawConsole();

			Loop.Update();
			Loop.SleepUntilNextFrame();
		}
	}
}
