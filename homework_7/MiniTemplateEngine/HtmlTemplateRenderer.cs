using System.Collections;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace MiniTemplateEngine;

/// <inheritdoc cref="IHtmlTemplateRenderer"/>
public sealed class HtmlTemplateRenderer : IHtmlTemplateRenderer
{
    public string RenderFromString(string htmlTemplate, object dataModel)
    {
        ArgumentNullException.ThrowIfNull(htmlTemplate);
        ArgumentNullException.ThrowIfNull(dataModel);

        List<Node> nodes = Parse(htmlTemplate);

        var output = new StringBuilder();
        RenderNodes(nodes, new Scope(dataModel), output);

        return output.ToString();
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
    

    private abstract record Node;
    private sealed record TextNode(string Text) : Node;
    private sealed record ExpressionNode(string Path) : Node;
    private sealed record IfNode(string ConditionPath, List<Node> Then, List<Node> Else) : Node;
    private sealed record ForEachNode(string ItemAlias, string CollectionPath, List<Node> Body) : Node;


    private enum TokenKind { Text, Expression, IfOpen, Else, EndIf, ForEachOpen, EndFor }

    private sealed record Token(TokenKind Kind, string? Text = null, string? Path = null, string? Alias = null);

    private static readonly Regex TokenPattern = new(
        @"\$if\b\s*\(\s*(?<ifCond>[^)]+?)\s*\)" +
        @"|\$else\b" +
        @"|\$endif\b" +
        @"|\$foreach\b\s*\(\s*var\s+(?<item>\w+)\s+in\s+(?<coll>[\w.]+)\s*\)" +
        @"|\$endfor\b" +
        @"|\$\{(?<expr>[^}]+)\}",
        RegexOptions.Compiled);

    private static List<Node> Parse(string template)
    {
        List<Token> tokens = Tokenize(template);

        int cursor = 0;
        List<Node> nodes = ParseBlock(tokens, ref cursor);

        if (cursor < tokens.Count)
        {
            throw new TemplateParseException(
                $"В шаблоне встречена конструкция \"{tokens[cursor].Kind}\" без соответствующего открывающего тега.");
        }

        return nodes;
    }

    private static List<Token> Tokenize(string template)
    {
        var tokens = new List<Token>();
        int lastEnd = 0;

        foreach (Match match in TokenPattern.Matches(template))
        {
            if (match.Index > lastEnd)
                tokens.Add(new Token(TokenKind.Text, Text: template[lastEnd..match.Index]));

            if (match.Groups["expr"].Success)
                tokens.Add(new Token(TokenKind.Expression, Path: match.Groups["expr"].Value.Trim()));
            else if (match.Groups["ifCond"].Success)
                tokens.Add(new Token(TokenKind.IfOpen, Path: match.Groups["ifCond"].Value.Trim()));
            else if (match.Groups["item"].Success)
                tokens.Add(new Token(TokenKind.ForEachOpen, Path: match.Groups["coll"].Value.Trim(), Alias: match.Groups["item"].Value));
            else if (match.Value.StartsWith("$endfor"))
                tokens.Add(new Token(TokenKind.EndFor));
            else if (match.Value.StartsWith("$endif"))
                tokens.Add(new Token(TokenKind.EndIf));
            else if (match.Value.StartsWith("$else"))
                tokens.Add(new Token(TokenKind.Else));

            lastEnd = match.Index + match.Length;
        }

        if (lastEnd < template.Length)
            tokens.Add(new Token(TokenKind.Text, Text: template[lastEnd..]));

        return tokens;
    }

    private static List<Node> ParseBlock(List<Token> tokens, ref int cursor)
    {
        var nodes = new List<Node>();

        while (cursor < tokens.Count)
        {
            Token token = tokens[cursor];

            switch (token.Kind)
            {
                case TokenKind.Text:
                    nodes.Add(new TextNode(token.Text!));
                    cursor++;
                    break;

                case TokenKind.Expression:
                    nodes.Add(new ExpressionNode(token.Path!));
                    cursor++;
                    break;

                case TokenKind.IfOpen:
                    nodes.Add(ParseIf(tokens, ref cursor));
                    break;

                case TokenKind.ForEachOpen:
                    nodes.Add(ParseForEach(tokens, ref cursor));
                    break;

                default:
                    return nodes;
            }
        }

        return nodes;
    }

    private static IfNode ParseIf(List<Token> tokens, ref int cursor)
    {
        string condition = tokens[cursor].Path!;
        cursor++;
        List<Node> thenBranch = ParseBlock(tokens, ref cursor);
        List<Node> elseBranch = new();

        if (cursor < tokens.Count && tokens[cursor].Kind == TokenKind.Else)
        {
            cursor++; // $else
            elseBranch = ParseBlock(tokens, ref cursor);
        }

        if (cursor >= tokens.Count || tokens[cursor].Kind != TokenKind.EndIf)
            throw new TemplateParseException($"Не найден закрывающий $endif для $if({condition}).");

        cursor++; // $endif
        return new IfNode(condition, thenBranch, elseBranch);
    }

    private static ForEachNode ParseForEach(List<Token> tokens, ref int cursor)
    {
        string itemAlias = tokens[cursor].Alias!;
        string collectionPath = tokens[cursor].Path!;
        cursor++; // $foreach(...)

        List<Node> body = ParseBlock(tokens, ref cursor);

        if (cursor >= tokens.Count || tokens[cursor].Kind != TokenKind.EndFor)
            throw new TemplateParseException(
                $"Не найден закрывающий $endfor для $foreach(var {itemAlias} in {collectionPath}).");

        cursor++; // $endfor
        return new ForEachNode(itemAlias, collectionPath, body);
    }
    

    private sealed class Scope
    {
        private readonly Scope? _parent;
        private readonly string? _aliasName;
        private readonly object? _aliasValue;
        private readonly object _rootModel;

        public Scope(object rootModel) => _rootModel = rootModel;

        private Scope(Scope parent, string aliasName, object? aliasValue)
        {
            _rootModel = parent._rootModel;
            _parent = parent;
            _aliasName = aliasName;
            _aliasValue = aliasValue;
        }

        public Scope WithAlias(string aliasName, object? aliasValue) => new(this, aliasName, aliasValue);
        
        public object? Resolve(string path)
        {
            string[] segments = path.Split('.', StringSplitOptions.RemoveEmptyEntries);

            object? current;
            int startIndex;

            if (TryGetAlias(segments[0], out object? aliasValue))
            {
                current = aliasValue;
                startIndex = 1;
            }
            else
            {
                current = _rootModel;
                startIndex = 0;
            }

            for (int i = startIndex; i < segments.Length; i++)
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

        private bool TryGetAlias(string name, out object? value)
        {
            for (Scope? scope = this; scope != null; scope = scope._parent)
            {
                if (scope._aliasName == name)
                {
                    value = scope._aliasValue;
                    return true;
                }
            }

            value = null;
            return false;
        }
    }


    private static void RenderNodes(List<Node> nodes, Scope scope, StringBuilder output)
    {
        foreach (Node node in nodes)
        {
            switch (node)
            {
                case TextNode text:
                    output.Append(text.Text);
                    break;

                case ExpressionNode expression:
                    object? value = scope.Resolve(expression.Path);

                    output.Append(WebUtility.HtmlEncode(value?.ToString() ?? string.Empty));
                    break;

                case IfNode ifNode:
                    bool condition = IsTruthy(scope.Resolve(ifNode.ConditionPath));
                    RenderNodes(condition ? ifNode.Then : ifNode.Else, scope, output);
                    break;

                case ForEachNode forEachNode:
                    RenderForEach(forEachNode, scope, output);
                    break;
            }
        }
    }

    private static void RenderForEach(ForEachNode node, Scope scope, StringBuilder output)
    {
        object? collection = scope.Resolve(node.CollectionPath);

        if (collection == null)
            return;
        if (collection is string || collection is not IEnumerable items)
        {
            throw new TemplateParseException(
                $"Свойство \"{node.CollectionPath}\" не является коллекцией, по которой можно пройтись в $foreach.");
        }

        foreach (object? item in items)
            RenderNodes(node.Body, scope.WithAlias(node.ItemAlias, item), output);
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


public sealed class TemplateParseException : Exception
{
    public TemplateParseException(string message) : base(message)
    {
    }
}
