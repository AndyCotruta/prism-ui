using System.Text.RegularExpressions;
using System.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Prism.Docs.Components.Shared.Showcase;

/// <summary>
/// Syntax-highlighted code block with copy-to-clipboard functionality.
/// Uses regex-based tokenization for Razor/HTML highlighting.
/// </summary>
public partial class CodeBlock : IAsyncDisposable
{
    /// <summary>
    /// The raw code string to display.
    /// </summary>
    [Parameter, EditorRequired]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Language for the syntax highlighting class (default "razor").
    /// </summary>
    [Parameter]
    public string Language { get; set; } = "razor";

    /// <summary>
    /// Optional filename shown in a header bar above the code.
    /// </summary>
    [Parameter]
    public string? FileName { get; set; }

    [Inject]
    public required IJSRuntime JSRuntime { get; set; }

    private bool _copied;
    private string _highlightedCode = string.Empty;
    private readonly CancellationTokenSource _cts = new();

    private string HighlightedCode => _highlightedCode;

    protected override void OnParametersSet()
    {
        _highlightedCode = Highlight(Code);
    }

    private async Task CopyToClipboard()
    {
        try
        {
            await JSRuntime.InvokeVoidAsync("navigator.clipboard.writeText", Code);
            _copied = true;
            StateHasChanged();

            await Task.Delay(2000, _cts.Token);
            _copied = false;
            StateHasChanged();
        }
        catch (OperationCanceledException) { }
        catch (JSDisconnectedException) { }
        catch
        {
            // Clipboard API may fail in non-secure contexts; silently ignore
        }
    }

    public ValueTask DisposeAsync()
    {
        _cts.Cancel();
        _cts.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Regex-based syntax highlighter for Razor/HTML code.
    /// Tokenizes the input and wraps matches in colored spans.
    /// </summary>
    private static string Highlight(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return string.Empty;

        // HTML-encode the source first to prevent XSS and entity issues
        var encoded = HttpUtility.HtmlEncode(code);

        // Order matters: comments first (greedy), then strings, then tags/directives/attributes.
        // We replace with sentinel spans that won't be re-matched.

        // 1. Razor comments: @* ... *@  (HTML-encoded: @* ... *@)
        encoded = Regex.Replace(encoded,
            @"@\*.*?\*@",
            m => $"<span class=\"text-gray-500 italic\">{m.Value}</span>",
            RegexOptions.Singleline);

        // 2. HTML/C# comments: <!-- ... --> and // ...
        encoded = Regex.Replace(encoded,
            @"(&lt;!--.*?--&gt;|//.*?$)",
            m => $"<span class=\"text-gray-500 italic\">{m.Value}</span>",
            RegexOptions.Multiline);

        // 3. String literals: "..." (HTML-encoded as &quot;...&quot;)
        encoded = Regex.Replace(encoded,
            @"&quot;(.*?)&quot;",
            m => $"<span class=\"text-green-400\">&quot;{m.Groups[1].Value}&quot;</span>");

        // 4. Razor directives: @keyword (e.g., @code, @if, @rendermode, @onclick, @bind, @using, @inherits, @page)
        encoded = Regex.Replace(encoded,
            @"@(code|if|else|for|foreach|while|switch|using|inherits|page|inject|typeparam|attribute|implements|layout|namespace|section|rendermode|onclick|onchange|bind\b[\w.-]*|ref)\b",
            m => $"<span class=\"text-purple-400\">{m.Value}</span>");

        // 5. HTML tags: <Tag, </Tag, /> and >
        encoded = Regex.Replace(encoded,
            @"(&lt;/?)([\w.]+)",
            m => $"{m.Groups[1].Value}<span class=\"text-red-400\">{m.Groups[2].Value}</span>");

        // Closing angle brackets and self-closing
        encoded = Regex.Replace(encoded,
            @"/&gt;",
            "<span class=\"text-red-400\">/&gt;</span>");

        // 6. Attribute names: word= (but not inside already-colored spans)
        encoded = Regex.Replace(encoded,
            @"(?<=\s)([\w-]+)(=)",
            m => $"<span class=\"text-sky-300\">{m.Groups[1].Value}</span>{m.Groups[2].Value}");

        return encoded;
    }
}
