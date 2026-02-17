namespace TerminalGameEngine.Query;

/// <summary>
/// API fluent para busca de entities.
/// Alternativa à query string CSS — mesma funcionalidade, com autocomplete.
///
/// Uso:
///   scene.Find().ByName("pilha").First();
///   scene.Find().ByName("Table").Child().HasComponent&lt;RigidBody&gt;().All();
///   entity.Find().ByTag("wall").Enabled().All();
///
/// Fluxo: Filtros → (Combinador → Filtros)* → Terminal
///
/// Filtros adicionam ao selector atual (AND).
/// Combinadores salvam o selector atual e iniciam um novo step.
/// Terminais executam a query e retornam resultados.
/// </summary>
public class EntityFinder
{
    private readonly IEnumerable<Entity> _roots;
    private readonly List<SelectorStep> _steps = new();
    private Selector _current = new();
    private Combinator _nextCombinator = Combinator.Root;

    internal EntityFinder(IEnumerable<Entity> roots)
    {
        _roots = roots;
    }

    // ==========================================
    // Filtros básicos (adicionam ao selector atual)
    // ==========================================

    /// <summary>Filtra por Name exato (#name).</summary>
    public EntityFinder ByName(string name)
    {
        _current.Name = name;
        return this;
    }

    /// <summary>Filtra por Tag (.tag).</summary>
    public EntityFinder ByTag(string tag)
    {
        _current.Tags.Add(tag);
        return this;
    }

    /// <summary>Filtra por tipo C# da entity (bare name).</summary>
    public EntityFinder OfType<T>() where T : Entity
    {
        _current.EntityType = typeof(T).Name;
        return this;
    }

    /// <summary>Filtra por tipo C# da entity (string).</summary>
    public EntityFinder OfType(string typeName)
    {
        _current.EntityType = typeName;
        return this;
    }

    /// <summary>Filtra por presença de component ([Component]).</summary>
    public EntityFinder HasComponent<T>() where T : Component
    {
        _current.Components.Add(typeof(T).Name);
        return this;
    }

    /// <summary>Filtra por presença de component pelo nome (string).</summary>
    public EntityFinder HasComponent(string componentName)
    {
        _current.Components.Add(componentName);
        return this;
    }

    // ==========================================
    // Filtros de atributo name
    // ==========================================

    /// <summary>Name começa com prefix ([name^="x"]).</summary>
    public EntityFinder NameStartsWith(string prefix)
    {
        _current.NameStartsWith = prefix;
        return this;
    }

    /// <summary>Name termina com suffix ([name$="x"]).</summary>
    public EntityFinder NameEndsWith(string suffix)
    {
        _current.NameEndsWith = suffix;
        return this;
    }

    /// <summary>Name contém substring ([name*="x"]).</summary>
    public EntityFinder NameContains(string substring)
    {
        _current.NameContains = substring;
        return this;
    }

    // ==========================================
    // Pseudo-seletores
    // ==========================================

    /// <summary>Filtra entities com components ativos (:enabled).</summary>
    public EntityFinder Enabled()
    {
        _current.Enabled = true;
        return this;
    }

    /// <summary>Filtra entities com components inativos (:disabled).</summary>
    public EntityFinder Disabled()
    {
        _current.Enabled = false;
        return this;
    }

    /// <summary>Primeiro filho do pai (:first-child).</summary>
    public EntityFinder FirstChild()
    {
        _current.IsFirstChild = true;
        return this;
    }

    /// <summary>Último filho do pai (:last-child).</summary>
    public EntityFinder LastChild()
    {
        _current.IsLastChild = true;
        return this;
    }

    /// <summary>N-ésimo filho, 1-based (:nth-child(n)).</summary>
    public EntityFinder NthChild(int n)
    {
        _current.NthChild = n;
        return this;
    }

    /// <summary>Filhos pares (:nth-child(even)).</summary>
    public EntityFinder NthChildEven()
    {
        _current.NthChildEven = true;
        return this;
    }

    /// <summary>Filhos ímpares (:nth-child(odd)).</summary>
    public EntityFinder NthChildOdd()
    {
        _current.NthChildOdd = true;
        return this;
    }

    // ==========================================
    // Combinadores (flush selector, inicia novo step)
    // ==========================================

    /// <summary>Próximo step busca em descendentes (qualquer profundidade).</summary>
    public EntityFinder Descendant()
    {
        Flush();
        _nextCombinator = Combinator.Descendant;
        return this;
    }

    /// <summary>Próximo step busca em filhos diretos.</summary>
    public EntityFinder Child()
    {
        Flush();
        _nextCombinator = Combinator.Child;
        return this;
    }

    /// <summary>Próximo step busca no irmão adjacente (próximo).</summary>
    public EntityFinder AdjacentSibling()
    {
        Flush();
        _nextCombinator = Combinator.AdjacentSibling;
        return this;
    }

    /// <summary>Próximo step busca em todos os irmãos seguintes.</summary>
    public EntityFinder GeneralSibling()
    {
        Flush();
        _nextCombinator = Combinator.GeneralSibling;
        return this;
    }

    // ==========================================
    // Terminais (executa e retorna)
    // ==========================================

    /// <summary>Retorna todas as entities que batem com a query.</summary>
    public IEnumerable<Entity> All()
    {
        return Execute();
    }

    /// <summary>Retorna a primeira entity ou null.</summary>
    public Entity? First()
    {
        return Execute().FirstOrDefault();
    }

    /// <summary>Retorna a primeira entity ou throw se não encontrar.</summary>
    public Entity FirstOrThrow()
    {
        var result = Execute().FirstOrDefault();
        if (result == null)
            throw new InvalidOperationException("[EntityFinder] Nenhuma entity encontrada.");
        return result;
    }

    /// <summary>Retorna true se existe pelo menos uma entity.</summary>
    public bool Any()
    {
        return Execute().Any();
    }

    /// <summary>Retorna a quantidade de entities encontradas.</summary>
    public int Count()
    {
        return Execute().Count();
    }

    // ==========================================
    // Interno
    // ==========================================

    private IEnumerable<Entity> Execute()
    {
        Flush();
        return EntityQueryEngine.Execute(_roots, _steps);
    }

    private void Flush()
    {
        if (!_current.IsEmpty)
        {
            _steps.Add(new SelectorStep(_current, _nextCombinator));
            _current = new Selector();
            _nextCombinator = Combinator.Root; // reseta (será sobrescrito pelo combinador)
        }
    }
}
