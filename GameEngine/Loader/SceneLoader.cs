using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace TerminalGameEngine.Loader;

/// <summary>
/// Carrega arquivos .scene.yaml e instancia Scenes.
/// </summary>
public static class SceneLoader
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    // Registry de Systems disponiveis
    private static readonly Dictionary<string, Func<ISystem>> SystemFactories = new();

    /// <summary>
    /// Registra um System para uso em cenas YAML.
    /// </summary>
    public static void RegisterSystem<T>(string name) where T : ISystem, new()
    {
        SystemFactories[name] = () => new T();
    }

    /// <summary>
    /// Registra um System com factory customizada.
    /// </summary>
    public static void RegisterSystem(string name, Func<ISystem> factory)
    {
        SystemFactories[name] = factory;
    }

    /// <summary>
    /// Carrega e instancia uma cena.
    /// </summary>
    public static Scene Load(string path)
    {
        var yaml = File.ReadAllText(path);
        var yamlScene = Deserializer.Deserialize<YamlScene>(yaml);

        return CreateScene(yamlScene, path);
    }

    /// <summary>
    /// Cria uma Scene a partir dos dados YAML.
    /// Injeta automaticamente os systems do pipeline global (Game.SystemPipeline).
    /// </summary>
    private static Scene CreateScene(YamlScene yamlScene, string sourcePath)
    {
        var scene = new DynamicScene(yamlScene.Name ?? "UnnamedScene");

        // Injeta systems do pipeline global da engine
        foreach (var (systemName, factory) in Game.SystemPipeline)
        {
            scene.AddSystem(factory());
        }

        // Systems extras da cena (opcional, aditivo — sem duplicar os do pipeline)
        if (yamlScene.Systems != null)
        {
            var pipelineNames = new HashSet<string>(Game.SystemPipeline.Select(s => s.Name));

            foreach (var systemName in yamlScene.Systems)
            {
                // Pula se ja foi injetado pelo pipeline
                if (pipelineNames.Contains(systemName)) continue;

                // Tenta pelo registry legado
                if (SystemFactories.TryGetValue(systemName, out var factory))
                {
                    scene.AddSystem(factory());
                    continue;
                }

                // Tenta resolver por nome de tipo via TypeRegistry
                var type = TypeRegistry.ResolveType(systemName, yamlScene.Namespace, yamlScene.Using);
                if (type != null && typeof(ISystem).IsAssignableFrom(type))
                {
                    scene.AddSystem((ISystem)Activator.CreateInstance(type)!);
                }
            }
        }

        // Adiciona Entities
        if (yamlScene.Entities != null)
        {
            foreach (var entityData in yamlScene.Entities)
            {
                var entity = CreateEntity(entityData, yamlScene.Namespace, yamlScene.Using);
                scene.AddEntity(entity);
            }
        }

        return scene;
    }

    /// <summary>
    /// Cria uma Entity a partir de YamlEntity.
    /// </summary>
    private static Entity CreateEntity(YamlEntity data, string? fileNamespace, List<string>? usings)
    {
        Entity entity;

        // Se referencia um prefab, carrega ele
        if (!string.IsNullOrEmpty(data.Prefab))
        {
            entity = PrefabLoader.Instantiate(data.Prefab, data.Overrides);
        }
        else
        {
            entity = new Entity();

            // Cria components inline
            if (data.Components != null)
            {
                foreach (var compData in data.Components)
                {
                    var component = CreateComponent(compData, fileNamespace, usings);
                    if (component != null)
                    {
                        entity.AddComponent(component);
                    }
                }
            }
        }

        // Aplica nome
        if (data.Name != null)
            entity.Name = data.Name;

        // Aplica posicao
        if (data.Position != null)
        {
            entity.Position.X = data.Position.X;
            entity.Position.Y = data.Position.Y;
        }

        // Cria filhos recursivamente
        if (data.Children != null)
        {
            foreach (var childData in data.Children)
            {
                var child = CreateEntity(childData, fileNamespace, usings);
                entity.AddEntity(child);
            }
        }

        return entity;
    }

    /// <summary>
    /// Cria um Component a partir dos dados YAML.
    /// </summary>
    private static Component? CreateComponent(Dictionary<string, object> compData, string? fileNamespace, List<string>? usings)
    {
        // Formato 1: referencia a arquivo .comp.yaml
        if (compData.TryGetValue("component", out var compPath) && compPath is string path)
        {
            return ComponentLoader.Instantiate(path);
        }

        // Formato 2: component inline
        foreach (var (typeName, props) in compData)
        {
            var type = TypeRegistry.ResolveType(typeName, fileNamespace, usings);
            if (type == null)
            {
                Console.WriteLine($"[SceneLoader] Tipo nao encontrado: {typeName}");
                continue;
            }

            if (!typeof(Component).IsAssignableFrom(type))
            {
                Console.WriteLine($"[SceneLoader] Tipo nao e Component: {typeName}");
                continue;
            }

            var component = (Component?)Activator.CreateInstance(type);
            if (component == null) continue;

            // Aplica propriedades
            if (props is Dictionary<object, object> propsDict)
            {
                SmartFactory.ApplyProperties(component, propsDict);
            }
            else if (props is string stringValue)
            {
                // Formato shorthand: - Sprite: assets/sprites/tetromino-t.sprite.yaml
                SmartFactory.ApplyStringShorthand(component, stringValue);
            }

            return component;
        }

        return null;
    }
}

/// <summary>
/// Scene dinamica criada pelo loader (nao tem sistemas hardcoded).
/// </summary>
public class DynamicScene : Scene
{
    public DynamicScene(string sceneName)
    {
        name = sceneName;
    }

    public void AddSystem(ISystem system)
    {
        systems.Add(system);
    }

    // Implementacoes vazias - entities e systems sao adicionados pelo loader
    public override void CreateComponents() { }
    public override void CreateEntities() { }
}
