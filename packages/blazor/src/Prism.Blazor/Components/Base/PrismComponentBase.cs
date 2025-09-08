using Microsoft.AspNetCore.Components;

namespace Prism.Blazor.Components.Base;

/// <summary>
/// Base class for all Prism components providing common functionality,
/// consistent parameter handling, and CSS class building utilities.
/// </summary>
public abstract class PrismComponentBase : ComponentBase
{
    /// <summary>
    /// Additional CSS classes to apply to the component.
    /// </summary>
    [Parameter] public string CssClass { get; set; } = string.Empty;

    /// <summary>
    /// Whether the component is disabled.
    /// </summary>
    [Parameter] public bool Disabled { get; set; } = false;

    /// <summary>
    /// Additional HTML attributes to apply to the component.
    /// </summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>
    /// Builds the final CSS class string combining component classes, user classes, and conditional classes.
    /// </summary>
    /// <param name="componentClasses">Base CSS classes for the component</param>
    /// <param name="conditionalClasses">Additional classes based on component state</param>
    /// <returns>Final CSS class string</returns>
    protected string BuildCssClass(string componentClasses, params string[] conditionalClasses)
    {
        var classes = new List<string> { componentClasses };

        // Add conditional classes (filter out null/empty)
        classes.AddRange(conditionalClasses.Where(c => !string.IsNullOrWhiteSpace(c)));

        // Add user-provided CSS class
        if (!string.IsNullOrWhiteSpace(CssClass))
        {
            classes.Add(CssClass);
        }

        return string.Join(" ", classes);
    }

    /// <summary>
    /// Combines additional attributes with component-specific attributes.
    /// </summary>
    /// <param name="componentAttributes">Component-specific attributes</param>
    /// <returns>Combined attributes dictionary</returns>
    protected Dictionary<string, object> BuildAttributes(Dictionary<string, object>? componentAttributes = null)
    {
        var attributes = new Dictionary<string, object>();

        // Add component-specific attributes first
        if (componentAttributes != null)
        {
            foreach (var attr in componentAttributes)
            {
                attributes[attr.Key] = attr.Value;
            }
        }

        // Add additional attributes (user-provided attributes override component defaults)
        if (AdditionalAttributes != null)
        {
            foreach (var attr in AdditionalAttributes)
            {
                attributes[attr.Key] = attr.Value;
            }
        }

        return attributes;
    }

    /// <summary>
    /// Gets the component's unique identifier for accessibility and JavaScript interop.
    /// </summary>
    protected string ComponentId { get; } = $"prism-{Guid.NewGuid():N}";
}