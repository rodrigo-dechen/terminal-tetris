namespace TerminalGameEngine.Loader;

/// <summary>
/// Registro de tipos e aliases para resolucao de nomes no YAML.
/// Permite usar "TGE" em vez de "TerminalGameEngine".
/// </summary>
public static class TypeRegistry
{
    // Aliases de namespace (TGE -> TerminalGameEngine)
    private static readonly Dictionary<string, string> NamespaceAliases = new()
    {
        ["TGE"] = "TerminalGameEngine"
    };

    // Namespaces default (sempre disponiveis)
    private static readonly List<string> DefaultNamespaces = new()
    {
        "TerminalGameEngine.Components",
        "TerminalGameEngine.UI",
        "TerminalGameEngine.System",  // EventSystem, RenderSystem, CollisionSystem
        "TerminalGameEngine.Loader"   // ISchemaHandler e derivados
    };

    // Cache de tipos ja resolvidos
    private static readonly Dictionary<string, Type> TypeCache = new();

    /// <summary>
    /// Registra um alias de namespace.
    /// Ex: RegisterAlias("TGE", "TerminalGameEngine")
    /// </summary>
    public static void RegisterAlias(string alias, string fullNamespace)
    {
        NamespaceAliases[alias] = fullNamespace;
    }

    /// <summary>
    /// Adiciona um namespace aos defaults.
    /// </summary>
    public static void AddDefaultNamespace(string ns)
    {
        if (!DefaultNamespaces.Contains(ns))
        {
            DefaultNamespaces.Add(ns);
        }
    }

    /// <summary>
    /// Expande aliases em um namespace.
    /// Ex: "TGE.Components" -> "TerminalGameEngine.Components"
    /// </summary>
    public static string ExpandNamespace(string ns)
    {
        if (string.IsNullOrEmpty(ns)) return ns;

        foreach (var (alias, full) in NamespaceAliases)
        {
            if (ns == alias)
                return full;

            if (ns.StartsWith(alias + "."))
                return full + ns.Substring(alias.Length);
        }

        return ns;
    }

    /// <summary>
    /// Resolve um nome de tipo para um Type.
    /// Busca na ordem: namespace do arquivo, usings, defaults.
    /// </summary>
    public static Type? ResolveType(string typeName, string? fileNamespace, List<string>? usings)
    {
        // Checa cache primeiro
        var cacheKey = $"{fileNamespace}|{string.Join(",", usings ?? new List<string>())}|{typeName}";
        if (TypeCache.TryGetValue(cacheKey, out var cached))
            return cached;

        // Monta lista de namespaces para buscar
        var searchNamespaces = new List<string>();

        // 1. Namespace do arquivo
        if (!string.IsNullOrEmpty(fileNamespace))
        {
            searchNamespaces.Add(ExpandNamespace(fileNamespace));
        }

        // 2. Usings do arquivo
        if (usings != null)
        {
            foreach (var u in usings)
            {
                searchNamespaces.Add(ExpandNamespace(u));
            }
        }

        // 3. Namespaces default
        searchNamespaces.AddRange(DefaultNamespaces);

        // Busca o tipo em cada namespace
        var type = FindType(typeName, searchNamespaces);

        // Cacheia resultado
        if (type != null)
        {
            TypeCache[cacheKey] = type;
        }

        return type;
    }

    /// <summary>
    /// Busca um tipo pelo nome em uma lista de namespaces.
    /// </summary>
    private static Type? FindType(string typeName, List<string> namespaces)
    {
        // Se ja tem namespace completo, tenta direto
        if (typeName.Contains('.'))
        {
            var expanded = ExpandNamespace(typeName);
            return FindTypeInAssemblies(expanded);
        }

        // Busca em cada namespace
        foreach (var ns in namespaces)
        {
            var fullName = $"{ns}.{typeName}";
            var type = FindTypeInAssemblies(fullName);
            if (type != null) return type;
        }

        // Tenta sem namespace (types globais)
        return FindTypeInAssemblies(typeName);
    }

    /// <summary>
    /// Busca um tipo pelo nome completo em todos os assemblies carregados.
    /// </summary>
    private static Type? FindTypeInAssemblies(string fullTypeName)
    {
        // Tenta no assembly atual primeiro
        var type = Type.GetType(fullTypeName);
        if (type != null) return type;

        // Busca em todos os assemblies carregados
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            type = assembly.GetType(fullTypeName);
            if (type != null) return type;
        }

        return null;
    }

    /// <summary>
    /// Limpa o cache de tipos (util para hot reload).
    /// </summary>
    public static void ClearCache()
    {
        TypeCache.Clear();
    }
}
