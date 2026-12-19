namespace ArticleConverter;

/// <summary>
/// Builder: описывает шаги построения документа-статьи.
/// Конкретные строители решают, в каком формате получится результат.
/// </summary>
public interface IArticleBuilder
{
    void Reset();
    void SetTitle(string title);
    void SetAuthors(IEnumerable<string> authors);
    void SetText(string text);
    void SetHash(string hash);
}
