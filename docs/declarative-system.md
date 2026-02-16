# Sistema Declarativo (YAML)

Defina cenas, prefabs e components em arquivos YAML ao inves de codigo C#.

---

## Visao Geral

| Arquivo | Extensao | Proposito |
|---------|----------|-----------|
| **Scene** | `.scene.yaml` | Cena completa com entities e systems |
| **Prefab** | `.prefab.yaml` | Entity reutilizavel (template) |
| **Component** | `.comp.yaml` | Preset de component com valores padrao |
| **Config** | `game.yaml` | Configuracao do jogo |

```
assets/
├── scenes/
│   ├── menu.scene.yaml
│   └── game.scene.yaml
│
├── prefabs/
│   ├── player.prefab.yaml
│   └── enemy.prefab.yaml
│
└── components/
    ├── layout-button.comp.yaml
    └── layout-window.comp.yaml
```

---

## game.yaml

Configuracao principal do jogo.

```yaml
name: Meu Jogo
version: 1.0.0
initialScene: assets/scenes/menu.scene.yaml

settings:
  fps: 60
```

### Carregando no C#

```csharp
// Program.cs
using TerminalGameEngine;
using TerminalGameEngine.Loader;
using TerminalGameEngine.System;

// Carrega config
var game = Game.FromConfig("game.yaml");

// Registra namespaces do seu jogo
TypeRegistry.AddDefaultNamespace("MeuJogo.Entities");

// Registra systems disponiveis para YAML
SceneLoader.RegisterSystem<EventSystem>("EventSystem");
SceneLoader.RegisterSystem<RenderSystem>("RenderSystem");
SceneLoader.RegisterSystem<CollisionSystem>("CollisionSystem");

// Roda!
game.Run();
```

---

## Scene (.scene.yaml)

Cena completa com entities e systems.

```yaml
# assets/scenes/game.scene.yaml

# Resolucao de tipos (opcional)
namespace: MeuJogo.Scenes
using:
  - TGE.Components
  - MeuJogo.Entities

# Metadados
name: GameScene

# Systems ativos nesta cena
systems:
  - EventSystem
  - RenderSystem
  - CollisionSystem

# Entities
entities:
  # Entity com components inline
  - name: camera
    components:
      - Camera:
          width: 40
          height: 20

  # Entity com posicao
  - name: player
    position: { x: 10, y: 5 }
    components:
      - Sprite:
          # ...
      - RigidBody:
          width: 2
          height: 2

  # Entity usando prefab
  - name: enemy1
    position: { x: 20, y: 10 }
    prefab: assets/prefabs/enemy.prefab.yaml

  # Entity com filhos
  - name: ui
    children:
      - name: score
        position: { x: 0, y: 0 }
        components:
          - UILabel:
              text: "Score: 0"
```

---

## Prefab (.prefab.yaml)

Template de entity reutilizavel.

```yaml
# assets/prefabs/enemy.prefab.yaml

namespace: MeuJogo.Entities
using:
  - TGE.Components

name: Enemy
tags:
  - enemy
  - npc

entity:
  components:
    - Sprite:
        # definicao do sprite

    - RigidBody:
        width: 2
        height: 2

    - EnemyAI:
        speed: 5
        aggroRange: 10

  # Prefab pode ter filhos
  children:
    - name: healthbar
      position: { x: 0, y: -1 }
      components:
        - UIHealthBar:
            maxHealth: 100
```

### Usando Prefab em Cena

```yaml
# Na scene
entities:
  - name: enemy1
    position: { x: 10, y: 5 }
    prefab: assets/prefabs/enemy.prefab.yaml

    # Sobrescrever valores (opcional)
    overrides:
      components:
        - EnemyAI:
            speed: 10  # mais rapido
```

### Instanciando Prefab em C#

```csharp
var enemy = PrefabLoader.Instantiate("assets/prefabs/enemy.prefab.yaml");
scene.AddEntity(enemy);
```

---

## Component (.comp.yaml)

Preset de component com valores padrao. Util para reutilizar configuracoes.

```yaml
# assets/components/layout-button.comp.yaml

name: LayoutButton
component: UILayout

properties:
  borderEnabled: false
  textColor: { r: 255, g: 255, b: 255 }
  backgroundColor: { r: 50, g: 50, b: 50 }
  padding: 2
```

### Usando Component Preset

```yaml
# Em um prefab ou scene
components:
  - component: assets/components/layout-button.comp.yaml
```

### Heranca de Components (extends)

Components podem herdar de outros:

```yaml
# assets/components/layout-button-primary.comp.yaml

name: LayoutButtonPrimary
extends: assets/components/layout-button.comp.yaml

# Herda tudo do pai, sobrescreve apenas o necessario
properties:
  borderEnabled: true
  backgroundColor: { r: 0, g: 100, b: 200 }
```

A heranca e recursiva - um component pode estender outro que estende outro.

---

## Resolucao de Tipos

