using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Prism.Blazor.Enums.Actions;

namespace Prism.Blazor.Components.Actions;

/// <summary>
/// Material You button component with comprehensive styling options.
/// </summary>
public partial class PrismButton
{
    /// <summary>
    /// The button text content.
    /// </summary>
    [Parameter] public string? Text { get; set; }

    /// <summary>
    /// Child content for the button (alternative to Text).
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Button visual style variant.
    /// </summary>
    [Parameter] public ButtonVariant Variant { get; set; } = ButtonVariant.Filled;

    /// <summary>
    /// Button size.
    /// </summary>
    [Parameter] public ButtonSize Size { get; set; } = ButtonSize.Small;

    /// <summary>
    /// Button shape.
    /// </summary>
    [Parameter] public ButtonShape Shape { get; set; } = ButtonShape.Round;

    /// <summary>
    /// Button type (default or toggle).
    /// </summary>
    [Parameter] public ButtonType Type { get; set; } = ButtonType.Default;

    /// <summary>
    /// Optional leading icon (Material Design icon name).
    /// </summary>
    [Parameter] public string? LeadingIcon { get; set; }

    /// <summary>
    /// Whether the button is in pressed state (for toggle buttons).
    /// </summary>
    [Parameter] public bool IsPressed { get; set; } = false;

    /// <summary>
    /// Click event callback.
    /// </summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>
    /// Toggle state changed callback (for toggle buttons).
    /// </summary>
    [Parameter] public EventCallback<bool> OnToggle { get; set; }

    /// <summary>
    /// HTML button type attribute.
    /// </summary>
    [Parameter] public string HtmlType { get; set; } = "button";

    private bool _isPressed;

    protected override void OnParametersSet()
    {
        _isPressed = IsPressed;
    }

    private async Task HandleClick(MouseEventArgs args)
    {
        if (Disabled) return;

        if (Type == ButtonType.Toggle)
        {
            _isPressed = !_isPressed;
            await OnToggle.InvokeAsync(_isPressed);
        }

        await OnClick.InvokeAsync(args);
    }
}
