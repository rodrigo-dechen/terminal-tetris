using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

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
            SmartFactory.ApplyProperties(component, mergedProps);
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
    /// Limpa cache.
    /// </summary>
    public static void ClearCache()
    {
        ComponentCache.Clear();
    }
}
