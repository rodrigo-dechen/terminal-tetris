# Input

Sistema de captura de teclado usando SharpHook.

## Key

Enum com todas as teclas disponiveis.

```csharp
Key.A, Key.B, Key.C, ... Key.Z
Key.Num0, Key.Num1, ... Key.Num9
Key.Space, Key.Enter, Key.Escape
Key.Up, Key.Down, Key.Left, Key.Right
Key.LeftShift, Key.RightShift
Key.LeftCtrl, Key.RightCtrl
// ... etc
```

## KeyEvent

Representa um evento de tecla (tecla + estado).

```csharp
// Extensoes para criar KeyEvent:
Key.A.Down()     // Tecla A foi pressionada (1 vez por pressao)
Key.A.Up()       // Tecla A foi solta
Key.A.Pressed()  // Tecla A esta sendo segurada (a cada frame)
```

### Diferencas:

| Metodo | Quando dispara | Uso tipico |
|--------|----------------|------------|
| `.Down()` | 1x ao pressionar | Pular, atirar, rotacionar |
| `.Up()` | 1x ao soltar | Parar de carregar, soltar item |
| `.Pressed()` | Todo frame enquanto segura | Mover continuamente |

## Bind

Vincula uma tecla a um evento nomeado.

```csharp
// No seu component
events.triggers.Bind(Key.A.Down(), "MoverEsquerda");
events.triggers.Bind(Key.D.Down(), "MoverDireita");
events.triggers.Bind(Key.Space.Down(), "Pular");

// Registra o que acontece
events.actions.On("MoverEsquerda", () => position.X -= 1);
events.actions.On("MoverDireita",  () => position.X += 1);
events.actions.On("Pular",         () => velocity.Y = -10);
```

## Controle do Bind

```csharp
var bind = events.triggers.Bind(Key.A.Down(), "Acao");

bind.Pause();   // Desativa temporariamente
bind.Play();    // Reativa
bind.Remove();  // Remove permanentemente
```

## InputListener

Captura input de forma assincrona. Gerenciado internamente pelo Game.

```csharp
// Interno - voce nao precisa usar diretamente
private InputListener inputListener = new();
_ = inputListener.StartAsync();

// O EventSystem chama:
var keys = inputListener.Dispatch();
```

## Exemplo: Movimento em 4 Direcoes

```csharp
public class PlayerController : Component
{
    private Events events = new();
    private float speed = 5f;

    public override void OnCreate()
    {
        Entity?.AddComponent(events);

        // Movimento discreto (1x por tecla)
        events.actions.On("Up",    () => Entity!.Position.Y -= 1);
        events.actions.On("Down",  () => Entity!.Position.Y += 1);
        events.actions.On("Left",  () => Entity!.Position.X -= 1);
        events.actions.On("Right", () => Entity!.Position.X += 1);

        events.triggers.Bind(Key.W.Down(), "Up");
        events.triggers.Bind(Key.S.Down(), "Down");
        events.triggers.Bind(Key.A.Down(), "Left");
        events.triggers.Bind(Key.D.Down(), "Right");

        // OU movimento continuo (todo frame)
        events.triggers.Bind(Key.Up.Pressed(),    "MoveUp");
        events.triggers.Bind(Key.Down.Pressed(),  "MoveDown");
        events.triggers.Bind(Key.Left.Pressed(),  "MoveLeft");
        events.triggers.Bind(Key.Right.Pressed(), "MoveRight");

        events.actions.On("MoveUp",    () => Entity!.Position.Y -= speed * Loop.DeltaTime);
        events.actions.On("MoveDown",  () => Entity!.Position.Y += speed * Loop.DeltaTime);
        events.actions.On("MoveLeft",  () => Entity!.Position.X -= speed * Loop.DeltaTime);
        events.actions.On("MoveRight", () => Entity!.Position.X += speed * Loop.DeltaTime);
    }
}
```

## Exemplo: Menu com Selecao

```csharp
public class MenuController : Component
{
    private Events events = new();
    private int selectedOption = 0;
    private int maxOptions = 3;

    public override void OnCreate()
    {
        Entity?.AddComponent(events);

        events.actions.On("Up", () => {
            selectedOption = Math.Max(0, selectedOption - 1);
        });

        events.actions.On("Down", () => {
            selectedOption = Math.Min(maxOptions - 1, selectedOption + 1);
        });

        events.actions.On("Select", () => {
            switch (selectedOption)
            {
                case 0: StartGame(); break;
                case 1: ShowOptions(); break;
                case 2: QuitGame(); break;
            }
        });

        events.triggers.Bind(Key.Up.Down(), "Up");
        events.triggers.Bind(Key.Down.Down(), "Down");
        events.triggers.Bind(Key.Enter.Down(), "Select");
    }
}
```
