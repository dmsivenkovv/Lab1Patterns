using System.Security.Cryptography;
using System.Text;

namespace ArticleConverter;

/// <summary>
/// Вычисление хеш-кода текста статьи: SHA-256 от UTF-8 байт нормализованного текста,
/// результат — hex-строка в нижнем регистре.
/// </summary>
public static class ArticleHasher
{
    /// <summary>Единый перевод строк (\n) и обрезка пробелов по краям,
    /// чтобы хеш не зависел от ОС (CRLF/LF) и "хвостовых" переводов строк.</summary>
    public static string Normalize(string text) => text.Replace("\r\n", "\n").Trim();

    public static string Compute(string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(Normalize(text));
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }
}
