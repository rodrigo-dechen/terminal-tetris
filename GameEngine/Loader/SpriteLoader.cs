using TerminalGameEngine.Renderer;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace TerminalGameEngine.Loader;

/// <summary>
/// Parseia arquivos .sprite.yaml em objetos Image.
///
/// Formato completo:
///   width: 4              # Opcional — validacao (confere contra o grid)
///   height: 4             # Opcional — validacao (confere contra o grid)
///   pixelWidth: 2         # Opcional — override de pixelWidth por sprite
///   originX: 1            # Opcional — origem X da imagem (default: 0)
///   originY: 2            # Opcional — origem Y da imagem (default: 0)
///   fg: [128, 0, 128]     # Opcional — foreground padrao pra todos os simbolos
///   bg: [0, 0, 0]         # Opcional — background padrao pra todos os simbolos
///   colors:
///     T: { char: "[]" }                              # herda fg/bg padrao
///     X: { char: "##", fg: [255, 0, 0] }             # sobrescreve fg
///     Y: { char: "()", fg: { r: 0, g: 255, b: 0 } }  # formato dicionario tambem funciona
///   sprite: |
///     . . . .
///     _ _ _ _
///     T T T .
///     . T . .
///
/// Simbolos especiais:
///   "." = transparente (null pixel — o que tiver atras aparece)
///   "_" = espaco opaco (pixel com " " — cobre o que tiver atras, usa fg/bg padrao)
///
/// Simbolos nao mapeados em colors:
///   Viram Pixel com o proprio simbolo como chars, usando fg/bg padrao.
///   Isso permite sprites simples sem bloco colors.
///
/// Cores (fg/bg) aceitam dois formatos:
///   Array:      [128, 0, 128]
///   Dicionario: { r: 128, g: 0, b: 128 }
/// </summary>
public static class SpriteLoader
{
	private static readonly RgbColor DefaultFg = new(255, 255, 255);
	private static readonly RgbColor DefaultBg = new(0, 0, 0);

	private static readonly IDeserializer Deserializer = new DeserializerBuilder()
		.WithNamingConvention(CamelCaseNamingConvention.Instance)
		.Build();

	/// <summary>
	/// Carrega um arquivo .sprite.yaml e retorna um Image.
	/// </summary>
	public static Image Load(string path)
	{
		var yaml = File.ReadAllText(path);
		var spriteFile = Deserializer.Deserialize<YamlSpriteFile>(yaml);

		return ParseSpriteFile(spriteFile);
	}

	/// <summary>
	/// Carrega um arquivo .sprite.yaml, sobrescrevendo a origin.
	/// Util quando a origin depende do contexto (ex: rotacao de peca).
	/// </summary>
	public static Image Load(string path, int originX, int originY)
	{
		var yaml = File.ReadAllText(path);
		var spriteFile = Deserializer.Deserialize<YamlSpriteFile>(yaml);

		return ParseSpriteFile(spriteFile, originX, originY);
	}

	/// <summary>
	/// Parseia dados inline do prefab YAML (formato dicionario).
	/// Usado pelo SmartFactory.ConvertValue quando o valor e um dicionario
	/// com chaves "colors" e "sprite".
	/// </summary>
	public static Image Parse(Dictionary<object, object> data)
	{
		// Extrai fg/bg padrao
		var defaultFg = data.TryGetValue("fg", out var fgObj) ? ParseRgbColor(fgObj) ?? DefaultFg : DefaultFg;
		var defaultBg = data.TryGetValue("bg", out var bgObj) ? ParseRgbColor(bgObj) ?? DefaultBg : DefaultBg;

		// Extrai colors
		var colors = new Dictionary<string, YamlSpriteColor>();
		if (data.TryGetValue("colors", out var colorsObj) && colorsObj is Dictionary<object, object> colorsDict)
		{
			foreach (var (key, value) in colorsDict)
			{
				var symbol = key.ToString() ?? "";
				if (value is Dictionary<object, object> colorData)
				{
					colors[symbol] = ParseSpriteColor(colorData);
				}
			}
		}

		// Extrai sprite text
		var spriteText = "";
		if (data.TryGetValue("sprite", out var spriteObj))
		{
			spriteText = spriteObj?.ToString() ?? "";
		}

		// Extrai width/height pra validacao
		var declaredWidth  = data.TryGetValue("width", out var w) ? Convert.ToInt32(w) : (int?)null;
		var declaredHeight = data.TryGetValue("height", out var h) ? Convert.ToInt32(h) : (int?)null;

		// Extrai origin
		var originX = data.TryGetValue("originX", out var ox) ? Convert.ToInt32(ox) : 0;
		var originY = data.TryGetValue("originY", out var oy) ? Convert.ToInt32(oy) : 0;

		return BuildImage(colors, spriteText, defaultFg, defaultBg, declaredWidth, declaredHeight, originX, originY);
	}

	/// <summary>
	/// Parseia um YamlSpriteColor a partir de um dicionario raw do YAML.
	/// </summary>
	private static YamlSpriteColor ParseSpriteColor(Dictionary<object, object> data)
	{
		var color = new YamlSpriteColor();

		if (data.TryGetValue("char", out var charObj))
			color.Char = charObj?.ToString() ?? "[]";

		if (data.TryGetValue("fg", out var fgObj))
			color.Fg = fgObj;

		if (data.TryGetValue("bg", out var bgObj))
			color.Bg = bgObj;

		return color;
	}

