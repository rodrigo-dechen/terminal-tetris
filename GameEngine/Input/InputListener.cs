using SharpHook;

namespace TerminalGameEngine.Input;

public class InputListener
{
    private HashSet<KeyEvent> downKeys = new();
    private HashSet<KeyEvent> pressedKeys = new();
    private HashSet<KeyEvent> upKeys = new();

    private TaskPoolGlobalHook hook;

    public InputListener()
    {
        // cria o hook de eventos do teclado
        hook = new();
        
        // configura os efentos de registro de teclas
        hook.KeyPressed += KeyPressed;
        hook.KeyReleased += KeyReleased;
    }

    // Evento de aperto de teclas
    private void KeyPressed(object? sender, KeyboardHookEventArgs e)
    {
        var down = e.Data.KeyCode.ToGameKey().Down();
        var pressed = e.Data.KeyCode.ToGameKey().Pressed();

        // verifica se a tecla não foi pressionada anteriormente
        if (!pressedKeys.Contains(pressed)) downKeys.Add(down);
        
        // armasena que a teclar continua precionada
        pressedKeys.Add(pressed);
    }

    // evento de desaperto de tecla
    private void KeyReleased(object? sender, KeyboardHookEventArgs e)
    {
        var up = e.Data.KeyCode.ToGameKey().Up();
        var pressed = e.Data.KeyCode.ToGameKey().Pressed();

        // remove da lista de teclas pressionadas
        pressedKeys.Remove(pressed);
        upKeys.Add(up);
    }

    // inicia o listener 
    public async Task StartAsync()
    {
        await hook.RunAsync();
    }

    // retorna a lista de eventos atualmente ativo
    public List<KeyEvent> Dispatch()
    {
        // cria a lista de eventos 
        var result = new List<KeyEvent>(downKeys);
        result.AddRange(pressedKeys);
        result.AddRange(upKeys);
        
        // limpa a lista de evento
        downKeys.Clear();
        upKeys.Clear();

        return result;
    }
}