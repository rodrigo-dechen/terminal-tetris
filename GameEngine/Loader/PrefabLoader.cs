using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace TerminalGameEngine.Loader;

/// <summary>
/// Carrega arquivos .prefab.yaml e instancia Entities.
/// </summary>
public static class PrefabLoader
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    // Cache de prefabs carregados
    private static readonly Dictionary<string, YamlPrefab> PrefabCache = new();

    /// <summary>
    /// Carrega e instancia um prefab.
    /// </summary>
    /// <param name="path">Caminho do arquivo .prefab.yaml</param>
    /// <returns>Entity instanciada</returns>
    public static Entity Instantiate(string path)
    {
        var prefab = Load(path);
        return CreateEntity(prefab);
    }

    /// <summary>
    /// Carrega e instancia um prefab com overrides.
    /// </summary>
    public static Entity Instantiate(string path, YamlOverrides? overrides)
    {
        var prefab = Load(path);
        return CreateEntity(prefab, overrides);
    }

    /// <summary>
    /// Carrega um arquivo .prefab.yaml (com cache).
    /// </summary>
    public static YamlPrefab Load(string path)
    {
        if (PrefabCache.TryGetValue(path, out var cached))
            return cached;

        var yaml = File.ReadAllText(path);
        var prefab = Deserializer.Deserialize<YamlPrefab>(yaml);

        PrefabCache[path] = prefab;
        return prefab;
    }

    /// <summary>
    /// Cria uma Entity a partir de um prefab deserializado.
    /// </summary>
    private static Entity CreateEntity(YamlPrefab prefab, YamlOverrides? overrides = null)
    {
        var entity = new Entity();

        if (prefab.Entity == null)
            return entity;

        // Aplica components
        if (prefab.Entity.Components != null)
        {
            foreach (var compData in prefab.Entity.Components)
            {
                var component = CreateComponent(compData, prefab.Namespace, prefab.Using);
                if (component != null)
                {
                    entity.AddComponent(component);
                }
            }
        }

        // Aplica overrides de components
        if (overrides?.Components != null)
        {
            foreach (var compData in overrides.Components)
            {
                ApplyComponentOverride(entity, compData, prefab.Namespace, prefab.Using);
            }
        }

        // Aplica override de posicao
        if (overrides?.Position != null)
        {
            entity.Position.X = overrides.Position.X;
            entity.Position.Y = overrides.Position.Y;
        }

        // Cria filhos
        if (prefab.Entity.Children != null)
        {
            foreach (var childData in prefab.Entity.Children)
            {
                var child = CreateEntityFromData(childData, prefab.Namespace, prefab.Using);
                entity.AddEntity(child);
            }
        }

        return entity;
    }

    /// <summary>
    /// Cria uma Entity a partir de YamlEntity (inline ou referencia a prefab).
    /// </summary>
    private static Entity CreateEntityFromData(YamlEntity data, string? fileNamespace, List<string>? usings)
    {
        Entity entity;

        // Se referencia um prefab, carrega ele
        if (!string.IsNullOrEmpty(data.Prefab))
        {
            entity = Instantiate(data.Prefab, data.Overrides);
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
                var child = CreateEntityFromData(childData, fileNamespace, usings);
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
        // { component: "components/layout-button.comp.yaml" }
        if (compData.TryGetValue("component", out var compPath) && compPath is string path)
        {
            return ComponentLoader.Instantiate(path);
        }

        // Formato 2: component inline
        // { UIButton: { text: "OK", clickEvent: "" } }
        foreach (var (typeName, props) in compData)
        {
            var type = TypeRegistry.ResolveType(typeName, fileNamespace, usings);
            if (type == null)
            {
                Console.WriteLine($"[PrefabLoader] Tipo nao encontrado: {typeName}");
                continue;
            }

            if (!typeof(Component).IsAssignableFrom(type))
            {
                Console.WriteLine($"[PrefabLoader] Tipo nao e Component: {typeName}");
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
                // Tenta setar via propriedade que aceita o tipo string convertido
                SmartFactory.ApplyStringShorthand(component, stringValue);
            }

            return component;
        }

        return null;
    }

    /// <summary>
    /// Aplica override de component em uma entity existente.
    /// </summary>
    private static void ApplyComponentOverride(Entity entity, Dictionary<string, object> compData, string? fileNamespace, List<string>? usings)
    {
        foreach (var (typeName, props) in compData)
        {
            var type = TypeRegistry.ResolveType(typeName, fileNamespace, usings);
            if (type == null) continue;

            // Busca component existente do mesmo tipo
            var existing = entity.Components.FirstOrDefault(c => c.GetType() == type);
            if (existing != null && props is Dictionary<object, object> propsDict)
            {
                SmartFactory.ApplyProperties(existing, propsDict);
            }
        }
    }

    /// <summary>
    /// Limpa cache de prefabs.
    /// </summary>
    public static void ClearCache()
    {
        PrefabCache.Clear();
    }
}
