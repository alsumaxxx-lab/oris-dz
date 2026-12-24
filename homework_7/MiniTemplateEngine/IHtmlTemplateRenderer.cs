namespace MiniTemplateEngine;

/// <summary>
/// Контракт простого HTML-шаблонизатора: подставляет значения свойств модели
/// данных в HTML-разметку, а также поддерживает условные блоки ($if/$else/$endif)
/// и повторяющиеся блоки ($foreach/$endfor), в том числе вложенные друг в друга.
/// </summary>
public interface IHtmlTemplateRenderer
{
    /// <summary>
    /// Обрабатывает шаблон, переданный строкой, подставляя значения из модели данных.
    /// </summary>
    /// <param name="htmlTemplate">HTML-разметка с конструкциями шаблонизатора.</param>
    /// <param name="dataModel">Модель данных, свойства которой используются при рендеринге.</param>
    /// <returns>Готовая HTML-строка.</returns>
    string RenderFromString(string htmlTemplate, object dataModel);

    /// <summary>
    /// Читает шаблон из файла и обрабатывает его так же, как <see cref="RenderFromString"/>.
    /// </summary>
    /// <param name="filePath">Путь к файлу с исходным шаблоном.</param>
    /// <param name="dataModel">Модель данных, свойства которой используются при рендеринге.</param>
    /// <returns>Готовая HTML-строка.</returns>
    string RenderFromFile(string filePath, object dataModel);

    /// <summary>
    /// Рендерит шаблон из файла (см. <see cref="RenderFromFile"/>) и сохраняет
    /// результат в указанный файл.
    /// </summary>
    /// <param name="inputFilePath">Путь к файлу с исходным шаблоном.</param>
    /// <param name="outputFilePath">Путь к файлу, куда будет сохранён результат.</param>
    /// <param name="dataModel">Модель данных, свойства которой используются при рендеринге.</param>
    /// <returns>Готовая HTML-строка (та же, что записана в файл).</returns>
    string RenderToFile(string inputFilePath, string outputFilePath, object dataModel);
}
