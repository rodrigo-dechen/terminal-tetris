namespace TerminalGameEngine.Query;

/// <summary>
/// Motor de busca que executa queries CSS contra a árvore de entities.
///
/// Algoritmo de narrowing:
///   1. Step[0] (Root): busca entre todas as entities candidatas
///   2. Steps seguintes: filtra baseado no combinador
///      - Descendant: busca em entity.GetAllEntities()
///      - Child: busca em entity.Entities (diretos)
///      - AdjacentSibling: próximo irmão na lista do pai
///      - GeneralSibling: todos os irmãos seguintes
///
/// Usa HashSet para deduplicação — uma entity nunca aparece duas vezes.
/// </summary>
public static class EntityQueryEngine
{
    /// <summary>
    /// Executa uma query CSS (string) contra um conjunto de entities raiz.
    /// </summary>
    public static IEnumerable<Entity> Query(IEnumerable<Entity> rootEntities, string queryString)
    {
        var steps = SelectorParser.Parse(queryString);
        return Execute(rootEntities, steps);
    }

    /// <summary>
    /// Executa steps já parseados contra um conjunto de entities raiz.
    /// </summary>
    public static IEnumerable<Entity> Execute(IEnumerable<Entity> rootEntities, List<SelectorStep> steps)
    {
        if (steps.Count == 0)
            return Enumerable.Empty<Entity>();

        var roots = rootEntities.ToList();

        // Step 0 (Root): busca entre raízes + todos os descendentes
        var candidates = FindMatches(
            AllEntities(roots),
            steps[0].Selector
        );

        // Steps seguintes: narrowing por combinador
        for (int i = 1; i < steps.Count; i++)
        {
            var step = steps[i];
            var nextCandidates = new HashSet<Entity>();

            foreach (var candidate in candidates)
            {
                var matches = step.Combinator switch
                {
                    Combinator.Descendant      => FindMatches(candidate.GetAllEntities(), step.Selector),
                    Combinator.Child           => FindMatchesWithIndex(candidate.Entities, step.Selector),
                    Combinator.AdjacentSibling => FindAdjacentSibling(candidate, step.Selector),
                    Combinator.GeneralSibling  => FindGeneralSiblings(candidate, step.Selector),
                    _ => Enumerable.Empty<Entity>()
                };

                foreach (var match in matches)
                    nextCandidates.Add(match);
            }

            candidates = nextCandidates;
        }

        return candidates;
    }

    /// <summary>
    /// Retorna todas as entities raiz + todos os descendentes (flat).
    /// </summary>
    private static IEnumerable<Entity> AllEntities(List<Entity> roots)
    {
        foreach (var root in roots)
        {
            yield return root;
            foreach (var descendant in root.GetAllEntities())
                yield return descendant;
        }
    }

    /// <summary>
    /// Filtra entities que batem com o selector.
    /// Não passa childIndex (pseudo-seletores posicionais não funcionam aqui).
    /// </summary>
    private static HashSet<Entity> FindMatches(IEnumerable<Entity> entities, Selector selector)
    {
        var results = new HashSet<Entity>();
        foreach (var entity in entities)
        {
            if (selector.Matches(entity))
                results.Add(entity);
        }
        return results;
    }

    /// <summary>
    /// Filtra filhos diretos passando childIndex e siblingCount pro selector.
    /// Necessário para :first-child, :last-child, :nth-child.
    /// </summary>
    private static HashSet<Entity> FindMatchesWithIndex(IReadOnlyList<Entity> children, Selector selector)
    {
        var results = new HashSet<Entity>();
        var count = children.Count;
        for (int idx = 0; idx < count; idx++)
        {
            if (selector.Matches(children[idx], idx, count))
                results.Add(children[idx]);
        }
        return results;
    }

    /// <summary>
    /// Busca o próximo irmão adjacente (+) que bate com o selector.
    /// </summary>
    private static IEnumerable<Entity> FindAdjacentSibling(Entity entity, Selector selector)
    {
        var siblings = GetSiblings(entity);
        if (siblings == null) yield break;

        var found = false;
        foreach (var sibling in siblings)
        {
            if (found)
            {
                // Este é o próximo irmão
                if (selector.Matches(sibling, IndexOf(siblings, sibling), siblings.Count))
                    yield return sibling;
                yield break; // + só pega o PRÓXIMO
            }
            if (sibling == entity)
                found = true;
        }
    }

    /// <summary>
    /// Busca todos os irmãos seguintes (~) que batem com o selector.
    /// </summary>
    private static IEnumerable<Entity> FindGeneralSiblings(Entity entity, Selector selector)
    {
        var siblings = GetSiblings(entity);
        if (siblings == null) yield break;

        var found = false;
        for (int idx = 0; idx < siblings.Count; idx++)
        {
            if (found)
            {
                if (selector.Matches(siblings[idx], idx, siblings.Count))
                    yield return siblings[idx];
            }
            if (siblings[idx] == entity)
                found = true;
        }
    }

    /// <summary>
    /// Retorna a lista de irmãos de uma entity (filhos do pai).
    /// </summary>
    private static IReadOnlyList<Entity>? GetSiblings(Entity entity)
    {
        return entity.Parent?.Entities;
    }

    /// <summary>
    /// Retorna o índice de uma entity na lista de irmãos.
    /// </summary>
    private static int IndexOf(IReadOnlyList<Entity> list, Entity entity)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] == entity) return i;
        }
        return -1;
    }
}
