using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using BindingFlags = global::System.Reflection.BindingFlags;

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
    /// </summary>
    private static Scene CreateScene(YamlScene yamlScene, string sourcePath)
    {
        var scene = new DynamicScene(yamlScene.Name ?? "UnnamedScene");

        // Adiciona Systems
        if (yamlScene.Systems != null)
        {
            foreach (var systemName in yamlScene.Systems)
            {
                if (SystemFactories.TryGetValue(systemName, out var factory))
                {
                    scene.AddSystem(factory());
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
                ApplyProperties(component, propsDict);
            }

            return component;
        }

        return null;
    }

    /// <summary>
    /// Aplica propriedades via reflection.
    /// </summary>
    private static void ApplyProperties(object target, Dictionary<object, object> props)
    {
        var type = target.GetType();

        foreach (var (key, value) in props)
        {
            var propName = key.ToString();
            if (propName == null) continue;

            var prop = type.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop != null && prop.CanWrite)
            {
                var convertedValue = ConvertValue(value, prop.PropertyType);
                prop.SetValue(target, convertedValue);
                continue;
            }

            var field = type.GetField(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (field != null)
            {
                var convertedValue = ConvertValue(value, field.FieldType);
                field.SetValue(target, convertedValue);
            }
        }
    }

    /// <summary>
    /// Converte valor YAML para tipo C#.
    /// </summary>
    private static object? ConvertValue(object value, Type targetType)
    {
        if (value == null) return null;

        if (targetType == typeof(RgbColor) && value is Dictionary<object, object> colorDict)
        {
            return new RgbColor(
                (byte)Convert.ToInt32(colorDict["r"]),
                (byte)Convert.ToInt32(colorDict["g"]),
                (byte)Convert.ToInt32(colorDict["b"])
            );
        }

        if (targetType.IsEnum && value is string enumStr)
        {
            return Enum.Parse(targetType, enumStr, ignoreCase: true);
        }

        if (targetType == typeof(int)) return Convert.ToInt32(value);
        if (targetType == typeof(float)) return Convert.ToSingle(value);
        if (targetType == typeof(double)) return Convert.ToDouble(value);
        if (targetType == typeof(bool)) return Convert.ToBoolean(value);
        if (targetType == typeof(string)) return value.ToString();
        if (targetType == typeof(byte)) return (byte)Convert.ToInt32(value);

        return Convert.ChangeType(value, targetType);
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
