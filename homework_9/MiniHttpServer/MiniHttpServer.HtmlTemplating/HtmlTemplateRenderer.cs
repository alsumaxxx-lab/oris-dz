using System.Collections;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace MiniHttpServer.HtmlTemplating;


public sealed class HtmlTemplateRenderer : IHtmlTemplateRenderer
{
    
    
    private static readonly Regex TokenPattern = new(
        @"\$if\b\s*\(\s*(?<ifCond>[^)]+?)\s*\)" +
        
        
        @"|\$else" +
        @"|\$endif" +
        @"|\$foreach\b\s*\(\s*var\s+(?<item>\w+)\s+in\s+(?<coll>[\w.]+)\s*\)" +
        @"|\$endfor" +
        @"|\$\{(?<expr>[^}]+)\}",
        RegexOptions.Compiled);

    public string RenderFromString(string htmlTemplate, object dataModel)
    {
        ArgumentNullException.ThrowIfNull(htmlTemplate);
        ArgumentNullException.ThrowIfNull(dataModel);

        int pos = 0;
        string result = RenderSegment(htmlTemplate, ref pos, dataModel, new Dictionary<string, object?>());

        if (pos < htmlTemplate.Length)
        {
            string stray = TokenPattern.Match(htmlTemplate, pos).Value;
            throw new TemplateParseException($"В шаблоне встречена конструкция \"{stray}\" без соответствующего открывающего тега.");
        }

        return result;
    }

    public string RenderFromFile(string filePath, object dataModel)
    {
        string template = File.ReadAllText(filePath);
        return RenderFromString(template, dataModel);
    }

