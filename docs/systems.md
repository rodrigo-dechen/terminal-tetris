# Systems

Systems processam components a cada frame. Implementam a interface `ISystem`.

## ISystem

```csharp
public interface ISystem
{
    bool Running { get; set; }
    void Run();
    void Pause();
    void Update(Scene scene);
    void Draw(Scene scene);
}
```

## EventSystem

Processa eventos de input e temporizados.

**Responsabilidades:**
- Captura teclas pressionadas
- Dispara eventos vinculados (Bind)
- Processa eventos agendados (Schedule, Repeat)
- Executa handlers registrados (On, Once, Layer)

```csharp
// Adicionar na cena (ja vem por padrao no Scene2D)
systems.Add(new EventSystem());
```

**Fluxo:**
```
EventSystem.Update()
    |
    +---> InputListener.Dispatch()     # Pega teclas pressionadas
    |
    +---> Triggers.Tick(deltaTime)     # Processa Schedule/Repeat
    |
    +---> Para cada evento disparado:
              |
              +---> Dispatcher.Dispatch(eventName)
                        |
                        +---> Executa handlers em ordem de layer
```

## RenderSystem

Renderiza sprites na camera.

**Responsabilidades:**
- Encontra todas as Cameras na cena
- Encontra todos os Sprites visiveis
- Calcula posicao relativa a camera
- Desenha no buffer

```csharp
systems.Add(new RenderSystem());
```

**Fluxo:**
```
RenderSystem.Draw()
    |
    +---> Para cada Camera:
    |       |
    |       +---> camera.Reset()  # Limpa buffer
    |
    +---> Para cada Sprite visivel:
    |       |
    |       +---> Para cada Camera:
    |               |
    |               +---> Calcula posicao (sprite - camera)
    |               +---> camera.SetImage(image, x, y)
    |
    +---> Para cada Camera:
            |
            +---> camera.Draw()  # Envia para terminal
```

## CollisionSystem

Detecta colisoes entre RigidBodies e notifica CollisionListeners.

**Responsabilidades:**
- Encontra todos os RigidBodies na cena
- Testa colisao entre pares (3 fases: layer, AABB, pixel)
- Chama RigidBody.CollidesWith() (callback OnCollision)
- Notifica CollisionListeners (dispara eventos baseados em regras)

```csharp
systems.Add(new CollisionSystem());
```

**Fluxo:**
```
CollisionSystem.Update()
    |
    +---> Pega todos os RigidBodies
    |
    +---> Para cada par (A, B):
            |
            +---> LayerCollision(A, B)    # Checa se layers colidem (bitmask)
            +---> IntersectCollision(A,B) # Checa se areas se sobrepoem (AABB)
            +---> BodyCollision(A, B)     # Checa pixel a pixel
            |
            +---> Se colidiu:
            |       +---> A.CollidesWith(B)  # Callback OnCollision
            |       +---> B.CollidesWith(A)
            |
            +---> Notifica CollisionListeners:
                    +---> A -> listener?.OnCollisionWith(B)  # Testa regras, dispara eventos
                    +---> B -> listener?.OnCollisionWith(A)
```

**Separacao de responsabilidades:**
- `RigidBody` = **fisica** (shape, layers, deteccao, WouldCollide)
- `CollisionListener` = **reacoes** (regras configuraveis que disparam eventos)
- `CollisionSystem` = **orquestrador** (detecta e notifica ambos)

## Criando um System Customizado

```csharp
public class GravitySystem : ISystem
{
    public bool Running { get; set; } = true;

    public void Run()   => Running = true;
    public void Pause() => Running = false;

    public void Update(Scene scene)
    {
        if (!Running) return;

        // Aplica gravidade em todas entidades com RigidBody
        foreach (var body in scene.QueryComponents<RigidBody>())
        {
            if (body.Entity == null) continue;
            body.Entity.Position.Y += 9.8f * Loop.DeltaTime;
        }
    }

    public void Draw(Scene scene)
    {
        // Nada para desenhar
    }
}

// Usar:
systems.Add(new GravitySystem());
```

## Scene2D

Cena pre-configurada com os systems padrao.

```csharp
public class Scene2D : Scene
{
    public Scene2D()
    {
        systems.Add(new EventSystem());
        systems.Add(new RenderSystem());
        systems.Add(new CollisionSystem());
    }
}

// Usar como base:
public class MinhaScene : Scene2D
{
    public override void CreateEntities()
    {
        // Ja tem os 3 systems configurados
    }
}
```
