# Sistema de Eventos

O sistema de eventos e dividido em duas partes:
- **Actions**: Registra handlers que respondem a eventos
- **Triggers**: Dispara eventos (input, tempo, repeticao)

## Estrutura

```
Events (Component)
  |
  +---> actions (Actions)
  |       +---> On()       - Handler persistente
  |       +---> Once()     - Handler que executa uma vez
  |       +---> Layer()    - Handler com prioridade de desenho
  |       +---> Off()      - Remove handler
  |       +---> Dispatch() - Dispara evento programaticamente
  |
  +---> triggers (Triggers)
          +---> Bind()     - Vincula tecla a evento
          +---> Schedule() - Agenda evento para X segundos
          +---> Repeat()   - Repete evento a cada X segundos
```

## Uso Basico

```csharp
public class MeuComponent : Component
{
    private Events events = new();

    public override void OnCreate()
    {
        Entity?.AddComponent(events);

        // Registra handlers
        events.actions.On("Pular", () => {
            Position.Y -= 10;
        });

        events.actions.On("Mover", () => {
            Position.X += 5;
        });

        // Vincula teclas
        events.triggers.Bind(Key.Space.Down(), "Pular");
        events.triggers.Bind(Key.D.Down(), "Mover");
    }
}
```

## Actions

### On(eventName, handler)

Registra um handler que executa toda vez que o evento e disparado.

```csharp
var handler = events.actions.On("MoverDireita", () => {
    position.X += 1;
});

// Controle do handler
handler.Pause();  // Para de executar
handler.Play();   // Volta a executar
handler.Remove(); // Remove permanentemente
```

### Once(eventName, handler)

Registra um handler que executa **apenas uma vez** e se auto-remove.

```csharp
events.actions.Once("Iniciar", () => {
    SpawnPlayer();
});
```

### Layer(drawLayer, handler)

Registra um handler com **prioridade de desenho**. Layers menores executam primeiro.

```csharp
// Layer 0 - Fundo (desenha primeiro)
events.actions.Layer(0, () => {
    DesenhaFundo();
});

// Layer 10 - Pecas
events.actions.Layer(10, () => {
    DesenhaPecas();
});

// Layer 99 - UI (desenha por ultimo, fica na frente)
events.actions.Layer(99, () => {
    DesenhaUI();
});
```

**Importante**: Todos os handlers de Layer usam o evento interno `"GameDrawLayer"`.

### Dispatch(eventName)

Dispara um evento programaticamente — executa todos os handlers registrados, sem precisar de trigger (tecla, timer, etc).

```csharp
// Dispara o evento "Pular" imediatamente
events.actions.Dispatch("Pular");

// Usado internamente pelo CollisionListener para disparar eventos de colisao
// Tambem util para logica de jogo que precisa disparar eventos sob demanda
```

**Nota**: Dispatch executa handlers na mesma ordem que o Dispatcher — por layer crescente.

### Off(eventName, handler)

Remove um handler especifico.

```csharp
Action meuHandler = () => { ... };
events.actions.On("Evento", meuHandler);

// Depois...
events.actions.Off("Evento", meuHandler);
```

## Triggers

### Bind(keyEvent, eventName)

Vincula uma tecla a um evento.

```csharp
// Quando pressionar A
events.triggers.Bind(Key.A.Down(), "MoverEsquerda");

// Quando soltar A
events.triggers.Bind(Key.A.Up(), "PararMover");

// Enquanto segura A (a cada frame)
events.triggers.Bind(Key.A.Pressed(), "MoverContinuo");
```

### Schedule(eventName, seconds)

Agenda um evento para disparar apos X segundos. Dispara **uma vez**.

```csharp
// Dispara "GameOver" em 60 segundos
var schedule = events.triggers.Schedule("GameOver", 60.0);

// Controle
schedule.Pause();       // Pausa a contagem
schedule.Play();        // Continua a contagem
schedule.Reset();       // Reinicia o timer
schedule.Reset(30.0);   // Reinicia com novo intervalo
schedule.Remove();      // Cancela
```

### Repeat(eventName, seconds)

Repete um evento a cada X segundos.

```csharp
// Dispara "Queda" a cada 1 segundo
var repeat = events.triggers.Repeat("Queda", 1.0);

// Controle
repeat.Pause();        // Pausa
repeat.Play();         // Continua
repeat.Reset(0.5);     // Muda intervalo para 0.5s
repeat.Remove();       // Para de repetir
```

## Sistema de Layers (Detalhado)

A estrutura interna do Actions usa layers para ordenar execucao:

```csharp
// Estrutura interna:
Dictionary<string, SortedDictionary<int, List<IEventHandler>>>
//         ^ evento          ^ layer         ^ handlers

// Exemplo de como fica internamente:
{
    "MoverDireita": {
        0: [handler1, handler2]  // Layer 0 (padrao)
    },
    "GameDrawLayer": {
        0:  [desenhaFundo],      // Layer 0
        10: [desenhaPecas],      // Layer 10
        99: [desenhaUI]          // Layer 99
    }
}
```

O `SortedDictionary` garante que layers menores executam primeiro.

## Exemplo Completo: Tetris

```csharp
public class GameBase : Component
{
    private Events events = new();
    private IScheduleEvent? quedaAutomatica;
    private double velocidade = 1.0;

    public override void OnCreate()
    {
        Entity?.AddComponent(events);

        // Acoes
        events.actions.On("MoverEsquerda", () => peca.Position.X -= 1);
        events.actions.On("MoverDireita",  () => peca.Position.X += 1);
        events.actions.On("Rotacionar",    () => peca.Rotacionar());
        events.actions.On("QuedaRapida",   () => peca.Position.Y += 1);
        events.actions.On("Queda",         Queda);

        // Input
        events.triggers.Bind(Key.A.Down(), "MoverEsquerda");
        events.triggers.Bind(Key.D.Down(), "MoverDireita");
        events.triggers.Bind(Key.W.Down(), "Rotacionar");
        events.triggers.Bind(Key.S.Down(), "QuedaRapida");

        // Queda automatica a cada 1 segundo
        quedaAutomatica = events.triggers.Schedule("Queda", velocidade);
    }

    private void Queda()
    {
        peca.Position.Y += 1;

        // Reagenda a proxima queda
        quedaAutomatica = events.triggers.Schedule("Queda", velocidade);
    }
}
```