### namespace e using

Similar ao C#, arquivos YAML podem declarar namespaces:

```yaml
namespace: MeuJogo.Entities    # onde este arquivo "mora"
using:                          # importa outros namespaces
  - TGE.Components
  - MeuJogo.UI
```

### Ordem de Busca

Quando voce escreve `Camera:`, o loader busca nesta ordem:

1. `namespace` do proprio arquivo
2. `using` declarados
3. Namespaces default registrados no TypeRegistry
4. Aliases (TGE -> TerminalGameEngine)

### Aliases Disponiveis

| Alias | Namespace Completo |
|-------|-------------------|
| `TGE` | `TerminalGameEngine` |
| `TGE.Components` | `TerminalGameEngine.Components` |

```yaml
using:
  - TGE.Components    # = TerminalGameEngine.Components
```

---

## Tipos de Valores

### Numeros

```yaml
x: 10        # int
speed: 2.5   # float
```

### Strings

```yaml
name: "Meu Texto"
text: Player
```

### Booleanos

```yaml
enabled: true
visible: false
```

### Cores (RgbColor)

```yaml
# Formato dicionario
color: { r: 255, g: 128, b: 0 }

# Formato array (em sprites)
fg: [255, 128, 0]
```

### Posicao

```yaml
position: { x: 10, y: 5 }
```

### Enums

```yaml
borderStyle: single    # BorderStyle.Single
textAlign: center      # TextAlign.Center
```

### Listas

```yaml
tags:
  - enemy
  - boss
```

### Sprites Visuais

Sprites sao definidos com formato visual legivel. Veja [components.md](components.md#formato-spriteyaml) para documentacao completa.

```yaml
image:
  fg: [128, 0, 128]
  colors:
    T: { char: "[]" }
  sprite: |
    . . . .
    T T T .
    . T . .
```

---

## Exemplos Completos

### Tetromino T

```yaml
# assets/prefabs/tetromino-t0.prefab.yaml

namespace: TerminalTetris.Components
using:
  - TGE.Components

name: TetrominoT0

entity:
  components:
    - TetrominoData:
        type: T
        color: { r: 128, g: 0, b: 128 }
        rotationIndex: 0
        nextRotation: tetromino-t1.prefab.yaml
        prevRotation: tetromino-t3.prefab.yaml

    - Sprite:
        image:
          colors:
            T: { char: "[]", fg: [128, 0, 128] }
          sprite: |
            . . . .
            . . . .
            T T T .
            . T . .
```

### Menu Scene

```yaml
# assets/scenes/menu.scene.yaml

namespace: MeuJogo.Scenes
using:
  - TGE.Components

name: MenuScene

systems:
  - EventSystem
  - RenderSystem

entities:
  - name: camera
    components:
      - Camera:
          width: 60
          height: 20

  - name: title
    position: { x: 25, y: 3 }
    components:
      - UILabel:
          text: "MEU JOGO"

  - name: btnStart
    position: { x: 20, y: 10 }
    prefab: assets/prefabs/button.prefab.yaml
    overrides:
      components:
        - UIButton:
            text: "[ Iniciar ]"
            clickEvent: "menu:start"

  - name: btnQuit
    position: { x: 20, y: 12 }
    prefab: assets/prefabs/button.prefab.yaml
    overrides:
      components:
        - UIButton:
            text: "[  Sair  ]"
            clickEvent: "menu:quit"
```

---

## Boas Praticas

### Organize por Funcao

```
assets/
├── scenes/           # cenas do jogo
├── prefabs/
│   ├── ui/           # prefabs de UI
│   ├── enemies/      # prefabs de inimigos
│   └── items/        # prefabs de itens
└── components/       # presets de components
```

### Use Prefabs para Reutilizacao

Se voce vai usar a mesma entity em varios lugares, crie um prefab:

```yaml
# Ruim: copiar/colar em cada cena
entities:
  - name: enemy1
    components:
      - Sprite: ...
      - RigidBody: ...
      - EnemyAI: ...

# Bom: usar prefab
entities:
  - name: enemy1
    prefab: assets/prefabs/enemy.prefab.yaml
```

### Use Component Presets para Consistencia

Se varios components usam os mesmos valores, crie um preset:

```yaml
# assets/components/layout-dark.comp.yaml
name: LayoutDark
component: UILayout

properties:
  backgroundColor: { r: 30, g: 30, b: 30 }
  textColor: { r: 200, g: 200, b: 200 }
```

### Use extends para Variacoes

```yaml
# Base
# layout-button.comp.yaml
properties:
  padding: 2
  textAlign: center

# Variacao
# layout-button-danger.comp.yaml
extends: layout-button.comp.yaml
properties:
  backgroundColor: { r: 200, g: 0, b: 0 }
```

---

## Proximos Passos

- [Getting Started](./getting-started.md) - Tutorial inicial
- [Sistema de Eventos](./events.md) - Actions, Triggers e Layers
