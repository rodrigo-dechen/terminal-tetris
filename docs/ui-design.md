# UI Design - TerminalGameEngine

## Visao Geral

Sistema de UI usando **ECS**. Cada elemento é uma Entity com Components organizados em 3 categorias:

| Categoria | O que define | Exemplos |
|-----------|--------------|----------|
| **Estrutura** | O que o elemento É | UIButton, UICheckbox, UIWindow |
| **Layout** | Como APARECE | Borda, cor, tamanho, scroll |
| **Comportamento** | Como AGE | Focusable, Clickable, Draggable |

---

## Arquitetura

```
Entity
├── Estrutura (1 por elemento)
│   └── UIButton, UICheckbox, UIWindow, UIFieldset, etc.
│
├── Layout (aparencia)
│   └── UILayout { Border, Colors, Size, Scroll, Padding }
│
├── Comportamento (0 ou mais)
│   ├── UIFocusable (pode receber foco)
│   ├── UIClickable (pode ser clicado)
│   ├── UIDraggable (pode ser arrastado)
│   └── UICollapsible (pode recolher)
│
└── Dados (quando necessario)
    ├── UIValue<T> (valor: string, bool, int, float)
    ├── UIOptions (lista de opcoes)
    └── UIRange (min, max, step)
```

---

## Layout (UILayout)

Um unico Component que define toda a aparencia visual.

```csharp
public class UILayout : Component
{
    // === BORDA ===
    public bool BorderEnabled { get; set; } = true;
    public BorderStyle BorderStyle { get; set; } = BorderStyle.Single;
    public RgbColor BorderColor { get; set; } = new(255, 255, 255);

    // === CORES ===
    public RgbColor BackgroundColor { get; set; } = new(0, 0, 0);
    public RgbColor TextColor { get; set; } = new(255, 255, 255);
    public RgbColor FocusColor { get; set; } = new(255, 255, 0);  // Quando focado

    // === TAMANHO ===
    public int Width { get; set; } = 0;   // 0 = auto (tamanho do conteudo)
    public int Height { get; set; } = 0;  // 0 = auto
    public int Padding { get; set; } = 0;
    public int PaddingX { get; set; } = 0;  // Override horizontal
    public int PaddingY { get; set; } = 0;  // Override vertical

    // === SCROLL ===
    public bool ScrollEnabled { get; set; } = false;
    public bool ScrollHorizontal { get; set; } = false;
    public bool ScrollVertical { get; set; } = true;
    public bool ScrollbarVisible { get; set; } = true;
    public int ScrollX { get; set; } = 0;
    public int ScrollY { get; set; } = 0;

    // === TEXTO ===
    public TextAlign TextAlign { get; set; } = TextAlign.Left;
}

public enum BorderStyle
{
    None,
    Single,   // ┌─┐│└─┘
    Double,   // ╔═╗║╚═╝
    Rounded,  // ╭─╮│╰─╯
    Dashed,   // ┌╌┐╎└╌┘
    Bold,     // ┏━┓┃┗━┛
}

public enum TextAlign
{
    Left,
    Center,
    Right
}
```

### Caracteres de Borda

```
Single:   ┌ ─ ┐ │ └ ┘ ├ ┤ ┬ ┴ ┼
Double:   ╔ ═ ╗ ║ ╚ ╝ ╠ ╣ ╦ ╩ ╬
Rounded:  ╭ ─ ╮ │ ╰ ╯
Bold:     ┏ ━ ┓ ┃ ┗ ┛ ┣ ┫ ┳ ┻ ╋
Dashed:   ┌ ╌ ┐ ╎ └ ╌ ┘
```

---

## Estrutura (o que o elemento É)

### Containers

```csharp
// Janela principal
public class UIWindow : Component
{
    public string Title { get; set; }
    public bool Closeable { get; set; } = false;
    public Action OnClose { get; set; }
}

// Agrupador de elementos
public class UIFieldset : Component
{
    public string Title { get; set; }
}

// Tabela de dados
public class UITable : Component
{
    public List<string> Columns { get; set; }
    public List<List<string>> Rows { get; set; }
}
```

### Elementos Simples

