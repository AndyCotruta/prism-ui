using Microsoft.AspNetCore.Components;

namespace Prism.Docs.Components.Shared.Showcase;

/// <summary>
/// Interactive playground with a live preview, prop control UI, and live-updating code output.
/// The page provides the Preview, Controls, and Code — this component provides the layout.
/// </summary>
public partial class ComponentPlayground
{
    /// <summary>
    /// The live component render area.
    /// </summary>
    [Parameter, EditorRequired]
    public RenderFragment? Preview { get; set; }

    /// <summary>
    /// Prop control UI provided by the page (toggle chips, dropdowns, etc.).
    /// </summary>
    [Parameter]
    public RenderFragment? Controls { get; set; }

    /// <summary>
    /// The current code snippet, updated by the page when props change.
    /// </summary>
    [Parameter]
    public string Code { get; set; } = string.Empty;
}
