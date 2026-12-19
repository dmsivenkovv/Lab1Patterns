using System.Text.Encodings.Web;
using System.Text.Json;

namespace ArticleConverter;

/// <summary>
/// Конкретный строитель: собирает статью в виде JSON.
/// Проверка корректности хеш-кода выполняется при получении результата.
/// </summary>
public sealed class JsonArticleBuilder : IArticleBuilder
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        // чтобы кириллица не превращалась в \uXXXX
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private string? _title;
    private List<string>? _authors;
    private string? _text;
    private string? _hash;

    public JsonArticleBuilder() => Reset();

    public void Reset()
    {
        _title = null;
        _authors = null;
        _text = null;
        _hash = null;
    }

    public void SetTitle(string title) => _title = title;
    public void SetAuthors(IEnumerable<string> authors) => _authors = authors.ToList();
    public void SetText(string text) => _text = text;
    public void SetHash(string hash) => _hash = hash;

    /// <summary>Возвращает готовый JSON-документ и сбрасывает строителя.</summary>
    /// <exception cref="InvalidHashException">Хеш в статье не совпадает с хешем текста.</exception>
    public string GetResult()
    {
        if (_title is null || _authors is null || _text is null || _hash is null)
            throw new InvalidOperationException("Статья собрана не полностью: заданы не все части.");

        string actual = ArticleHasher.Compute(_text);
        if (!string.Equals(actual, _hash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidHashException(_hash, actual);

        var document = new
        {
            title = _title,
            authors = _authors,
            text = ArticleHasher.Normalize(_text),
            hash = actual,
            hashValid = true
        };

        string json = JsonSerializer.Serialize(document, Options);
        Reset();
        return json;
    }
}
