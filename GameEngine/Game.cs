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

	// ==========================================
	// Pipeline de Sistemas (global)
	// ==========================================

	/// <summary>
	/// Pipeline de systems default da engine. Ordem importa:
	/// EventSystem (input) → CollisionSystem (fisica) → RenderSystem (visual).
	/// Configuravel via game.yaml (systems: campo para override/adicionar).
	/// </summary>
	private static readonly List<(string Name, Func<ISystem> Factory)> DefaultSystems = new()
	{
		("EventSystem",    () => new System.EventSystem()),
		("CollisionSystem",() => new System.CollisionSystem()),
		("RenderSystem",   () => new System.RenderSystem()),
	};

	/// <summary>
	/// Pipeline exposto para o SceneLoader injetar nas cenas.
	/// </summary>
	internal static IReadOnlyList<(string Name, Func<ISystem> Factory)> SystemPipeline => DefaultSystems;

	// ==========================================
	// Construtores e Factory
	// ==========================================

	public Game() {}

	public Game(Scene scene)
	{
		initialScene = scene;
	}

	/// <summary>
	/// Cria Game a partir de um arquivo game.yaml.
	/// Processa: settings, namespaces, schemas, system overrides.
	/// </summary>
	public static Game FromConfig(string path)
	{
		var yaml = File.ReadAllText(path);
		var deserializer = new DeserializerBuilder()
			.WithNamingConvention(CamelCaseNamingConvention.Instance)
			.Build();

		var config = deserializer.Deserialize<YamlGameConfig>(yaml);

		// Registra namespaces do jogo (pra resolver tipos nos YAMLs)
		if (config.Namespaces != null)
		{
			foreach (var ns in config.Namespaces)
				TypeRegistry.AddDefaultNamespace(ns);
		}

		// Registra schemas customizados (por nome de tipo)
		if (config.Schemas != null)
		{
			foreach (var schemaName in config.Schemas)
				SchemaRegistry.RegisterByTypeName(schemaName);
		}

		// Processa systems: adicionar ou substituir
		if (config.Systems != null)
		{
			foreach (var entry in config.Systems)
			{
				if (entry is string systemName)
				{
					// String = adicionar system novo ao pipeline
					AddSystemToPipeline(systemName);
				}
				else if (entry is Dictionary<object, object> dict)
				{
					// Dict = substituir system da engine
					foreach (var (key, value) in dict)
					{
						OverrideSystemInPipeline(key.ToString()!, value.ToString()!);
					}
				}
			}
		}

		var game = new Game
		{
			config = config,
			initialScenePath = config.InitialScene
		};

		return game;
	}

	// ==========================================
	// System Pipeline Management
	// ==========================================

	/// <summary>
	/// Adiciona um system customizado ao pipeline.
	/// Inserido antes do RenderSystem (render deve ser sempre o ultimo).
	/// </summary>
	private static void AddSystemToPipeline(string typeName)
	{
		var type = TypeRegistry.ResolveType(typeName, null, null);
		if (type == null)
			throw new InvalidOperationException($"[Game] Tipo de system nao encontrado: {typeName}");
		if (!typeof(ISystem).IsAssignableFrom(type))
			throw new InvalidOperationException($"[Game] Tipo nao implementa ISystem: {typeName}");

		// Insere antes do RenderSystem (ultimo), ou no fim se nao tem RenderSystem
		var renderIdx = DefaultSystems.FindIndex(s => s.Name == "RenderSystem");
		var insertIdx = renderIdx >= 0 ? renderIdx : DefaultSystems.Count;

		DefaultSystems.Insert(insertIdx, (typeName, () => (ISystem)Activator.CreateInstance(type)!));
	}

	/// <summary>
	/// Substitui um system da engine por um customizado.
	/// Mantem a mesma posicao no pipeline (preserva a ordem).
	/// </summary>
	private static void OverrideSystemInPipeline(string originalName, string replacementTypeName)
	{
		var idx = DefaultSystems.FindIndex(s => s.Name == originalName);
		if (idx < 0)
			throw new InvalidOperationException(
				$"[Game] Nao e possivel substituir '{originalName}': nao encontrado no pipeline");

		var type = TypeRegistry.ResolveType(replacementTypeName, null, null);
		if (type == null)
			throw new InvalidOperationException(
				$"[Game] Tipo de substituicao nao encontrado: {replacementTypeName}");
		if (!typeof(ISystem).IsAssignableFrom(type))
			throw new InvalidOperationException(
				$"[Game] Tipo de substituicao nao implementa ISystem: {replacementTypeName}");

		DefaultSystems[idx] = (originalName, () => (ISystem)Activator.CreateInstance(type)!);
	}

	// ==========================================
	// Scene Management
	// ==========================================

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

	// ==========================================
	// Game Loop
	// ==========================================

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
