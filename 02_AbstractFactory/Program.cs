using System.Text;
using CinemaRental;

Console.OutputEncoding = Encoding.UTF8;

var cinema = new CinemaService();

Console.WriteLine("Каталог: " + string.Join(", ", MovieCatalog.All.Select(m => $"«{m.Title}»")));
Console.WriteLine();

FilmOrder order = cinema.Order("Матрица", Language.Russian);
Console.WriteLine("1. Заказ на русском языке:");
Console.WriteLine("   " + order);

order.ChangeAudioLanguage(Language.English);
Console.WriteLine("2. Сменили язык ЗВУКА на английский (субтитры сменились автоматически):");
Console.WriteLine("   " + order);

order.ChangeSubtitlesLanguage(Language.German);
Console.WriteLine("3. Сменили язык СУБТИТРОВ на немецкий (звук сменился автоматически):");
Console.WriteLine("   " + order);

Console.WriteLine();
Console.WriteLine("Проверка инварианта «язык звука == язык субтитров»: " +
                  (order.AudioTrack.Language == order.Subtitles.Language ? "выполняется" : "НАРУШЕН"));

try
{
    cinema.Order("Несуществующий фильм", Language.English);
}
catch (ArgumentException ex)
{
    Console.WriteLine();
    Console.WriteLine("Ошибка заказа: " + ex.Message);
}
