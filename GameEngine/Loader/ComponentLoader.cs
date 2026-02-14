using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using BindingFlags = global::System.Reflection.BindingFlags;

namespace TerminalGameEngine.Loader;

/// <summary>
/// Carrega arquivos .comp.yaml e instancia Components.
/// </summary>
public static class ComponentLoader
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    // Cache de components carregados
    private static readonly Dictionary<string, YamlComponent> ComponentCache = new();

    /// <summary>
    /// Carrega e instancia um component.
    /// </summary>
    public static Component? Instantiate(string path)
    {
        var yamlComp = Load(path);
        return CreateComponent(yamlComp);
    }

    /// <summary>
    /// Carrega um arquivo .comp.yaml (com cache).
    /// </summary>
    public static YamlComponent Load(string path)
    {
        if (ComponentCache.TryGetValue(path, out var cached))
            return cached;

        var yaml = File.ReadAllText(path);
        var comp = Deserializer.Deserialize<YamlComponent>(yaml);

        ComponentCache[path] = comp;
        return comp;
    }

    /// <summary>
    /// Cria um Component a partir dos dados YAML.
    /// Suporta heranca via 'extends'.
    /// </summary>
    private static Component? CreateComponent(YamlComponent yamlComp)
    {
        // Resolve heranca primeiro
        var mergedProps = ResolveInheritance(yamlComp);

        // Pega o tipo do componente (pode vir do pai se nao definido)
        var componentType = yamlComp.Component;
        if (string.IsNullOrEmpty(componentType))
        {
            Console.WriteLine($"[ComponentLoader] Campo 'component' nao definido");
            return null;
        }

        var type = TypeRegistry.ResolveType(componentType, yamlComp.Namespace, yamlComp.Using);
        if (type == null)
        {
            Console.WriteLine($"[ComponentLoader] Tipo nao encontrado: {componentType}");
            return null;
        }

        if (!typeof(Component).IsAssignableFrom(type))
        {
            Console.WriteLine($"[ComponentLoader] Tipo nao e Component: {componentType}");
            return null;
        }

        var component = (Component?)Activator.CreateInstance(type);
        if (component == null) return null;

        // Aplica propriedades mescladas
        if (mergedProps.Count > 0)
        {
            ApplyProperties(component, mergedProps);
        }

        return component;
    }

    /// <summary>
    /// Resolve heranca recursivamente e mescla propriedades.
    /// Filho sobrescreve pai.
    /// </summary>
    private static Dictionary<string, object> ResolveInheritance(YamlComponent yamlComp)
    {
        var result = new Dictionary<string, object>();

        // Se tem extends, carrega o pai primeiro
        if (!string.IsNullOrEmpty(yamlComp.Extends))
        {
            var parent = Load(yamlComp.Extends);

            // Herda o tipo do componente se nao definido
            if (string.IsNullOrEmpty(yamlComp.Component))
            {
                yamlComp.Component = parent.Component;
            }

            // Resolve heranca do pai recursivamente
            var parentProps = ResolveInheritance(parent);

            // Copia props do pai
            foreach (var (key, value) in parentProps)
            {
                result[key] = value;
            }
        }

        // Aplica props do filho (sobrescreve pai)
        if (yamlComp.Properties != null)
        {
            foreach (var (key, value) in yamlComp.Properties)
            {
                result[key] = value;
            }
        }

        return result;
    }

    /// <summary>
    /// Aplica propriedades de um dicionario a um objeto via reflection.
    /// </summary>
    private static void ApplyProperties(object target, Dictionary<string, object> props)
    {
        var type = target.GetType();

        foreach (var (propName, value) in props)
        {
            // Tenta propriedade
            var prop = type.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop != null && prop.CanWrite)
            {
                var convertedValue = ConvertValue(value, prop.PropertyType);
                prop.SetValue(target, convertedValue);
                continue;
            }

            // Tenta campo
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

        // RgbColor
        if (targetType == typeof(RgbColor) && value is Dictionary<object, object> colorDict)
        {
            return new RgbColor(
                (byte)Convert.ToInt32(colorDict["r"]),
                (byte)Convert.ToInt32(colorDict["g"]),
                (byte)Convert.ToInt32(colorDict["b"])
            );
        }

        // Enum
        if (targetType.IsEnum && value is string enumStr)
        {
            return Enum.Parse(targetType, enumStr, ignoreCase: true);
        }

        // Tipos primitivos
        if (targetType == typeof(int)) return Convert.ToInt32(value);
        if (targetType == typeof(float)) return Convert.ToSingle(value);
        if (targetType == typeof(double)) return Convert.ToDouble(value);
        if (targetType == typeof(bool)) return Convert.ToBoolean(value);
        if (targetType == typeof(string)) return value.ToString();
        if (targetType == typeof(byte)) return (byte)Convert.ToInt32(value);

        // Fallback
        return Convert.ChangeType(value, targetType);
    }

    /// <summary>
    /// Limpa cache.
    /// </summary>
    public static void ClearCache()
    {
        ComponentCache.Clear();
    }
}
