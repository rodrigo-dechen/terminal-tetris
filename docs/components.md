# Components

Components sao a unidade basica de dados e logica no ECS.

## Component Base

Todos os components herdam de `Component`:

```csharp
public class MeuComponent : Component
{
    // Acesso automatico
    public Scene?  Scene  { get; }  // Cena atual
    public Entity? Entity { get; }  // Entidade dona

    // Estado
    public bool Initialized { get; }  // Gerenciado pela engine (read-only)
    public bool Active { get; set; }  // Default: true. Systems ignoram se false

    // Ciclo de vida
    public override void OnCreate()   { }  // Ao entrar na Scene
    public override void OnGameLoop() { }  // A cada frame (update)
    public override void OnGameDraw() { }  // A cada frame (draw)
    public override void OnDestroy()  { }  // Ao sair da Scene
}
```

### Initialized (ciclo de vida)

Gerenciado automaticamente pela engine. Garante que `OnCreate()` so e chamado quando a entity esta numa Scene:

- Component adicionado em entity **com Scene** → `OnCreate()` imediato, `Initialized = true`
- Component adicionado em entity **sem Scene** → pendente (`Initialized = false`)
- Entity entra numa Scene → todos pendentes inicializados automaticamente
- Entity sai da Scene → `OnDestroy()` chamado, `Initialized = false`

### Active (controle do dev)

Permite desabilitar um component sem removê-lo. Systems que usam `QueryComponents<T>()` ignoram automaticamente components com `Active = false`.

```csharp
sprite.Active = false;   // RenderSystem nao ve mais
sprite.Active = true;    // Volta a ser processado

// Para acessar TODOS (inclusive inativos):
scene.QueryComponents<Sprite>(all: true);
```

**Diferenca de Active vs Visible (Sprite):**
- `Active = false` → component invisivel para TODOS os Systems
- `Visible = false` → Sprite aparece no query, mas RenderSystem decide nao renderizar

## Position

**Criado automaticamente** em toda Entity. Armazena posicao X e Y.

```csharp
var entity = scene.NewEntity();

// Acesso direto
entity.Position.X = 10;
entity.Position.Y = 5;

// Ou via construtor
var entity = new Entity(10, 5);
```

**Nota**: Posicao de entidades filhas e relativa ao pai.

## Sprite

Representa a imagem visual de uma entidade.

```csharp
var pixel = new Pixel("[]", new RgbColor(255, 0, 0)); // Vermelho

var sprite = new Sprite(
    new Image(0, 0, 4, 2, [
        pixel, pixel, pixel, pixel,
        pixel, null,  null,  pixel
    ])
);

entity.AddComponent(sprite);

// Controle de visibilidade
sprite.Visible = false;  // Esconde
sprite.Visible = true;   // Mostra
```

### Sprite via YAML

O Sprite pode ser definido em YAML usando o formato visual de sprites:

```yaml
# Inline no prefab (formato visual)
- Sprite:
    image:
      fg: [128, 0, 128]
      colors:
        T: { char: "[]" }
      sprite: |
        . . . .
        T T T .
        . T . .

# Shorthand com arquivo externo
- Sprite: assets/sprites/tetromino-t.sprite.yaml
```

A propriedade `image` (singular) e um atalho write-only que seta o primeiro frame do Sprite.

### Image

Representa uma grade de pixels.

```csharp
// Image(originX, originY, width, height, pixels)
var imagem = new Image(0, 0, 4, 4, [
    pix, pix, pix, pix,
    pix, null, null, pix,  // null = transparente
    pix, null, null, pix,
    pix, pix, pix, pix
]);

// Merge de imagens
var resultado = imagemFundo.Merge(imagemFrente, offsetX, offsetY);

// Carregar de arquivo .sprite.yaml
var img = Image.FromSprite("assets/sprites/tetromino-t.sprite.yaml");
```

### Formato .sprite.yaml

Sprites podem ser definidos em arquivos `.sprite.yaml` com formato visual legivel:

