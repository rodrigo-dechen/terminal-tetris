# Terminal Tetris - Roadmap

## Visao Geral do Projeto

Este projeto tem tres objetivos:

1. **Aprender C# e programacao** - Objetivo principal. Cada feature e uma oportunidade de aprender conceitos novos
2. **TerminalGameEngine** - Uma game engine reutilizavel para jogos no terminal
3. **TerminalTetris** - Um clone de Tetris como prova de conceito

---

## Arquitetura Atual (ECS - Entity Component System)

```
Game.cs (Ponto de Entrada)
    |
    v
SceneManager
    |
    v
Scene (ex: Main)
    |
    +---> Systems (EventSystem, RenderSystem, CollisionSystem)
    |
    +---> Entities
              |
              +---> Components (Position, Sprite, Camera, Events, RigidBody)
```

### Estrutura de Pastas

```
TerminalTetris/
|
+-- GameEngine/              <- ENGINE (namespace: TerminalGameEngine, alias: TGE)
|   +-- Components/          <- Componentes do ECS
|   +-- Event/               <- Sistema de Eventos (Actions, Triggers, Layers)
|   +-- Input/               <- Entrada do usuario (Key, InputListener)
|   +-- Interfaces/          <- Contratos (IGameLoop, IGameDraw)
|   +-- Loader/              <- Carregadores YAML (Scene, Prefab, Component)
|   +-- Renderer/            <- Renderizacao (Image, Pixel)
|   +-- Scenes/              <- Cenas base (Scene2D)
|   +-- System/              <- Systems do ECS
|   +-- Entity.cs, Component.cs, Scene.cs, Game.cs, Loop.cs, Terminal.cs
|
+-- Components/              <- JOGO (namespace: TerminalTetris.Components)
|   +-- GameBase.cs          <- Logica principal do jogo
|   +-- TetrisBoard.cs       <- Board visual
|   +-- TetrominoData.cs     <- Dados da peca (tipo, cor, rotacao)
+-- Scenes/                  <- Cenas C# (temporario, futuro: so YAML)
+-- assets/                  <- Arquivos declarativos YAML
|   +-- scenes/              <- .scene.yaml
|   +-- prefabs/             <- .prefab.yaml (pecas data-driven)
|   +-- components/          <- .comp.yaml
+-- docs/                    <- Documentacao da engine
+-- GlobalUsings.cs          <- Alias: TGE = TerminalGameEngine
+-- Program.cs
```

---

## O Que Ja Esta Implementado

### Engine
- [x] Game Loop com DeltaTime e controle de FPS
- [x] Terminal (cores RGB, cursor, buffer, cross-platform)
- [x] Input Listener (SharpHook)
- [x] Sistema ECS (Entity, Component, Scene)
- [x] Sistema de Eventos completo:
  - [x] Actions (On, Once, Layer) com Play/Pause/Remove
  - [x] Triggers (Bind, Schedule, Repeat)
  - [x] Dispatcher
- [x] SceneManager
- [x] Components basicos (Position, Sprite, Camera, Events, RigidBody)
- [x] Systems (EventSystem, RenderSystem, CollisionSystem)
- [x] Renderer (Image, Pixel, pixelWidth configuravel)
- [x] Loader YAML (SceneLoader, PrefabLoader, ComponentLoader, SpriteLoader)
- [x] SmartFactory (centraliza reflection dos loaders, ConvertValue extensivel)
- [x] SpriteLoader (formato visual .sprite.yaml com paleta de cores)
- [x] TypeRegistry (resolucao de tipos com namespace/using/aliases)
- [x] Alias TGE para TerminalGameEngine
- [x] Component lifecycle: Initialized (auto-init ao entrar na Scene)
- [x] Component Active/Inactive (Systems ignoram via QueryComponents)
- [x] QueryComponents com parametro `all` para ignorar filtro Active
- [x] Deteccao de referencia circular em Entity.AddEntity()

### Tetris
- [x] Tetrominoes como YAML prefabs (T, I, O, S, Z, J, L com todas rotacoes)
- [x] TetrominoData component (tipo, cor, rotacao, nextRotation, prevRotation)
- [x] Cena Main com board visual
- [x] GameBase component (carrega prefabs, queda automatica)
- [x] Refatoracao: pastas Entities/, Tetrominoes/, Prefabs/ removidas → Components/
- [x] Prefabs dos tetrominoes atualizados pro formato visual (.sprite.yaml inline)

---

## Fase 0 - Cenas e Prefabs Declarativos (CONCLUIDA)

**Objetivo:** Carregar cenas e prefabs de arquivos YAML em vez de codigo C#.

