# Getting Started

Guia rapido para criar jogos com a TerminalGameEngine.

---

## Requisitos

- .NET 10.0+
- Terminal com suporte a ANSI (Windows Terminal, cmd, iTerm2, etc.)

---

## Instalacao

```bash
# Clone o projeto
git clone <repo>
cd TerminalTetris

# Compile
dotnet build

# Rode
dotnet run
```

> **Nota:** O jogo precisa rodar em terminal real. Nao funciona no pseudo-terminal de IDEs como Rider ou VS Code.

---

## Estrutura do Projeto

```
MeuJogo/
├── GameEngine/           <- Engine (namespace: TerminalGameEngine)
│   ├── Components/       <- Position, Sprite, Camera, Events, RigidBody
│   ├── Event/            <- Sistema de eventos
│   ├── Input/            <- Teclado
│   ├── Loader/           <- Carregadores YAML
│   ├── Renderer/         <- Image, Pixel
│   └── System/           <- EventSystem, RenderSystem, CollisionSystem
│
├── Scenes/               <- Suas cenas
├── Entities/             <- Seus components customizados
├── assets/               <- Arquivos YAML
│   ├── scenes/
│   ├── prefabs/
│   └── components/
│
├── game.yaml             <- Configuracao do jogo
└── Program.cs            <- Ponto de entrada
```

---

## Conceitos Basicos

### ECS (Entity-Component-System)

A engine usa o padrao ECS:

| Conceito | Descricao |
|----------|-----------|
| **Entity** | Container vazio que agrupa components |
| **Component** | Dados e logica (Position, Sprite, Camera) |
| **System** | Processa entities com certos components |
| **Scene** | Contem entities e systems |

```
Scene
  ├── Systems (processam entities)
  │     ├── EventSystem
  │     ├── RenderSystem
  │     └── CollisionSystem
  │
  └── Entities
        ├── Entity (camera)
        │     └── Camera
        │
        └── Entity (player)
              ├── Position
              ├── Sprite
              └── RigidBody
```

---

## Hello World

### Opcao 1: Cena em C#

```csharp
// Scenes/MinhaScene.cs
using TerminalGameEngine;
using TerminalGameEngine.Components;
using TerminalGameEngine.Renderer;
using TerminalGameEngine.System;

public class MinhaScene : Scene
{
    public MinhaScene()
    {
        name = "MinhaScene";
    }

    public override void CreateComponents()
    {
        systems.Add(new EventSystem());
        systems.Add(new RenderSystem());
    }

    public override void CreateEntities()
    {
        // Camera (obrigatoria para renderizar)
        var camera = NewEntity();
        camera.AddComponent(new Camera().SetConfigs(0, 0, 40, 20));

        // Quadrado verde
        var player = NewEntity();
        player.Position.X = 10;
        player.Position.Y = 5;
        player.AddComponent(new Sprite(
            new Image(0, 0, 1, 1, [new Pixel("[]", new RgbColor(0, 255, 0))])
        ));
    }
}
```

```csharp
// Program.cs
using TerminalGameEngine;

var game = new Game();
game.SetScene(new MinhaScene());
game.Run();
```

### Opcao 2: Cena em YAML

```yaml
# assets/scenes/minha-scene.scene.yaml
name: MinhaScene

systems:
  - EventSystem
  - RenderSystem

entities:
  - name: camera
    components:
      - Camera:
          width: 40
          height: 20

  - name: player
    position: { x: 10, y: 5 }
    components:
      - Sprite:
          # sprite simples aqui
```

```csharp
// Program.cs
using TerminalGameEngine;
using TerminalGameEngine.Loader;
using TerminalGameEngine.System;

var game = Game.FromConfig("game.yaml");

// Registra systems disponiveis
SceneLoader.RegisterSystem<EventSystem>("EventSystem");
SceneLoader.RegisterSystem<RenderSystem>("RenderSystem");

game.Run();
```

```yaml
# game.yaml
name: Meu Jogo
version: 1.0.0
initialScene: assets/scenes/minha-scene.scene.yaml

settings:
  fps: 60
```

---

## Components Principais

### Position

Toda entity tem Position automaticamente.

```csharp
entity.Position.X = 10;
entity.Position.Y = 5;
```

### Camera

Obrigatoria para renderizar. Define a area visivel.

```csharp
var camera = new Camera();
camera.SetConfigs(
    terminalX: 0,   // posicao X no terminal
    terminalY: 0,   // posicao Y no terminal
    width: 40,      // largura em pixels
    height: 20      // altura em pixels
);
entity.AddComponent(camera);
```

### Sprite

Aparencia visual da entity.

```csharp
var pixels = new List<Pixel> {
    new Pixel("[]", new RgbColor(255, 0, 0))  // vermelho
};
var image = new Image(0, 0, 1, 1, pixels);
var sprite = new Sprite(image);
entity.AddComponent(sprite);
```

### Events

Sistema de eventos para input e logica.

```csharp
var events = new Events();
entity.AddComponent(events);

// Reagir a tecla
events.triggers.Bind(Key.Space, () => {
    Console.WriteLine("Space pressionado!");
});

// Evento periodico
events.triggers.Repeat(1000, () => {
    // executa a cada 1 segundo
});
```

### RigidBody

Para deteccao de colisao.

```csharp
var body = new RigidBody();
body.Width = 2;
body.Height = 2;
entity.AddComponent(body);
```

---

## Systems

### EventSystem

Processa eventos de teclado e timers.

### RenderSystem

Desenha sprites na camera.

### CollisionSystem

Detecta colisoes entre RigidBodies.

---

## Proximos Passos

- [Sistema Declarativo (YAML)](./declarative-system.md) - Prefabs, Components e Scenes em YAML
- [Sistema de Eventos](./events.md) - Actions, Triggers e Layers
- [Components](./components.md) - Referencia completa

---

## Troubleshooting

### Nada aparece na tela

1. Certifique-se de ter uma Camera
2. Rode em terminal real (nao IDE)
3. Verifique se RenderSystem esta na cena

### Erro WDAC (Windows)

Se aparecer "Uma politica de Controle de Aplicativo bloqueou este arquivo":

1. Desative Smart App Control (Windows 11): Configuracoes > Seguranca > Controle de aplicativo
2. Ou rode como Administrador

### Input nao funciona

1. Certifique-se de ter EventSystem na cena
2. Verifique se a entity tem component Events