```csharp
// Texto estatico
public class UILabel : Component
{
    public string Text { get; set; }
}

// Texto dinamico (pode mudar)
public class UIText : Component
{
    public Func<string> Text { get; set; }  // Funcao que retorna o texto
}

// Botao - dispara evento ao clicar
public class UIButton : Component
{
    public string Text { get; set; }
    public string ClickEvent { get; set; }  // Nome do evento a disparar
}

// Botao toggle (alterna estados)
public class UIButtonSwitch : Component
{
    public string TextOn { get; set; }
    public string TextOff { get; set; }
    public string ToggleEvent { get; set; }  // Evento disparado com valor bool
}
```

### Elementos de Input

Todos os elementos disparam eventos pelo sistema de eventos existente.
O valor atual fica em `UIValue<T>`, o evento notifica que mudou.

```csharp
// Campo de texto (uma linha)
public class UIInput : Component
{
    public string Placeholder { get; set; }
    public int MaxLength { get; set; } = 0;  // 0 = sem limite
    public string ChangeEvent { get; set; }  // Evento disparado ao mudar
}

// Campo de texto (multiplas linhas)
public class UITextarea : Component
{
    public string Placeholder { get; set; }
    public int MaxLines { get; set; } = 0;
    public string ChangeEvent { get; set; }
}

// Checkbox (marcar/desmarcar)
public class UICheckbox : Component
{
    public string Label { get; set; }
    public string ChangeEvent { get; set; }  // Evento disparado com valor em UIValue<bool>
}

// Radio (selecao unica em grupo)
public class UIRadio : Component
{
    public string Label { get; set; }
    public string Group { get; set; }  // Nome do grupo
    public string ChangeEvent { get; set; }
}

// Switch (toggle visual)
public class UISwitch : Component
{
    public string Label { get; set; }
    public string ChangeEvent { get; set; }
}

// Select (dropdown)
public class UISelect : Component
{
    public string Label { get; set; }
    public string ChangeEvent { get; set; }  // Index em UIValue<int>
}

// Slider (valor em range)
public class UISlider : Component
{
    public string Label { get; set; }
    public string ChangeEvent { get; set; }  // Valor em UIValue<float>
}

// Barra de progresso (somente leitura, sem evento)
public class UIProgressBar : Component
{
    public string Label { get; set; }
}
```

---

## Comportamento (como AGE)

Todos disparam eventos pelo sistema existente (Actions/Triggers).

```csharp
// Pode receber foco via Tab/Shift+Tab
public class UIFocusable : Component
{
    public int TabIndex { get; set; } = 0;
    public bool Focused { get; set; } = false;
    public bool Enabled { get; set; } = true;

    public string FocusEvent { get; set; }  // Evento ao ganhar foco
    public string BlurEvent { get; set; }   // Evento ao perder foco
}

// Pode ser clicado (Enter ou Mouse)
public class UIClickable : Component
{
    public string ClickEvent { get; set; }  // Evento ao clicar
    public string HoverEvent { get; set; }  // Evento ao passar mouse
}

// Pode ser arrastado (Mouse)
public class UIDraggable : Component
{
    public bool Dragging { get; set; } = false;
    public string DragEvent { get; set; }   // Evento durante arrasto
    public string DropEvent { get; set; }   // Evento ao soltar
}

// Pode recolher/expandir
public class UICollapsible : Component
{
    public bool Collapsed { get; set; } = false;
    public string ToggleEvent { get; set; }  // Evento ao expandir/recolher
}
```

---

## Dados (valores)

Armazenam valores. A notificacao de mudanca e feita via eventos (ChangeEvent no elemento).

```csharp
// Valor generico
public class UIValue<T> : Component
{
    public T Value { get; set; }
    public T DefaultValue { get; set; }

    public void Reset() => Value = DefaultValue;
}

// Lista de opcoes (para Select, Radio)
public class UIOptions : Component
{
    public List<string> Options { get; set; } = new();
    public int SelectedIndex { get; set; } = 0;

    public string Selected => Options[SelectedIndex];
}

// Range numerico (para Slider, ProgressBar)
public class UIRange : Component
{
    public float Min { get; set; } = 0;
    public float Max { get; set; } = 100;
    public float Step { get; set; } = 1;

    public float Clamp(float value) => Math.Clamp(value, Min, Max);
    public float Normalize(float value) => (value - Min) / (Max - Min);  // 0 a 1
}
```

---

## Posicionamento

### Position (ja existe no ECS)

```csharp
entity.Position.X = 10;  // Relativo ao pai
entity.Position.Y = 5;
```

### UIPosition (posicionamento dinamico)

