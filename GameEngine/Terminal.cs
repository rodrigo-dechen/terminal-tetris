using System.Runtime.InteropServices;
using System.Text;

namespace TerminalGameEngine;

/// <summary>
/// Terminal otimizado - usa ANSI escape codes e single write por frame.
/// </summary>
public static class Terminal
{
    private const int STD_INPUT_HANDLE = -10;
    private const uint ENABLE_ECHO_INPUT = 0x0004;
    private const uint ENABLE_LINE_INPUT = 0x0002;

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll")]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll")]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    // Buffer único para o frame inteiro
    private static readonly StringBuilder FrameBuffer = new(16384);

    // Posição atual do cursor virtual
    private static int _cursorX = 0;
    private static int _cursorY = 0;

    // Cor atual (para evitar escape codes desnecessários)
    private static RgbColor? _currentFg = null;
    private static RgbColor? _currentBg = null;

    // Log messages
    private static readonly List<string> LogMessages = new();
    private const int MaxLogMessages = 10;

    // Log file (redireciona logs pra arquivo em vez de mostrar na tela)
    private static StreamWriter? _logWriter;

    // ==========================================
    // Setup
    // ==========================================

    public static void Setup()
    {
        DisableEcho();
        DisableCursor();

        // Restaura terminal ao sair (importante no Unix — senão fica sem echo)
        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            EnableEcho();
            EnableCursor();
            Flush();
        };
        Console.CancelKeyPress += (_, _) =>
        {
            EnableEcho();
            EnableCursor();
            Flush();
        };

        try
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Habilita processamento de ANSI no Windows
            EnableVirtualTerminalProcessing();

            // Limpa tela com ANSI
            Console.Write("\x1b[2J\x1b[H");
        }
        catch (IOException) { }
    }

    private static void EnableVirtualTerminalProcessing()
    {
        // Linux/macOS suportam ANSI nativamente — nada a fazer
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

        try
        {
            var handle = GetStdHandle(-11); // STD_OUTPUT_HANDLE
            if (GetConsoleMode(handle, out uint mode))
            {
                mode |= 0x0004; // ENABLE_VIRTUAL_TERMINAL_PROCESSING
                SetConsoleMode(handle, mode);
            }
        }
        catch
        {
            // Windows Terminal moderno já suporta ANSI.
            // Se P/Invoke falhar, ANSI provavelmente funciona mesmo assim.
        }
    }

    public static void DisableEcho()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            try
            {
                var handle = GetStdHandle(STD_INPUT_HANDLE);
                if (GetConsoleMode(handle, out uint mode))
                {
                    mode &= ~ENABLE_ECHO_INPUT;
                    mode &= ~ENABLE_LINE_INPUT;
                    SetConsoleMode(handle, mode);
                }
            }
            catch { /* Fallback: echo pode continuar ativo */ }
        }
        else
        {
            RunStty("-echo -icanon");
        }
    }

    public static void EnableEcho()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            try
            {
                var handle = GetStdHandle(STD_INPUT_HANDLE);
                if (GetConsoleMode(handle, out uint mode))
                {
                    mode |= ENABLE_ECHO_INPUT;
                    mode |= ENABLE_LINE_INPUT;
                    SetConsoleMode(handle, mode);
                }
            }
            catch { /* Fallback: echo continua no estado atual */ }
        }
        else
        {
            RunStty("echo icanon");
        }
    }

    /// <summary>
    /// Executa stty no Unix (Linux/macOS) para configurar o terminal.
    /// stty é o padrão POSIX — disponível em todo Linux e macOS.
    /// </summary>
    private static void RunStty(string args)
    {
        try
        {
            var process = new global::System.Diagnostics.Process
            {
                StartInfo = new global::System.Diagnostics.ProcessStartInfo
                {
                    FileName = "/bin/stty",
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                }
            };
            process.Start();
            process.WaitForExit(1000); // 1s timeout — stty é instantâneo
        }
        catch
        {
            // stty não disponível ou falhou — degrada graciosamente
        }
    }

    public static void DisableCursor()
    {
        FrameBuffer.Append("\x1b[?25l"); // Hide cursor
    }

    public static void EnableCursor()
    {
        FrameBuffer.Append("\x1b[?25h"); // Show cursor
    }

    // ==========================================
    // Cursor positioning (virtual - só escreve no buffer)
    // ==========================================

    public static void SetCursorPosition(int x, int y)
    {
        _cursorX = x;
        _cursorY = y;
        // ANSI: ESC[{row};{col}H (1-indexed)
        FrameBuffer.Append($"\x1b[{y + 1};{x + 1}H");
    }

    public static void MoveToOrigin()
    {
        _cursorX = 0;
        _cursorY = 0;
        FrameBuffer.Append("\x1b[H"); // Home position
    }

    // ==========================================
    // Writing (acumula no buffer)
    // ==========================================

    public static void Write(string value)
    {
        FrameBuffer.Append(value);
        _cursorX += value.Length;
    }

    public static void WriteLine(string? value = null)
    {
        if (value != null)
        {
            FrameBuffer.Append(value);
        }
        _cursorY++;
        _cursorX = 0;
        FrameBuffer.Append($"\x1b[{_cursorY + 1};1H"); // Move to next line start
    }

    // ==========================================
    // Colors (ANSI RGB)
    // ==========================================

    public static void SetForegroundColor(byte r, byte g, byte b)
    {
        var newColor = new RgbColor(r, g, b);
        if (_currentFg != newColor)
        {
            _currentFg = newColor;
            FrameBuffer.Append($"\x1b[38;2;{r};{g};{b}m");
        }
    }

    public static void SetBackgroundColor(byte r, byte g, byte b)
    {
        var newColor = new RgbColor(r, g, b);
        if (_currentBg != newColor)
        {
            _currentBg = newColor;
            FrameBuffer.Append($"\x1b[48;2;{r};{g};{b}m");
        }
    }

    public static void SetForegroundColor(RgbColor color)
    {
        SetForegroundColor(color.R, color.G, color.B);
    }

    public static void SetBackgroundColor(RgbColor color)
    {
        SetBackgroundColor(color.R, color.G, color.B);
    }

    public static void SetConsoleColor(RgbColor fg, RgbColor bg)
    {
        SetForegroundColor(fg);
        SetBackgroundColor(bg);
    }

    public static void ResetColors()
    {
        _currentFg = null;
        _currentBg = null;
        FrameBuffer.Append("\x1b[0m");
    }

    // ==========================================
    // Flush - UMA chamada Console.Write() por frame
    // ==========================================

    public static void Flush()
    {
        if (FrameBuffer.Length > 0)
        {
            Console.Write(FrameBuffer.ToString());
            FrameBuffer.Clear();
        }

        // Reset color tracking para próximo frame
        _currentFg = null;
        _currentBg = null;
    }

    // ==========================================
    // Logging (debug)
    // ==========================================

    /// <summary>
    /// Redireciona logs pra um arquivo em vez de mostrar na tela.
    /// Configurável via game.yaml: settings.logFile: "debug.log"
    /// </summary>
    public static void SetLogFile(string path)
    {
        _logWriter?.Dispose();
        _logWriter = new StreamWriter(path, append: false) { AutoFlush = true };
        _logWriter.WriteLine($"[{DateTime.Now:HH:mm:ss}] Log iniciado: {path}");
    }

    /// <summary>Fecha o arquivo de log.</summary>
    public static void CloseLogFile()
    {
        _logWriter?.Dispose();
        _logWriter = null;
    }

    public static void Log(string message)
    {
        var formatted = $"[LOG] {message}";
        if (_logWriter != null)
        {
            _logWriter.WriteLine($"[{DateTime.Now:HH:mm:ss}] {formatted}");
            return;
        }
        LogMessages.Add(formatted);
        if (LogMessages.Count > MaxLogMessages)
            LogMessages.RemoveAt(0);
    }

    public static void Warning(string message)
    {
        var formatted = $"[WARN] {message}";
        if (_logWriter != null)
        {
            _logWriter.WriteLine($"[{DateTime.Now:HH:mm:ss}] {formatted}");
            return;
        }
        LogMessages.Add(formatted);
        if (LogMessages.Count > MaxLogMessages)
            LogMessages.RemoveAt(0);
    }

    public static void Error(string message)
    {
        var formatted = $"[ERROR] {message}";
        if (_logWriter != null)
        {
            _logWriter.WriteLine($"[{DateTime.Now:HH:mm:ss}] {formatted}");
            return;
        }
        LogMessages.Add(formatted);
        if (LogMessages.Count > MaxLogMessages)
            LogMessages.RemoveAt(0);
    }

    public static void Write(string label, string message, RgbColor color)
    {
        var formatted = $"[{label}] {message}";
        if (_logWriter != null)
        {
            _logWriter.WriteLine($"[{DateTime.Now:HH:mm:ss}] {formatted}");
            return;
        }
        LogMessages.Add(formatted);
        if (LogMessages.Count > MaxLogMessages)
            LogMessages.RemoveAt(0);
    }

    public static void DrawConsole()
    {
        if (LogMessages.Count == 0) return;

        try
        {
            int startY = Console.WindowHeight - LogMessages.Count - 1;
            if (startY < 0) startY = 0;

            for (int i = 0; i < LogMessages.Count; i++)
            {
                SetCursorPosition(0, startY + i);
                ResetColors();
                SetForegroundColor(150, 150, 150);

                var msg = LogMessages[i];
                if (msg.Length > Console.WindowWidth)
                    msg = msg.Substring(0, Console.WindowWidth);

                Write(msg);
            }

            ResetColors();
        }
        catch (IOException) { }
    }

    // ==========================================
    // Utilities
    // ==========================================

    public static void Clear()
    {
        FrameBuffer.Append("\x1b[2J\x1b[H");
    }

    /// <summary>
    /// Retorna estatísticas do buffer (para debug de performance)
    /// </summary>
    public static int GetBufferSize() => FrameBuffer.Length;
}