```yaml
# assets/sprites/tetromino-t.sprite.yaml

width: 4              # Opcional — validacao (confere contra o grid)
height: 3             # Opcional — validacao (confere contra o grid)
pixelWidth: 2         # Opcional — override de pixelWidth por sprite
fg: [128, 0, 128]     # Opcional — foreground padrao
bg: [0, 0, 0]         # Opcional — background padrao

colors:
  T: { char: "[]" }                       # herda fg/bg padrao
  X: { char: "##", fg: [255, 0, 0] }      # sobrescreve fg
  Y: { char: "()", fg: { r: 0, g: 255, b: 0 } }  # formato dicionario

sprite: |
  . . . .
  T T T .
  . T . .
```

#### Simbolos Especiais

| Simbolo | Significado | Resultado |
|---------|-------------|-----------|
| `.` | Transparente | `null` — o que tiver atras aparece |
| `_` | Espaco opaco | Pixel com `" "` — cobre o que tiver atras |
| Letra mapeada | Cor definida em `colors` | Pixel com char e cores do mapeamento |
| Letra nao mapeada | Char direto | Pixel com a propria letra, usando fg/bg padrao |

#### Cores (fg/bg)

Aceitam dois formatos, tanto no nivel do arquivo quanto dentro de `colors`:

```yaml
# Array (compacto)
fg: [128, 0, 128]

# Dicionario (verbose)
fg: { r: 128, g: 0, b: 128 }
```

#### Heranca de Cores

Cores seguem uma hierarquia de prioridade:

1. `fg`/`bg` definido no `colors` do simbolo (mais especifico)
2. `fg`/`bg` definido no nivel do arquivo (padrao)
3. Branco (fg) / Preto (bg) (fallback da engine)

Isso permite definir a cor **uma vez** e todos os simbolos herdam:

```yaml
fg: [128, 0, 128]       # todos os simbolos usam essa cor
colors:
  T: { char: "[]" }     # herda fg do arquivo
  X: { char: "##", fg: [255, 0, 0] }  # sobrescreve com vermelho
```

#### Validacao

Se `width` e/ou `height` forem declarados, o SpriteLoader confere contra o grid real e loga um warning se nao bater. Uteis como documentacao e pra pegar erros de digitacao.

### Pixel

Representa um caractere com cor. O tamanho visual e ajustado na hora do Draw pelo pixelWidth.

```csharp
// Pixel(chars, foregroundColor, backgroundColor)
var pixel = new Pixel("[]", new RgbColor(255, 255, 0));  // Amarelo
var pixel = new Pixel("##", new RgbColor(255, 0, 0), new RgbColor(0, 0, 0));
var pixel = new Pixel("X");  // Chars = "X", ajustado pelo FitToWidth no Draw
```

### FitToWidth

O Pixel guarda os chars originais. Na hora de desenhar, `FitToWidth` ajusta ao `pixelWidth` usando repeticao ciclica:

```csharp
Pixel.FitToWidth("[]", 5);  // → "[][]["
Pixel.FitToWidth("X", 2);   // → "XX"
Pixel.FitToWidth("[]", 1);  // → "["
```

### RgbColor

Cor RGB (0-255).

```csharp
var vermelho = new RgbColor(255, 0, 0);
var verde    = new RgbColor(0, 255, 0);
var azul     = new RgbColor(0, 0, 255);

// Cores de console
var amarelo = new RgbColor(ConsoleColor.Yellow);
```

## Camera

Define a area visivel da cena. Apenas entidades dentro da camera sao renderizadas.

```csharp
var camera = new Camera();
camera.SetConfigs(
    x: 0,       // Posicao X no terminal
    y: 0,       // Posicao Y no terminal
    width: 40,  // Largura em pixels
    height: 20  // Altura em pixels
);

entity.AddComponent(camera);
```

### PixelWidth (override por camera)

Cada camera pode ter seu proprio pixelWidth. Se nao definido, usa `Game.DefaultPixelWidth` (do game.yaml):

```csharp
camera.PixelWidth = 1;  // UI com 1 char por pixel (override)
// Se nao setado → usa Game.DefaultPixelWidth (default: 2)
```

**Multiplas cameras**: Voce pode ter varias cameras para splitscreen ou minimaps. Cada uma pode ter pixelWidth diferente.

## Events

Container para o sistema de eventos (Actions + Triggers).

```csharp
private Events events = new();

public override void OnCreate()
{
    Entity?.AddComponent(events);

    // Agora pode usar
    events.actions.On("Evento", () => { });
    events.triggers.Bind(Key.A.Down(), "Evento");
}
```

Veja [events.md](events.md) para documentacao completa.