```csharp
public class UIPosition : Component
{
    // Posicao calculada (callable)
    public Func<float> X { get; set; }
    public Func<float> Y { get; set; }

    // Origem (0 = esquerda/topo, 0.5 = centro, 1 = direita/baixo)
    public float OriginX { get; set; } = 0;
    public float OriginY { get; set; } = 0;
}
```

### Helpers (UIAlign)

```csharp
public static class UIAlign
{
    // Centralizar
    public static Func<float> CenterX(Entity parent, Entity child);
    public static Func<float> CenterY(Entity parent, Entity child);

    // Alinhar nas bordas
    public static Func<float> Left(int margin = 0);
    public static Func<float> Right(Entity parent, Entity child, int margin = 0);
    public static Func<float> Top(int margin = 0);
    public static Func<float> Bottom(Entity parent, Entity child, int margin = 0);

    // Relativo a outro elemento
    public static Func<float> Below(Entity other, int gap = 1);
    public static Func<float> Above(Entity other, int gap = 1);
    public static Func<float> RightOf(Entity other, int gap = 1);
    public static Func<float> LeftOf(Entity other, int gap = 1);

    // Auto layout
    public static void StackVertical(Entity parent, int gap = 1);
    public static void StackHorizontal(Entity parent, int gap = 1);
}
```

---

## Systems

```csharp
// Gerencia foco (Tab/Shift+Tab)
public class UIFocusSystem : ISystem { }

// Calcula posicoes dinamicas
public class UILayoutSystem : ISystem { }

// Desenha elementos de UI
public class UIRenderSystem : ISystem { }

// Processa input de texto
public class UIInputSystem : ISystem { }
```

---

## Exemplos de Uso

### Button

```csharp
var button = new Entity();
button.Position.X = 10;
button.Position.Y = 5;
button.AddComponents(
    new UIButton { Text = "[ Iniciar ]", ClickEvent = "game:start" },
    new UILayout {
        BorderEnabled = false,
        TextColor = new RgbColor(255, 255, 255),
        FocusColor = new RgbColor(255, 255, 0)
    },
    new UIFocusable { TabIndex = 1 }
);

// Registra o handler usando o sistema de eventos
events.actions.On("game:start", () => {
    SceneManager.Load<GameScene>();
});
```

### Checkbox

```csharp
var checkbox = new Entity();
checkbox.AddComponents(
    new UICheckbox { Label = "Ativar som", ChangeEvent = "settings:sound" },
    new UILayout { TextColor = new RgbColor(200, 200, 200) },
    new UIFocusable { TabIndex = 2 },
    new UIValue<bool> { Value = true }
);

// Handler recebe o valor do UIValue<bool>
events.actions.On("settings:sound", () => {
    var value = checkbox.GetComponent<UIValue<bool>>().Value;
    AudioManager.SetEnabled(value);
});

// Desenha: [x] Ativar som  ou  [ ] Ativar som
```

### Window com botoes

```csharp
public class MenuScene : Scene2D
{
    private Events events = new();

    public override void CreateEntities()
    {
        // Registra handlers
        events.actions.On("menu:new-game", () => Scene.Manager.Load<GameScene>());
        events.actions.On("menu:options", () => Scene.Manager.Load<OptionsScene>());
        events.actions.On("menu:quit", () => Environment.Exit(0));

        // Window
        var window = NewEntity();
        window.Position.X = 5;
        window.Position.Y = 2;
        window.AddComponents(
            new UIWindow { Title = "Menu Principal" },
            new UILayout {
                Width = 30,
                Height = 15,
                BorderStyle = BorderStyle.Double,
                BackgroundColor = new RgbColor(0, 0, 50),
                Padding = 1
            },
            events
        );

        // Botao Novo Jogo
        var btnStart = new Entity();
        btnStart.Position.Y = 3;
        btnStart.AddComponents(
            new UIButton { Text = "[ Novo Jogo ]", ClickEvent = "menu:new-game" },
            new UIFocusable { TabIndex = 1 },
            new UIPosition { X = UIAlign.CenterX(window, btnStart) }
        );
        window.AddEntity(btnStart);

        // Botao Opcoes
        var btnOptions = new Entity();
        btnOptions.Position.Y = 5;
        btnOptions.AddComponents(
            new UIButton { Text = "[   Opcoes  ]", ClickEvent = "menu:options" },
            new UIFocusable { TabIndex = 2 },
            new UIPosition { X = UIAlign.CenterX(window, btnOptions) }
        );
        window.AddEntity(btnOptions);

        // Botao Sair
        var btnQuit = new Entity();
        btnQuit.Position.Y = 7;
        btnQuit.AddComponents(
            new UIButton { Text = "[    Sair   ]", ClickEvent = "menu:quit" },
            new UIFocusable { TabIndex = 3 },
            new UIPosition { X = UIAlign.CenterX(window, btnQuit) }
        );
        window.AddEntity(btnQuit);
    }
}
```