### Dependencias
- [x] YamlDotNet (v16.3.0)

### Formato de Arquivos
- [x] `.scene.yaml` - Cenas completas
- [x] `.prefab.yaml` - Entities reutilizaveis
- [x] `.comp.yaml` - Components reutilizaveis (presets)
- [x] Suporte a `namespace` e `using` nos arquivos YAML
- [x] Alias `TGE` para `TerminalGameEngine`
- [x] Documentacao em `docs/scene-format.md`

### Assets Criados
- [x] Prefabs de tetrominoes (T, I, O, S, Z, J, L com todas rotacoes)
- [x] Prefabs de UI (button, window, label, checkbox, slider, fieldset)
- [x] Components de layout (dark, button, button-primary, window, fieldset, label, label-muted)

### Loaders
- [x] TypeRegistry - resolve tipos com namespace/using/aliases
- [x] SceneLoader - carrega .scene.yaml
- [x] PrefabLoader - carrega .prefab.yaml
- [x] ComponentLoader - carrega .comp.yaml
- [x] DynamicScene - cena criada pelo loader

### Integracao com Game
- [x] `game.yaml` - configuracao do jogo (nome, versao, fps, pixelWidth, cena inicial)
- [x] `Game.FromConfig()` - carrega config do YAML
- [x] Registro de Systems no SceneLoader
- [x] Registro de namespaces no TypeRegistry
- [x] Heranca de components (`extends` em .comp.yaml)
- [x] Arquivos YAML copiados automaticamente para output
- [x] TetrominoData component (concreto, substituiu ITetromino abstrato)
- [x] Prefabs YAML atualizados com namespace/using
- [ ] Pool de prefabs (carregar uma vez, clonar/referenciar depois)

### Performance (PLANEJADO)
```
Reflection tem overhead:
- new MyClass()              ~1x  (baseline)
- Activator.CreateInstance() ~10x (reflection)
- Clone de objeto            ~2-3x
- Trocar referencia          ~1x

Solucao: Pool de Prefabs
- Carregar todos os prefabs na inicializacao (reflection 1x)
- Durante o jogo: clonar ou trocar referencia (sem reflection)
- Rotacao: apenas trocar indice (custo zero)
```

---

## Fase 1 - Completar o Tetris MVP

**Objetivo:** Ter um Tetris minimamente jogavel.

- [x] Implementar todos os Tetrominoes (T, I, O, S, Z, J, L)
- [ ] Randomizacao de pecas (bag system ou aleatorio)
- [ ] Movimento horizontal (A/D ou setas)
- [ ] Queda automatica (velocidade configuravel)
- [ ] Queda rapida (S ou seta baixo)
- [ ] Rotacao (Space ou W)
- [ ] Deteccao de colisao com bordas
- [ ] Deteccao de colisao com pecas fixas
- [ ] Fixar peca ao colidir embaixo
- [ ] Limpar linhas completas
- [ ] Deteccao de Game Over
- [ ] Pontuacao basica

---

## Fase 2 - Polimento do Tetris

- [ ] Preview da proxima peca
- [ ] Ghost piece (sombra)
- [ ] Hold piece
- [ ] Sistema de niveis (velocidade aumenta)
- [ ] High scores (salvar em arquivo)
- [ ] Tela inicial / Menu
- [ ] Tela de Game Over
- [ ] Efeitos visuais ao limpar linhas

---

## Fase 2.5 - Sistema de UI da Engine

**Objetivo:** Criar components de UI reutilizaveis que se integram com o ECS.

### Arquitetura (DEFINIDA)
- [x] Separacao: Structure (UIButton), Layout (UILayout), Behavior (UIFocusable)
- [x] Eventos baseados em strings (clickEvent, changeEvent)
- [x] Documentacao em `docs/ui-design.md`

### Components Basicos (A IMPLEMENTAR)
- [ ] UILabel (texto simples)
- [ ] UIButton (botao focavel)
- [ ] UIWindow (container com titulo)
- [ ] UILayout (aparencia: cores, bordas, padding)
- [ ] UIFocusable (permite foco e Tab navigation)
- [ ] UIFocusManager (controla navegacao)

### Components Avancados (opcional)
- [ ] UITextInput (campo de texto)
- [ ] UICheckbox (toggle)
- [ ] UISlider (valor numerico)
- [ ] UIList (lista com selecao)

### Systems
- [ ] UIFocusSystem (processa navegacao)
- [ ] UILayoutSystem (calcula tamanhos)
- [ ] UIRenderSystem (desenha UI)

---

