# TerminalGameEngine

Uma game engine para jogos de terminal em C# (.NET 10), usando arquitetura **ECS (Entity-Component-System)**.

## Sobre

TerminalGameEngine permite criar jogos no terminal com:
- Renderizacao com cores RGB (ANSI escape codes)
- Sistema de eventos com layers de prioridade
- Input de teclado assíncrono
- Deteccao de colisao
- Game loop com controle de FPS e DeltaTime

## Exemplo Rapido

```csharp
using TerminalGameEngine;
using TerminalGameEngine.Components;
using TerminalGameEngine.Renderer;

// Cria uma cena
public class MinhaScene : Scene
{
    public override void CreateEntities()
    {
        // Camera
        var camera = NewEntity();
        camera.AddComponent(new Camera().SetConfigs(0, 0, 40, 20));

        // Entidade com sprite
        var player = NewEntity();
        player.Position.X = 10;
        player.Position.Y = 5;
        player.AddComponent(new Sprite(
            new Image(0, 0, 2, 1, [new Pixel("[]", new RgbColor(0, 255, 0))])
        ));
    }
}

// Inicia o jogo
new Game(new MinhaScene()).Run();
```

## Arquitetura

```
Game.Run()
    |
    v
SceneManager
    |
    v
Scene
    |
    +---> Systems (EventSystem, RenderSystem, CollisionSystem)
    |
    +---> Entities
              |
              +---> Components (Position, Sprite, Camera, Events, RigidBody)
```

## Documentacao

- [Arquitetura](docs/architecture.md) - Visao geral do ECS e game loop
- [Sistema de Eventos](docs/events.md) - Actions, Triggers e Layers
- [Components](docs/components.md) - Position, Sprite, Camera, Events, RigidBody
- [Systems](docs/systems.md) - EventSystem, RenderSystem, CollisionSystem
- [Input](docs/input.md) - Teclado e mapeamento de teclas

## Requisitos

- .NET 10.0+
- Terminal com suporte a ANSI escape codes (Windows Terminal, cmd, etc.)

## Como Usar

```bash
dotnet build
dotnet run
```

## Estrutura de Pastas

```
GameEngine/
├── Components/     # Position, Sprite, Camera, Events, RigidBody
├── Event/          # Actions, Triggers, Dispatcher
├── Input/          # Key, InputListener
├── Interfaces/     # IGameLoop, IGameDraw
├── Renderer/       # Image, Pixel
├── Scenes/         # Scene2D
├── System/         # EventSystem, RenderSystem, CollisionSystem
├── Entity.cs
├── Component.cs
├── Scene.cs
├── Game.cs
├── Loop.cs
└── Terminal.cs
```

## Licenca

MIT