    public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel)
    {
        string result = RenderFromFile(inputFilePath, dataModel);
        File.WriteAllText(outputFilePath, result);
        return result;
    }

    
    
    
    private static string RenderSegment(string template, ref int pos, object model, Dictionary<string, object?> aliases)
    {
        var output = new StringBuilder();

        while (pos < template.Length)
        {
            Match match = TokenPattern.Match(template, pos);

            if (!match.Success)
            {
                output.Append(template, pos, template.Length - pos);
                pos = template.Length;
                return output.ToString();
            }

            if (match.Index > pos)
                output.Append(template, pos, match.Index - pos);

            if (match.Groups["expr"].Success)
            {
                object? value = Resolve(match.Groups["expr"].Value.Trim(), model, aliases);
                output.Append(WebUtility.HtmlEncode(value?.ToString() ?? string.Empty));
                pos = match.Index + match.Length;
            }
            else if (match.Groups["ifCond"].Success)
            {
                pos = match.Index + match.Length;
                output.Append(RenderIf(match.Groups["ifCond"].Value.Trim(), template, ref pos, model, aliases));
            }
            else if (match.Groups["item"].Success)
            {
                pos = match.Index + match.Length;
                output.Append(RenderForEach(
                    match.Groups["item"].Value,
                    match.Groups["coll"].Value.Trim(),
                    template, ref pos, model, aliases));
            }
            else
            {
                
                pos = match.Index;
                return output.ToString();
            }
        }

        return output.ToString();
    }

    private static string RenderIf(string condition, string template, ref int pos, object model, Dictionary<string, object?> aliases)
    {
        
        
        int bodyStart = pos;
        int scan = pos;
        int nestedDepth = 0;
        int elseIndex = -1;
        int endIfIndex = -1;
        int endIfLength = 0;

        while (scan < template.Length)
        {
            Match token = TokenPattern.Match(template, scan);
            if (!token.Success)
                break;

            if (token.Groups["ifCond"].Success)
            {
                nestedDepth++;
            }
            else if (token.Value == "$endif")
            {
                if (nestedDepth == 0)
                {
                    endIfIndex = token.Index;
                    endIfLength = token.Length;
                    break;
                }
                nestedDepth--;
            }
            else if (token.Value == "$else" && nestedDepth == 0 && elseIndex < 0)
            {
                elseIndex = token.Index;
            }

            scan = token.Index + token.Length;
        }

        if (endIfIndex < 0)
            throw new TemplateParseException($"Не найден закрывающий $endif для $if({condition}).");

        int thenEnd = elseIndex >= 0 ? elseIndex : endIfIndex;
        string thenTemplate = template[bodyStart..thenEnd];
        string elseTemplate = elseIndex >= 0
            ? template[(elseIndex + "$else".Length)..endIfIndex]
            : "";

        
        pos = endIfIndex + endIfLength;

        bool conditionIsTrue = IsTruthy(Resolve(condition, model, aliases));
        string selectedTemplate = conditionIsTrue ? thenTemplate : elseTemplate;
        int selectedPos = 0;
        return RenderSegment(selectedTemplate, ref selectedPos, model, aliases);
    }

    private static string RenderForEach(
        string itemAlias, string collectionPath, string template, ref int pos, object model, Dictionary<string, object?> aliases)
    {
        
        
        
        int bodyStart = pos;
        int bodyEnd = FindMatchingEndFor(template, bodyStart);
        string body = template[bodyStart..bodyEnd];
        pos = bodyEnd;

        if (!TryConsumeKeyword(template, ref pos, "$endfor"))
            throw new TemplateParseException($"Не найден закрывающий $endfor для $foreach(var {itemAlias} in {collectionPath}).");

        object? collection = Resolve(collectionPath, model, aliases);
        if (collection == null)
            return ""; 

        if (collection is string || collection is not IEnumerable items)
            throw new TemplateParseException($"Свойство \"{collectionPath}\" не является коллекцией, по которой можно пройтись в $foreach.");

        var output = new StringBuilder();

        foreach (object? item in items)
        {
            var scopedAliases = new Dictionary<string, object?>(aliases) { [itemAlias] = item };
            int innerPos = 0;
            output.Append(RenderSegment(body, ref innerPos, model, scopedAliases));
        }

        return output.ToString();
    }

    
    
    private static int FindMatchingEndFor(string template, int start)
    {
        int depth = 0;
        int pos = start;

        while (pos < template.Length)
        {
            Match match = TokenPattern.Match(template, pos);
            if (!match.Success)
                break;

            if (match.Groups["item"].Success)
                depth++;
            else if (match.Value == "$endfor")
            {
                if (depth == 0)
                    return match.Index;
                depth--;
            }

            pos = match.Index + match.Length;
        }

        throw new TemplateParseException("Не найден закрывающий $endfor.");
    }

    private static bool TryConsumeKeyword(string template, ref int pos, string keyword)
    {
        Match match = TokenPattern.Match(template, pos);

        if (match.Success && match.Index == pos && match.Value == keyword)
        {
            pos = match.Index + match.Length;
            return true;
        }

        return false;
    }

    
    
    private static object? Resolve(string path, object rootModel, Dictionary<string, object?> aliases)
    {
        string[] segments = path.Split('.', StringSplitOptions.RemoveEmptyEntries);

        object? current;
        int start;

        if (aliases.TryGetValue(segments[0], out object? aliasValue))
        {
            current = aliasValue;
            start = 1;
        }
        else
        {
            current = rootModel;
            start = 0;
        }

        for (int i = start; i < segments.Length; i++)
        {
            if (current == null)
                return null;

            PropertyInfo? property = current.GetType().GetProperty(segments[i]);

            if (property == null)
            {
                throw new TemplateParseException(
                    $"В модели типа \"{current.GetType().Name}\" не найдено свойство \"{segments[i]}\" (выражение \"${{{path}}}\").");
            }

            current = property.GetValue(current);
        }

        return current;
    }

    private static bool IsTruthy(object? value) => value switch
    {
        null => false,
        bool flag => flag,
        string text => !string.IsNullOrEmpty(text),
        IEnumerable items => items.Cast<object?>().Any(),
        _ => true,
    };
}