## RigidBody

Define a area de colisao (fisica) de uma entidade. Cuida APENAS da deteccao — reacoes ficam no CollisionListener ou via callback.

```csharp
// RigidBody(width, height, shape)
var body = new RigidBody(4, 4, [
    0, 1, 1, 0,
    1, 1, 1, 1,
    1, 1, 1, 1,
    0, 1, 1, 0
]);

entity.AddComponent(body);

// Valores:
// 0 = sem colisao
// 1+ = colide (pode usar para layers de colisao)
```

### Layers de Colisao (BitMask)

Usa bitmask de 16 bits para definir quais objetos colidem entre si.

```csharp
// CollidedWith = com quais layers EU colido
// CollectedIn  = em quais layers EU estou

var pecaBody = new RigidBody(4, 4, [...]);
pecaBody.CollidedWith[1] = true;  // Eu colido com layer 1
pecaBody.CollectedIn[0]  = true;  // Eu estou na layer 0

var paredeBody = new RigidBody(1, 20, [...]);
paredeBody.CollidedWith[0] = true;  // Eu colido com layer 0
paredeBody.CollectedIn[1]  = true;  // Eu estou na layer 1

// Range de layers:
body.CollectedIn[0, 3] = true;  // Estou nas layers 0, 1, 2, 3
```

### Callback de Colisao

```csharp
body.OnCollision = (other) => {
    Terminal.Log($"Colidiu com {other.Entity?.Name}");
};
```

### WouldCollide — Testar Colisao Sem Mover

```csharp
// Testa se haveria colisao caso se movesse (dx, dy)
if (body.WouldCollide(0, 1))
{
    // Haveria colisao ao descer 1 pixel
}

// Testa em posicao absoluta
if (body.WouldCollideAt(10, 20))
{
    // Haveria colisao na posicao (10, 20)
}
```

**Nota**: WouldCollide move a posicao temporariamente e restaura — nao dispara eventos.

### Deteccao em 3 Fases

O CollisionSystem testa colisao em 3 fases (do mais barato ao mais caro):

1. **LayerCollision** — bitmask de layers (O(1))
2. **IntersectCollision** — AABB (bounding box) (O(1))
3. **BodyCollision** — pixel a pixel (O(n))

## CollisionListener

Component separado do RigidBody que cuida das **reacoes** a colisoes. O RigidBody cuida da fisica, o CollisionListener cuida de disparar eventos.

```csharp
var listener = new CollisionListener();

// Adiciona regras: quando colidir com algo que bate nos filtros, dispara o evento
listener.Rules.Add(new CollisionRule("collision:floor") { Tag = "floor" });
listener.Rules.Add(new CollisionRule("collision:wall")  { Entity = "Wall" });
listener.Rules.Add(new CollisionRule("collision:pile")  { Layer = 2, Tag = "pile" });

entity.AddComponent(listener);
```

### CollisionRule — Filtros AND

Cada regra tem 4 filtros opcionais combinados com AND (todos os filtros definidos precisam bater):

```csharp
var rule = new CollisionRule("meu-evento")
{
    Layer     = 2,        // layer do CollectedIn do outro RigidBody
    Entity    = "Parede", // nome (Entity.Name) do outro
    Tag       = "solido", // tag da entity do outro (Entity.HasTag)
    Component = "Sprite"  // se o outro tem esse component (pelo nome do tipo)
};

// Se apenas Tag for definido, so testa a tag (os outros sao ignorados)
// Se Tag E Layer forem definidos, ambos precisam bater
```

### TriggerCollisions — Simular Colisao em Posicao

```csharp
// Dispara todos os eventos como se estivesse deslocado (dx, dy)
// NAO move a entidade — apenas simula e dispara os eventos correspondentes
listener.TriggerCollisions(0, 1);  // Simula colisoes ao descer 1
listener.TriggerCollisions(-1, 0); // Simula colisoes ao ir pra esquerda
```

**Diferenca de WouldCollide vs TriggerCollisions:**
- `WouldCollide` retorna `bool` — so pergunta "colidiria?"
- `TriggerCollisions` retorna `void` — executa as regras e dispara eventos

### Fluxo Automatico

O CollisionSystem chama `CollisionListener.OnCollisionWith()` automaticamente para cada colisao detectada. Nao precisa chamar manualmente — so configure as regras.
