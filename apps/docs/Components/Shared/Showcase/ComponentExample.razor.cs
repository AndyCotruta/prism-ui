using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace Prism.Docs.Components.Shared.Showcase;

/// <summary>
/// Shows a rendered preview of a component with a collapsible code block.
/// Used to document individual usage examples in docs pages.
/// </summary>
public partial class ComponentExample
{
    /// <summary>
    /// Section heading displayed above the preview.
    /// Also used (kebab-cased) as the section id for anchor links and TOC.
    /// </summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Optional description paragraph shown below the title.
    /// </summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary>
    /// The Razor source code to display in the code block.
    /// </summary>
    [Parameter, EditorRequired]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// The rendered preview content (live component instances).
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private bool _showCode;

    /// <summary>
    /// Computes the kebab-case section id from the Title for anchor linking.
    /// </summary>
    private string SectionId => ToKebabCase(Title);

    private void ToggleCode()
    {
        _showCode = !_showCode;
    }

    private static string ToKebabCase(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Replace spaces and non-alphanumeric chars with hyphens, lowercase
        var kebab = Regex.Replace(input.Trim(), @"[^a-zA-Z0-9]+", "-");
        kebab = Regex.Replace(kebab, @"-+", "-").Trim('-');
        return kebab.ToLowerInvariant();
    }
}
