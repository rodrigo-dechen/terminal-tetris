# Arquitetura

TerminalGameEngine usa o padrao **ECS (Entity-Component-System)**.

## O que e ECS?

- **Entity**: Um container que agrupa components. Tem posicao, nome, tags e pode ter filhos.
- **Component**: Dados e logica. Exemplos: Position, Sprite, Camera, RigidBody, CollisionListener.
- **System**: Processa components. Exemplos: RenderSystem, CollisionSystem.

## Fluxo do Game Loop

```
Game.Run()
    |
    +---> Setup()
    |         |
    |         +---> Terminal.Setup()      # Configura o terminal (cross-platform)
    |         +---> InputListener.Start() # Inicia captura de input
    |         +---> Scene.Run()           # Ativa a cena inicial
    |
    +---> Loop Principal (while true)
              |
              +---> Terminal.MoveToOrigin()
              |
              +---> Scene.Manager.Update()    # Executa sistemas (Update)
              |         |
              |         +---> EventSystem.Update()     # Processa eventos
              |         +---> CollisionSystem.Update() # Detecta colisoes
              |
              +---> Scene.Manager.Draw()      # Executa sistemas (Draw)
              |         |
              |         +---> RenderSystem.Draw()      # Renderiza sprites
              |
              +---> Terminal.Flush()          # Envia buffer para tela
              +---> Terminal.DrawConsole()    # Desenha logs/debug
              |
              +---> Loop.Update()             # Calcula DeltaTime
              +---> Loop.SleepUntilNextFrame() # Controla FPS
```

## Hierarquia de Classes

```
Scene (contem Systems e Entities)
  |
  +---> Systems
  |       +---> EventSystem
  |       +---> RenderSystem
  |       +---> CollisionSystem
  |
  +---> Entities (podem ter filhos, Name e Tags)
          |
          +---> Components
                  +---> Position (obrigatorio, criado automaticamente)
                  +---> Sprite
                  +---> Camera
                  +---> Events (actions + triggers)
                  +---> RigidBody (fisica: shape, layers, colisao)
                  +---> CollisionListener (reacoes: regras que disparam eventos)
```

## SceneManager

Gerencia multiplas cenas. Permite trocar entre cenas (menu, gameplay, game over).

```csharp
Scene.Manager.AddScene(minhaScene);
Scene.Manager.Update(); // Atualiza cenas ativas
Scene.Manager.Draw();   // Desenha cenas ativas
```

## Entity

Container para components. Pode ter entidades filhas (hierarquia). Tem nome e tags para identificacao.

```csharp
var entity = scene.NewEntity();
entity.Name = "Player";
entity.Position.X = 10;
entity.Position.Y = 5;

entity.AddComponent(new Sprite(...));
entity.AddComponent(new RigidBody(...));

// Tags — identificacao flexivel
entity.AddTag("solido");
entity.AddTag("movel");
entity.AddTags("jogador", "controlavel");  // Adiciona varias de uma vez
entity.HasTag("solido");   // true
entity.RemoveTag("movel"); // Remove

// Entidades filhas
var child = new Entity();
entity.AddEntity(child); // child.Position e relativa ao pai
```

## Component

Base para todos os components. Tem acesso a Entity e Scene.

```csharp
public class MeuComponent : Component
{
    public override void OnCreate()   { /* Chamado ao entrar na Scene */ }
    public override void OnGameLoop() { /* Chamado a cada frame (update) */ }
    public override void OnGameDraw() { /* Chamado a cada frame (draw) */ }
    public override void OnDestroy()  { /* Chamado ao sair da Scene */ }
}
```

### Ciclo de Vida (Initialized)

Components tem uma flag `Initialized` gerenciada automaticamente pela engine:

- Component adicionado em entity **com Scene** → `OnCreate()` chamado imediatamente
- Component adicionado em entity **sem Scene** → fica pendente
- Entity entra numa Scene → todos components pendentes sao inicializados automaticamente
- Entity sai da Scene → `OnDestroy()` chamado em todos components

Isso permite que o PrefabLoader crie entities com components antes de adicioná-las na Scene.

### Active/Inactive

Components tem uma propriedade `Active` (default `true`):

```csharp
sprite.Active = false;  // Systems ignoram este component
sprite.Active = true;   // Volta a ser processado
```

Systems usam `QueryComponents<T>()` que filtra automaticamente components inativos.
Para acessar todos (inclusive inativos): `QueryComponents<T>(all: true)`.

### Protecao contra Referencia Circular

Entity.AddEntity() detecta ciclos na hierarquia:

```csharp
// A -> B -> C
// C.AddEntity(A) → throw InvalidOperationException (ciclo detectado)
```

## Terminal (Cross-Platform)

O Terminal e cross-platform — funciona em Windows, Linux e macOS:

- **Windows**: P/Invoke para kernel32.dll (habilitar ANSI, controlar echo)
- **Linux/macOS**: ANSI nativo + stty para controlar echo
- **Cleanup**: ProcessExit e CancelKeyPress restauram o terminal ao sair

A deteccao de plataforma usa `RuntimeInformation.IsOSPlatform()` — um unico binario funciona em todos os sistemas.

## Renderizacao e pixelWidth

Caracteres de terminal sao ~2x mais altos que largos. Para pixels ficarem "quadrados", cada pixel ocupa mais de 1 caractere de largura.

O `pixelWidth` controla quantos caracteres do terminal cada pixel ocupa:

```
pixelWidth: 1  →  "#"       (pixel fino)
pixelWidth: 2  →  "##"      (pixel quadrado — default)
pixelWidth: 3  →  "###"     (pixel largo)
```

### Configuracao

**Global (game.yaml):**
```yaml
settings:
  pixelWidth: 2    # default para todas as cameras
```

**Por Camera (override):**
```csharp
camera.PixelWidth = 1;  // UI com 1 char por pixel
// Se nao setado, usa Game.DefaultPixelWidth
```

### FitToWidth

Pixel.FitToWidth ajusta qualquer string pro pixelWidth usando repeticao ciclica:

```
"[]" com width 5 → "[][]["
"123" com width 7 → "1231231"
"[]" com width 1 → "["
```

### Fluxo

```
game.yaml (pixelWidth: 2)
    |
    v
Game.DefaultPixelWidth = 2  (static, acessivel globalmente)
    |
    v
Camera.PixelWidth (usa default OU override proprio)
    |
    v
Camera.Draw() → Pixel.Draw(pixelWidth) → FitToWidth(chars, pixelWidth)
```

## Loop e DeltaTime

O `Loop` controla FPS e calcula o tempo entre frames.

```csharp
Loop.Fps = 60;            // Define FPS alvo
Loop.DeltaTime;           // Tempo desde o ultimo frame (em segundos)
Loop.ElapsedTime;         // Tempo total desde o inicio
```

Usar `DeltaTime` garante movimento consistente independente do FPS:

```csharp
// Errado - depende do FPS
position.X += 5;

// Correto - independente do FPS
position.X += 5 * Loop.DeltaTime;
```
