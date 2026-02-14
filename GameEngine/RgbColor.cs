namespace TerminalGameEngine;

public readonly struct RgbColor
{
    public byte R { get; }
    public byte G { get; }
    public byte B { get; }

    public RgbColor(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }

    public RgbColor(ConsoleColor color)
    {
        (R, G, B) = color switch
        {
            ConsoleColor.Black       => ((byte)0, (byte)0, (byte)0),
            ConsoleColor.DarkBlue    => ((byte)0, (byte)0, (byte)139),
            ConsoleColor.DarkGreen   => ((byte)0, (byte)100, (byte)0),
            ConsoleColor.DarkCyan    => ((byte)0, (byte)139, (byte)139),
            ConsoleColor.DarkRed     => ((byte)139, (byte)0, (byte)0),
            ConsoleColor.DarkMagenta => ((byte)139, (byte)0, (byte)139),
            ConsoleColor.DarkYellow  => ((byte)139, (byte)139, (byte)0),
            ConsoleColor.Gray        => ((byte)190, (byte)190, (byte)190),
            ConsoleColor.DarkGray    => ((byte)105, (byte)105, (byte)105),
            ConsoleColor.Blue        => ((byte)0, (byte)0, (byte)255),
            ConsoleColor.Green       => ((byte)0, (byte)255, (byte)0),
            ConsoleColor.Cyan        => ((byte)0, (byte)255, (byte)255),
            ConsoleColor.Red         => ((byte)255, (byte)0, (byte)0),
            ConsoleColor.Magenta     => ((byte)255, (byte)0, (byte)255),
            ConsoleColor.Yellow      => ((byte)255, (byte)255, (byte)0),
            ConsoleColor.White       => ((byte)255, (byte)255, (byte)255),
            _                        => ((byte)255, (byte)255, (byte)255)
        };
    }

    public RgbColor Mix(RgbColor other, float ratio)
    {
        byte MixChannel(byte a, byte b) => (byte)(a * (1 - ratio) + b * ratio);
        return new(
            MixChannel(R, other.R),
            MixChannel(G, other.G),
            MixChannel(B, other.B)
        );
    }

    public RgbColor AdjustSaturation(float saturation)
    {
        float gray = 0.3f * R + 0.59f * G + 0.11f * B;
        byte adjust(byte c) => (byte)(gray + (c - gray) * saturation);
        return new(adjust(R), adjust(G), adjust(B));
    }

    public RgbColor AdjustBrightness(float brightness)
    {
        byte adjust(byte c) => (byte)Math.Clamp(c * brightness, 0, 255);
        return new(adjust(R), adjust(G), adjust(B));
    }

    public RgbColor AdjustHue(float degrees)
    {
        // Convert RGB to HSL
        float r = R / 255f;
        float g = G / 255f;
        float b = B / 255f;

        float max = Math.Max(r, Math.Max(g, b));
        float min = Math.Min(r, Math.Min(g, b));
        float delta = max - min;

        float h = 0f;
        float l = (max + min) / 2f;
        float s = delta == 0 ? 0 : delta / (1 - Math.Abs(2 * l - 1));

        if (delta != 0)
        {
            if (max == r)
                h = 60 * (((g - b) / delta) % 6);
            else if (max == g)
                h = 60 * (((b - r) / delta) + 2);
            else if (max == b)
                h = 60 * (((r - g) / delta) + 4);
        }

        h = (h + degrees) % 360;
        if (h < 0) h += 360;

        // Convert HSL back to RGB
        float c = (1 - Math.Abs(2 * l - 1)) * s;
        float x = c * (1 - Math.Abs((h / 60f) % 2 - 1));
        float m = l - c / 2f;

        float r1 = 0, g1 = 0, b1 = 0;

        if (h < 60)
            (r1, g1, b1) = (c, x, 0);
        else if (h < 120)
            (r1, g1, b1) = (x, c, 0);
        else if (h < 180)
            (r1, g1, b1) = (0, c, x);
        else if (h < 240)
            (r1, g1, b1) = (0, x, c);
        else if (h < 300)
            (r1, g1, b1) = (x, 0, c);
        else
            (r1, g1, b1) = (c, 0, x);

        return new(
            (byte)Math.Clamp((r1 + m) * 255, 0, 255),
            (byte)Math.Clamp((g1 + m) * 255, 0, 255),
            (byte)Math.Clamp((b1 + m) * 255, 0, 255)
        );
    }
    
    public static bool operator ==(RgbColor left, RgbColor right) =>
        left.R == right.R && left.G == right.G && left.B == right.B;

    public static bool operator !=(RgbColor left, RgbColor right) =>
        !(left == right);

    public override bool Equals(object? obj) =>
        obj is RgbColor other && this == other;

    public override int GetHashCode() =>
        HashCode.Combine(R, G, B);
}