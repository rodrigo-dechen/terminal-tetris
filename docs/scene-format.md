# Formato Declarativo (YAML)

Sistema de arquivos YAML para definir cenas, prefabs e componentes de forma declarativa.

---

## Tipos de Arquivos

| Extensao | Descricao | Uso |
|----------|-----------|-----|
| `.scene.yaml` | Cena completa | Define entities, systems e estrutura do jogo |
| `.prefab.yaml` | Entity reutilizavel | Template de entity com components |
| `.comp.yaml` | Component reutilizavel | Preset de um component especifico |
| `.sprite.yaml` | Sprite visual | Imagem legivel com paleta de cores |

---

## Estrutura de Pastas

```
assets/
├── scenes/
│   ├── menu.scene.yaml
│   ├── game.scene.yaml
│   └── game-over.scene.yaml
│
├── prefabs/
│   ├── ui/
│   │   ├── button.prefab.yaml
│   │   └── window.prefab.yaml
│   │
│   └── tetris/
│       ├── tetromino-t0.prefab.yaml
│       └── ...
│
└── components/
    ├── layout-button.comp.yaml
    └── layout-window.comp.yaml
```

---

## Resolucao de Tipos (namespace e using)

Similar ao C#, arquivos YAML podem declarar `namespace` e `using`:

```yaml
namespace: TerminalTetris.Tetrominoes    # onde este arquivo "mora"
using:                                    # importa outros namespaces
  - TGE.Components
  - TerminalTetris.Game
```

### Ordem de Busca do Loader

1. `namespace` do proprio arquivo (se declarado)
2. `using` declarados no arquivo
3. Namespaces default do loader (TGE.Components, TGE.UI)
4. Registry de aliases (TGE -> TerminalGameEngine)

### Aliases Disponiveis

| Alias | Namespace Completo |
|-------|-------------------|
| `TGE` | `TerminalGameEngine` |
| `TGE.Components` | `TerminalGameEngine.Components` |
| `TGE.UI` | `TerminalGameEngine.UI` |

---

## Schema: Scene (.scene.yaml)

```yaml
# Resolucao de tipos
namespace: TerminalTetris.Scenes         # opcional
using:                                    # opcional
  - TGE.Components
  - TerminalTetris.Tetrominoes

# Metadados
name: string           # Nome da cena (obrigatorio)
description: string    # Descricao (opcional)

# Systems ativos
systems:
  - EventSystem
  - RenderSystem
  - CollisionSystem

# Entities da cena
entities:
  - name: string
    position: { x: 0, y: 0 }
    components:
      - ComponentType:
          prop: value
    children:
      - ...

  # Ou referencia a prefab
  - name: string
    prefab: prefabs/button.prefab.yaml
    position: { x: 10, y: 5 }
    overrides:
      components:
        - UIButton:
            text: "Novo Texto"
```

---

## Schema: Prefab (.prefab.yaml)

```yaml
# Resolucao de tipos
namespace: TerminalTetris.Tetrominoes    # opcional
using:                                    # opcional
  - TGE.Components

# Metadados
name: string           # Nome do prefab (obrigatorio)
description: string    # Descricao (opcional)
tags:                  # Tags para organizacao (opcional)
  - tetris
  - piece

# Definicao da entity
entity:
  components:
    # Component inline
    - Tetromino:                          # busca no namespace do arquivo
        type: T
        color: { r: 128, g: 0, b: 128 }

    # Component de arquivo externo
    - component: components/layout-button.comp.yaml

    # Component de outro namespace (via using)
    - Sprite:                             # busca via using (TGE.Components)
        char: "[]"

  # Prefabs filhos
  children:
    - prefab: prefabs/label.prefab.yaml
      position: { x: 0, y: 0 }
```

---

## Schema: Component (.comp.yaml)

```yaml
# Resolucao de tipos
namespace: TGE.UI                        # opcional
using:                                    # opcional
  - TGE.Components

# Metadados
name: string           # Nome do preset (obrigatorio)
component: string      # Tipo do component (obrigatorio, herdado se usar extends)
extends: string        # Caminho para .comp.yaml pai (opcional)

# Propriedades
properties:
  borderEnabled: true
  textColor: { r: 255, g: 255, b: 255 }
```

### Heranca de Components (extends)

Components podem herdar de outros usando `extends`. Propriedades do filho sobrescrevem as do pai:

```yaml
# layout-button.comp.yaml (pai)
name: LayoutButton
component: UILayout

properties:
  borderEnabled: false
  textColor: { r: 255, g: 255, b: 255 }
  focusColor: { r: 255, g: 255, b: 0 }
  textAlign: center
```

```yaml
# layout-button-primary.comp.yaml (filho)
name: LayoutButtonPrimary
extends: assets/components/layout-button.comp.yaml

# Herda: textColor, focusColor, textAlign
# Sobrescreve: borderEnabled
# Adiciona: borderStyle, borderColor, backgroundColor
properties:
  borderEnabled: true
  borderStyle: bold
  borderColor: { r: 0, g: 150, b: 255 }
  backgroundColor: { r: 0, g: 80, b: 160 }
```

A heranca e recursiva - um component pode estender outro que estende outro.

---

## Exemplos Completos

### Prefab: tetromino-t0.prefab.yaml

```yaml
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

### Sprite: formato visual (.sprite.yaml)

Sprites podem ser definidos em arquivos `.sprite.yaml` com formato legivel.
Veja [components.md](components.md#formato-spriteyaml) para documentacao completa do formato.

```yaml
# assets/sprites/exemplo.sprite.yaml