	/// <summary>
	/// Converte YamlSpriteFile deserializado em Image.
	/// originX/originY opcionais sobrescrevem o que estiver no YAML.
	/// </summary>
	private static Image ParseSpriteFile(YamlSpriteFile spriteFile, int? overrideOriginX = null, int? overrideOriginY = null)
	{
		var colors     = spriteFile.Colors ?? new Dictionary<string, YamlSpriteColor>();
		var spriteText = spriteFile.Sprite ?? "";
		var defaultFg  = ParseRgbColor(spriteFile.Fg) ?? DefaultFg;
		var defaultBg  = ParseRgbColor(spriteFile.Bg) ?? DefaultBg;

		var originX = overrideOriginX ?? spriteFile.OriginX ?? 0;
		var originY = overrideOriginY ?? spriteFile.OriginY ?? 0;

		return BuildImage(colors, spriteText, defaultFg, defaultBg, spriteFile.Width, spriteFile.Height, originX, originY);
	}

	/// <summary>
	/// Algoritmo central: texto do sprite + paleta de cores → Image.
	///
	/// 1. Split linhas
	/// 2. Split espacos (cada token = 1 simbolo)
	/// 3. Lookup simbolo em colors → Pixel ou null
	/// 4. Monta Image com width x height
	///
	/// Simbolos especiais:
	///   "." → null (transparente)
	///   "_" → Pixel(" ") com fg/bg padrao (espaco opaco)
	///
	/// Simbolos sem mapeamento em colors → Pixel(simbolo) com fg/bg padrao.
	/// </summary>
	public static Image BuildImage(
		Dictionary<string, YamlSpriteColor> colors,
		string spriteText,
		RgbColor defaultFg,
		RgbColor defaultBg,
		int? declaredWidth = null,
		int? declaredHeight = null,
		int originX = 0,
		int originY = 0)
	{
		// Parseia linhas do sprite (ignora linhas vazias)
		var lines = spriteText
			.Split('\n')
			.Where(line => !string.IsNullOrWhiteSpace(line))
			.ToList();

		if (lines.Count == 0)
			return new Image(originX, originY, 1, 1);

		// Parseia tokens de cada linha
		var grid = lines
			.Select(line => line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries))
			.ToList();

		var height = grid.Count;
		var width  = grid.Max(row => row.Length);

		// Validacao opcional: confere contra width/height declarados
		if (declaredWidth.HasValue && declaredWidth.Value != width)
			Console.WriteLine($"[SpriteLoader] Aviso: width declarado ({declaredWidth.Value}) difere do grid ({width})");

		if (declaredHeight.HasValue && declaredHeight.Value != height)
			Console.WriteLine($"[SpriteLoader] Aviso: height declarado ({declaredHeight.Value}) difere do grid ({height})");

		// Monta lista de pixels
		var pixels = new List<object?>();

		foreach (var row in grid)
		{
			for (int x = 0; x < width; x++)
			{
				if (x < row.Length)
				{
					var symbol = row[x];

					// "." = transparente
					if (symbol == ".")
					{
						pixels.Add(null);
					}
					// "_" = espaco opaco (cobre o que tiver atras)
					else if (symbol == "_")
					{
						pixels.Add(new Pixel(" ", defaultFg, defaultBg));
					}
					// Simbolo mapeado em colors
					else if (colors.TryGetValue(symbol, out var spriteColor))
					{
						var fg = ParseRgbColor(spriteColor.Fg) ?? defaultFg;
						var bg = ParseRgbColor(spriteColor.Bg) ?? defaultBg;

						pixels.Add(new Pixel(spriteColor.Char, fg, bg));
					}
					else
					{
						// Simbolo desconhecido — usa como char direto com fg/bg padrao
						pixels.Add(new Pixel(symbol, defaultFg, defaultBg));
					}
				}
				else
				{
					// Linha mais curta que a mais larga — preenche com null
					pixels.Add(null);
				}
			}
		}

		return new Image(originX, originY, width, height, pixels);
	}

	/// <summary>
	/// Parseia uma cor RGB de qualquer formato:
	///   - Array: [128, 0, 128]              (List de int ou List de object)
	///   - Dicionario: { r: 128, g: 0, b: 128 }  (Dictionary de object ou string)
	///   - null se o valor nao e reconhecido
	/// </summary>
	public static RgbColor? ParseRgbColor(object? value)
	{
		if (value == null) return null;

		// Formato array: [r, g, b]
		if (value is List<object> objList && objList.Count >= 3)
		{
			return new RgbColor(
				(byte)Convert.ToInt32(objList[0]),
				(byte)Convert.ToInt32(objList[1]),
				(byte)Convert.ToInt32(objList[2])
			);
		}

		if (value is List<int> intList && intList.Count >= 3)
		{
			return new RgbColor(
				(byte)intList[0],
				(byte)intList[1],
				(byte)intList[2]
			);
		}

		// Formato dicionario: { r: 128, g: 0, b: 128 }
		if (value is Dictionary<object, object> objDict)
		{
			return new RgbColor(
				(byte)Convert.ToInt32(objDict["r"]),
				(byte)Convert.ToInt32(objDict["g"]),
				(byte)Convert.ToInt32(objDict["b"])
			);
		}

		if (value is Dictionary<string, object> strDict)
		{
			return new RgbColor(
				(byte)Convert.ToInt32(strDict["r"]),
				(byte)Convert.ToInt32(strDict["g"]),
				(byte)Convert.ToInt32(strDict["b"])
			);
		}

		return null;
	}
}