### Slider

```csharp
var slider = new Entity();
slider.AddComponents(
    new UISlider { Label = "Volume:", ChangeEvent = "settings:volume" },
    new UILayout { Width = 20 },
    new UIFocusable { TabIndex = 3 },
    new UIRange { Min = 0, Max = 100, Step = 5 },
    new UIValue<float> { Value = 75 }
);

events.actions.On("settings:volume", () => {
    var volume = slider.GetComponent<UIValue<float>>().Value;
    AudioManager.SetVolume(volume / 100f);
});

// Desenha: Volume: [████████░░] 75%
```

### Fieldset com Radio

```csharp
var fieldset = new Entity();
fieldset.AddComponents(
    new UIFieldset { Title = "Dificuldade" },
    new UILayout {
        BorderStyle = BorderStyle.Single,
        Width = 20,
        Padding = 1
    },
    new UICollapsible { Collapsed = false },
    new UIOptions { Options = ["Facil", "Medio", "Dificil"], SelectedIndex = 1 }
);

// Handler para mudanca de dificuldade
events.actions.On("settings:difficulty", () => {
    var index = fieldset.GetComponent<UIOptions>().SelectedIndex;
    GameSettings.Difficulty = index;
});

// Cada radio e um filho
var options = fieldset.GetComponent<UIOptions>().Options;
for (int i = 0; i < options.Count; i++)
{
    var radio = new Entity();
    radio.Position.Y = i;
    radio.AddComponents(
        new UIRadio {
            Label = options[i],
            Group = "dificuldade",
            ChangeEvent = "settings:difficulty"
        },
        new UIFocusable { TabIndex = 10 + i }
    );
    fieldset.AddEntity(radio);
}

// Desenha:
// ┌─ Dificuldade ─┐
// │ ( ) Facil     │
// │ (•) Medio     │
// │ ( ) Dificil   │
// └───────────────┘
```

---

## Prioridade de Implementacao

### Fase 1 - Base
- [ ] UILayout (borda, cores, tamanho)
- [ ] UILabel
- [ ] UIFocusable
- [ ] UIFocusSystem
- [ ] UIRenderSystem (desenhar borda, background, texto)

### Fase 2 - Interacao
- [ ] UIButton
- [ ] UIClickable
- [ ] UIValue<T>
- [ ] UICheckbox
- [ ] UISwitch

### Fase 3 - Containers
- [ ] UIWindow
- [ ] UIFieldset
- [ ] UICollapsible

### Fase 4 - Posicionamento
- [ ] UIPosition
- [ ] UIAlign helpers
- [ ] UILayoutSystem

### Fase 5 - Input de Texto
- [ ] UIInputSystem (captura caracteres)
- [ ] UIInput
- [ ] UITextarea

### Fase 6 - Selecao
- [ ] UIOptions
- [ ] UIRadio
- [ ] UISelect
- [ ] UIRange
- [ ] UISlider

### Fase 7 - Avancado
- [ ] UIProgressBar
- [ ] UITable
- [ ] UIButtonSwitch
- [ ] UIText (dinamico)

### Fase 8 - Scroll e Mouse
- [ ] Scroll (UILayout.Scroll*)
- [ ] UIDraggable
- [ ] Mouse input integration

---

## Resumo

```
ESTRUTURA (o que É)     LAYOUT (como APARECE)    COMPORTAMENTO (como AGE)
───────────────────     ────────────────────     ────────────────────────
UIWindow                UILayout                 UIFocusable
UIFieldset                - Border*              UIClickable
UITable                   - *Color               UIDraggable
UILabel                   - Width/Height         UICollapsible
UIText                    - Padding
UIButton                  - Scroll*              DADOS (valores)
UIButtonSwitch            - TextAlign            ────────────────────────
UIInput                                          UIValue<T>
UITextarea                                       UIOptions
UICheckbox                                       UIRange
UIRadio
UISwitch
UISelect
UISlider
UIProgressBar
```
