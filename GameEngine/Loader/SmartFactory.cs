using TerminalGameEngine.Renderer;
using BindingFlags = global::System.Reflection.BindingFlags;

namespace TerminalGameEngine.Loader;

/// <summary>
/// Utilitario central para instanciar e configurar objetos via reflection.
/// Usado por todos os loaders (Prefab, Component, Scene) para eliminar duplicacao.
/// </summary>
public static class SmartFactory
{
	/// <summary>
	/// Aplica propriedades de um dicionario a um objeto via reflection.
	/// Tenta property (PascalCase, IgnoreCase) primeiro, depois field.
	/// </summary>
	public static void ApplyProperties(object target, Dictionary<object, object> props)
	{
		var type = target.GetType();

		foreach (var (key, value) in props)
		{
			var propName = key.ToString();
			if (propName == null) continue;

			// Tenta propriedade (PascalCase)
			var prop = type.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
			if (prop != null && prop.CanWrite)
			{
				var convertedValue = ConvertValue(value, prop.PropertyType);
				prop.SetValue(target, convertedValue);
				continue;
			}

			// Tenta campo
			var field = type.GetField(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
			if (field != null)
			{
				var convertedValue = ConvertValue(value, field.FieldType);
				field.SetValue(target, convertedValue);
			}
		}
	}

	/// <summary>
	/// Overload para dicionarios com chaves string (usado pelo ComponentLoader).
	/// </summary>
	public static void ApplyProperties(object target, Dictionary<string, object> props)
	{
		// Converte para Dictionary<object, object> e delega
		var converted = new Dictionary<object, object>();
		foreach (var (key, value) in props)
			converted[key] = value;

		ApplyProperties(target, converted);
	}

	/// <summary>
	/// Converte valor YAML para tipo C#.
	/// Ponto central de extensibilidade — novas conversoes vao aqui.
	/// </summary>
	public static object? ConvertValue(object value, Type targetType)
	{
		if (value == null) return null;

		// RgbColor — formato dicionario { r: 128, g: 0, b: 128 }
		if (targetType == typeof(RgbColor) && value is Dictionary<object, object> colorDict)
		{
			return new RgbColor(
				(byte)Convert.ToInt32(colorDict["r"]),
				(byte)Convert.ToInt32(colorDict["g"]),
				(byte)Convert.ToInt32(colorDict["b"])
			);
		}

		// RgbColor — formato array [128, 0, 128]
		if (targetType == typeof(RgbColor) && value is List<object> colorList && colorList.Count >= 3)
		{
			return new RgbColor(
				(byte)Convert.ToInt32(colorList[0]),
				(byte)Convert.ToInt32(colorList[1]),
				(byte)Convert.ToInt32(colorList[2])
			);
		}

		// Image — string (caminho para .sprite.yaml)
		if (targetType == typeof(Image) && value is string spritePath)
		{
			return SpriteLoader.Load(spritePath);
		}

		// Image — dicionario com formato visual (colors + sprite)
		if (targetType == typeof(Image) && value is Dictionary<object, object> imageDict)
		{
			return SpriteLoader.Parse(imageDict);
		}

		// Enum
		if (targetType.IsEnum && value is string enumStr)
		{
			return Enum.Parse(targetType, enumStr, ignoreCase: true);
		}

		// Tipos primitivos
		if (targetType == typeof(int))    return Convert.ToInt32(value);
		if (targetType == typeof(float))  return Convert.ToSingle(value);
		if (targetType == typeof(double)) return Convert.ToDouble(value);
		if (targetType == typeof(bool))   return Convert.ToBoolean(value);
		if (targetType == typeof(string)) return value.ToString();
		if (targetType == typeof(byte))   return (byte)Convert.ToInt32(value);

		// Fallback
		return Convert.ChangeType(value, targetType);
	}

	/// <summary>
	/// Shorthand: quando o valor de um component no YAML e uma string em vez de dicionario.
	/// Exemplo: - Sprite: assets/sprites/tetromino-t.sprite.yaml
	///
	/// Procura propriedades write-only do tipo Image no componente e carrega o sprite.
	/// </summary>
	public static void ApplyStringShorthand(object target, string value)
	{
		var type = target.GetType();

		// Se a string parece ser um caminho de sprite, procura propriedade Image
		if (value.EndsWith(".sprite.yaml", StringComparison.OrdinalIgnoreCase))
		{
			var imageProp = type.GetProperty("Image", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
			if (imageProp != null && imageProp.CanWrite)
			{
				var image = SpriteLoader.Load(value);
				imageProp.SetValue(target, image);
				return;
			}
		}

		// Fallback: tenta setar uma propriedade string generica (ex: Path, File, etc.)
		var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
		foreach (var prop in properties)
		{
			if (!prop.CanWrite) continue;
			if (prop.PropertyType != typeof(string)) continue;

			prop.SetValue(target, value);
			return;
		}
	}

}