## Fase 3 - Separar Engine do Jogo

- [ ] Criar solution separada para TerminalGameEngine
- [ ] TerminalGameEngine como Class Library (.dll)
- [ ] Tetris referencia a engine como pacote
- [ ] Documentacao da API (ja iniciada em /docs)
- [ ] Exemplos de uso

---

## Fase 4 - Cross-Platform

- [x] Abstrair chamadas do kernel32.dll (Windows) com RuntimeInformation.IsOSPlatform
- [x] Implementar alternativas para Linux/Mac (stty para echo/icanon)
- [x] Cleanup do terminal no exit (ProcessExit + CancelKeyPress)
- [ ] Testar em diferentes terminais (Linux, macOS, WSL)

---

## Super Meta - TIDE (Terminal IDE)

**Objetivo de longo prazo:** Construir uma IDE no terminal usando a propria TerminalGameEngine.
Arquitetura de plugins permite que a mesma base vire diferentes ferramentas.

### Arquitetura

```
TIDE (Terminal IDE) — editor de codigo generico
  |
  +--- Core: Editor de texto, file explorer, tabs, terminal embutido
  +--- Plugin: LSP Client (syntax highlighting, autocomplete, erros)
  |      +--- Suporta qualquer linguagem: C#, PHP, Python, JS, etc.
  |      +--- Usa Language Server Protocol (JSON-RPC, tudo local)
  +--- Plugin: Git Integration
  +--- Plugin: Terminal Embutido
  |
  +--- Plugin Pack: TGE Editor (transforma TIDE em game editor)
         +--- Scene Viewer (preview visual de .scene.yaml)
         +--- Prefab Editor (editar sprites visualmente)
         +--- Entity Inspector (components em tempo real)
         +--- Game Runner (rodar o jogo dentro da IDE)
```

### Pre-requisitos
- [ ] Sistema de UI completo (Fase 2.5)
- [ ] UI avancada: TextInput, TextArea multi-linha, List, ScrollView, Tabs
- [ ] Layout system (split panels, resize)
- [ ] Engine separada como library (Fase 3)
- [ ] Cross-platform testado (Fase 4)
- [ ] Sistema de plugins (carregar/descarregar funcionalidades)

### TIDE MVP
- [ ] Editor de texto com cursor, selecao, copiar/colar
- [ ] LSP Client (syntax highlighting, autocomplete, erros — qualquer linguagem)
- [ ] Explorador de arquivos (tree view)
- [ ] Abas para multiplos arquivos
- [ ] Terminal embutido
- [ ] Integrar com `dotnet build` / `dotnet run`

### TGE Editor Plugin
- [ ] Preview visual de cenas YAML
- [ ] Editor de prefabs/sprites
- [ ] Inspector de entities/components
- [ ] Game runner embutido

### Potencial academico
- Arquitetura de software (ECS aplicado a UI, sistema de plugins)
- Sistemas graficos (rendering otimizado em terminal)
- HCI (interface humano-computador em ambiente textual)
- Protocolos (LSP — Language Server Protocol)
- Performance (dirty rendering, double buffer)

---

## Stack Tecnica

- **Linguagem:** C# (.NET 10.0)
- **Arquitetura:** ECS (Entity-Component-System)
- **Input:** SharpHook
- **Renderizacao:** ANSI escape codes (cores RGB, pixelWidth configuravel)
- **Dados:** YamlDotNet (cenas e prefabs em YAML)
- **IDE:** JetBrains Rider
- **Documentacao:** Markdown (README.md + /docs)

---

## Documentacao

| Arquivo | Conteudo |
|---------|----------|
| `docs/architecture.md` | Arquitetura ECS, game loop, hierarquia, component lifecycle |
| `docs/components.md` | Todos os components da engine (Position, Sprite, Camera, etc.) |
| `docs/systems.md` | Systems (EventSystem, RenderSystem, CollisionSystem) |
| `docs/events.md` | Sistema de eventos (Actions, Triggers) |
| `docs/scene-format.md` | Schema YAML para .scene, .prefab, .comp, .sprite (com namespace/using) |
| `docs/input.md` | Sistema de input (Key, KeyEvent) |
| `docs/ui-design.md` | Arquitetura do sistema de UI |

---

## Notas de Desenvolvimento

- Projeto iniciado como forma de aprender C#
- Inspirado em Tetris de terminal encontrados na internet
- Foco em arquitetura limpa e reutilizavel
- Alias `TGE` disponivel globalmente para `TerminalGameEngine`
- Reflection usada apenas na inicializacao (pool de prefabs evita overhead em runtime)