fg: [128, 0, 128]     # foreground padrao
bg: [0, 0, 0]         # background padrao (opcional)

colors:
  T: { char: "[]" }   # herda fg/bg padrao
  X: { char: "##", fg: [255, 0, 0] }  # sobrescreve fg

sprite: |
  _ _ _ _ _
  _ . . . _
  _ T T T _
  _ . T . _
  _ _ _ _ _
```

Pode ser usado inline no prefab ou como arquivo externo:

```yaml
# Inline
- Sprite:
    image:
      colors:
        T: { char: "[]", fg: [128, 0, 128] }
      sprite: |
        T T T .
        . T . .

# Arquivo externo (shorthand)
- Sprite: assets/sprites/tetromino-t.sprite.yaml
```

### Prefab: button.prefab.yaml

```yaml
namespace: TGE.UI
using:
  - TGE.Components

name: Button
tags:
  - ui
  - interactive

entity:
  components:
    - UIButton:
        text: "[ Button ]"
        clickEvent: ""

    - component: components/layout-button.comp.yaml

    - UIFocusable:
        tabIndex: 0
        enabled: true
```

### Scene: menu.scene.yaml

```yaml
namespace: TerminalTetris.Scenes
using:
  - TGE.Components
  - TGE.UI

name: MenuScene
description: Tela inicial do jogo

systems:
  - EventSystem
  - RenderSystem
  - UIFocusSystem

entities:
  - name: window
    position: { x: 5, y: 2 }
    components:
      - UIWindow:
          title: "TETRIS"
      - UILayout:
          width: 30
          height: 15
          borderStyle: double

    children:
      - name: btnStart
        position: { x: 0, y: 3 }
        prefab: prefabs/ui/button.prefab.yaml
        overrides:
          components:
            - UIButton:
                text: "[ Novo Jogo ]"
                clickEvent: "menu:start"
            - UIFocusable:
                tabIndex: 1

      - name: btnQuit
        position: { x: 0, y: 5 }
        prefab: prefabs/ui/button.prefab.yaml
        overrides:
          components:
            - UIButton:
                text: "[    Sair   ]"
                clickEvent: "menu:quit"
            - UIFocusable:
                tabIndex: 2
```

### Component: layout-button.comp.yaml

```yaml
namespace: TGE.UI
using:
  - TGE.Components

name: LayoutButton
component: UILayout

properties:
  borderEnabled: false
  textColor: { r: 255, g: 255, b: 255 }
  focusColor: { r: 255, g: 255, b: 0 }
  textAlign: center
```

---

## Configuracao do Jogo (game.yaml)

```yaml
# game.yaml (na raiz do projeto)
name: Terminal Tetris
version: 1.0.0
initialScene: assets/scenes/menu.scene.yaml

settings:
  fps: 60
  pixelWidth: 2    # largura do pixel em chars do terminal (default: 2)
```

## Setup em C# (Program.cs)

```csharp
using TerminalGameEngine;
using TerminalGameEngine.Loader;
using TerminalGameEngine.System;

// Carrega configuração
var game = Game.FromConfig("game.yaml");

// Registra namespaces do jogo (para resolver tipos nos YAMLs)
TypeRegistry.AddDefaultNamespace("TerminalTetris.Entities");
TypeRegistry.AddDefaultNamespace("TerminalTetris.Tetrominoes");

// Registra Systems disponíveis para cenas YAML
SceneLoader.RegisterSystem<EventSystem>("EventSystem");
SceneLoader.RegisterSystem<RenderSystem>("RenderSystem");
SceneLoader.RegisterSystem<CollisionSystem>("CollisionSystem");

// Roda!
game.Run();
```

## Uso em C#

```csharp
// Carregar cena manualmente
var scene = SceneLoader.Load("assets/scenes/menu.scene.yaml");

// Instanciar prefab
var button = PrefabLoader.Instantiate("assets/prefabs/ui/button.prefab.yaml");

// Handlers de eventos (comportamento em C#)
events.actions.On("menu:start", () => SceneManager.Load("assets/scenes/game.scene.yaml"));
events.actions.On("menu:quit", () => Environment.Exit(0));
```

---

## Tipos de Valores

### Numeros
```yaml
x: 10          # int
x: 10.5        # float
```

### Cores (RgbColor)
```yaml
# Formato dicionario
color: { r: 255, g: 128, b: 0 }

# Formato array (em sprites)
fg: [255, 128, 0]
```

### Enums
```yaml
borderStyle: single    # BorderStyle.Single
borderStyle: double    # BorderStyle.Double
textAlign: center      # TextAlign.Center
```

### Listas
```yaml
pixels:
  - 0, 0, 0, 0
  - 1, 1, 1, 0
  - 0, 1, 0, 0
```

---

## Resumo

| Arquivo | Proposito | Exemplo |
|---------|-----------|---------|
| `.scene.yaml` | Cena completa | menu.scene.yaml |
| `.prefab.yaml` | Entity template | button.prefab.yaml |
| `.comp.yaml` | Component preset | layout-button.comp.yaml |
| `.sprite.yaml` | Sprite visual | tetromino-t.sprite.yaml |

**namespace** = onde o arquivo mora (seus types locais)
**using** = importa types de outros namespaces
**TGE** = alias para TerminalGameEngine
