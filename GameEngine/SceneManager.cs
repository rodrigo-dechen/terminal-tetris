namespace TerminalGameEngine;

public class SceneManager
{
    private readonly List<Scene?> scenes = new();

    // Adiciona e associa nome (verifica duplicidade)
    public void AddScene(string name, Scene? scene)
    {
        if (scene == null) throw new ArgumentNullException(nameof(scene));
        
        if (scenes.Any(s => s?.name == name))
            throw new InvalidOperationException($"Scene '{name}' already exists.");

        scene.name = name;
        scenes.Add(scene);
    }

    // Adiciona sem nome (útil quando já tiver sido nomeada)
    public void AddScene(Scene scene)
    {
        scenes.Add(scene);
        scene.CreateComponents();
        scene.CreateEntities();
    }

    // Recupera por nome (lança se não encontrar)
    public Scene Get(string name)
    {
        var scene = scenes.FirstOrDefault(e => e?.name == name);
        if (scene == null)
            throw new KeyNotFoundException($"Scene '{name}' not found.");
        return scene;
    }

    // Tenta recuperar por nome (não lança)
    public bool TryGet(string name, out Scene? scene)
    {
        scene = scenes.FirstOrDefault(e => e?.name == name);
        return scene != null;
    }

    // Remove cena por nome (silencioso)
    public bool RemoveScene(string name)
    {
        var scene = scenes.FirstOrDefault(e => e?.name == name);
        if (scene == null) return false;
        return scenes.Remove(scene);
    }

    // Remove tudo
    public void Clear() => scenes.Clear();

    // Iterador de cenas ativas (Running == true)
    public IEnumerable<Scene?> ActiveScenes => scenes.Where(s => s?.Running ?? false);

    // Atualiza todas as cenas ativas.
    // Recomendo passar deltaTime se suas Scenes/systems precisarem
    public void Update(double deltaTime = 0.0)
    {
        // se suas scenes precisam do delta, passe no Update; aqui chamo sem parâmetro (preserva compatibilidade)
        foreach (var scene in ActiveScenes)
        {
            // se Scene.Update aceita deltaTime, troque para: scene.Update(deltaTime);
            scene?.Update();
        }
    }

    // Desenha todas as cenas ativas (ordem de desenho pode importar)
    public void Draw()
    {
        foreach (var scene in ActiveScenes)
        {
            //Terminal.Log(scene?.name ?? "");
            
            scene?.Draw();
        }
    }
}