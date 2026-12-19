namespace ArticleConverter;

/// <summary>
/// Director: знает порядок разбора TXT-файла и последовательно вызывает шаги строителя.
/// Формат TXT:
///   Заголовок: &lt;заголовок&gt;
///   Авторы: &lt;автор 1&gt;; &lt;автор 2&gt;; ...
///   Текст:
///   &lt;произвольное число строк текста&gt;
///   Хеш: &lt;SHA-256 текста в hex&gt;
/// </summary>
public sealed class TxtArticleDirector
{
    private const string TitleKey = "Заголовок:";
    private const string AuthorsKey = "Авторы:";
    private const string TextKey = "Текст:";
    private const string HashKey = "Хеш:";

    private readonly IArticleBuilder _builder;

    public TxtArticleDirector(IArticleBuilder builder) => _builder = builder;

    public void Construct(string txtContent)
    {
        string[] lines = txtContent.Replace("\r\n", "\n").Split('\n');

        // убираем пустые строки в конце файла
        int last = lines.Length - 1;
        while (last >= 0 && string.IsNullOrWhiteSpace(lines[last])) last--;
        if (last < 3)
            throw new FormatException("Файл слишком короткий: ожидаются заголовок, авторы, текст и хеш.");

        string title = ReadValue(lines[0], TitleKey);
        string[] authors = ReadValue(lines[1], AuthorsKey)
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (authors.Length == 0)
            throw new FormatException("Не указан ни один автор.");

        if (lines[2].Trim() != TextKey)
            throw new FormatException($"Третья строка должна быть '{TextKey}'.");

        string hash = ReadValue(lines[last], HashKey);
        string text = string.Join('\n', lines[3..last]);

        _builder.Reset();
        _builder.SetTitle(title);
        _builder.SetAuthors(authors);
        _builder.SetText(text);
        _builder.SetHash(hash);
    }

    private static string ReadValue(string line, string key)
    {
        if (!line.StartsWith(key, StringComparison.Ordinal))
            throw new FormatException($"Ожидалась строка, начинающаяся с '{key}', но найдено: '{line}'.");
        return line[key.Length..].Trim();
    }
}
