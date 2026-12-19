using System.Text;
using ArticleConverter;

Console.OutputEncoding = Encoding.UTF8;

// Использование:  dotnet run -- input.txt [output.json]
// Без аргументов создаются и конвертируются два примера: с верным и с неверным хешем.
if (args.Length >= 1)
{
    string output = args.Length >= 2 ? args[1] : Path.ChangeExtension(args[0], ".json");
    return ConvertFile(args[0], output) ? 0 : 1;
}

Directory.CreateDirectory("samples");
string article = """
    Паттерны проектирования в разработке ПО
    """;
const string body = """
    Порождающие паттерны абстрагируют процесс создания объектов.
    Они делают систему независимой от способа создания, композиции и представления объектов.
    Паттерн Builder позволяет пошагово создавать сложные объекты.
    """;

string valid = $"""
    Заголовок: {article}
    Авторы: Иванов И. И.; Петров П. П.
    Текст:
    {body}
    Хеш: {ArticleHasher.Compute(body)}
    """;
string invalid = valid.Replace("Builder", "Builder (изменено)"); // текст изменён, хеш остался старым

File.WriteAllText("samples/article_valid.txt", valid, Encoding.UTF8);
File.WriteAllText("samples/article_invalid.txt", invalid, Encoding.UTF8);

ConvertFile("samples/article_valid.txt", "samples/article_valid.json");
Console.WriteLine();
ConvertFile("samples/article_invalid.txt", "samples/article_invalid.json");
return 0;

static bool ConvertFile(string inputPath, string outputPath)
{
    Console.WriteLine($"Конвертация {inputPath} -> {outputPath}");
    try
    {
        var builder = new JsonArticleBuilder();
        var director = new TxtArticleDirector(builder);

        director.Construct(File.ReadAllText(inputPath, Encoding.UTF8));
        string json = builder.GetResult();

        File.WriteAllText(outputPath, json, new UTF8Encoding(false));
        Console.WriteLine("Хеш-код корректен, файл сохранён:");
        Console.WriteLine(json);
        return true;
    }
    catch (InvalidHashException ex)
    {
        Console.WriteLine($"ОШИБКА: {ex.Message}");
    }
    catch (Exception ex) when (ex is FormatException or IOException or InvalidOperationException)
    {
        Console.WriteLine($"ОШИБКА: {ex.Message}");
    }
    return false;
}
