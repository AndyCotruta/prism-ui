using Microsoft.AspNetCore.Components;

namespace Prism.Docs.Components.Shared;

/// <summary>
/// Interactive island that demonstrates live Material You theme generation.
/// Users select a seed color and the component re-renders a PrismThemeProvider
/// with real PrismButton variants and generated palette chips.
/// </summary>
public partial class LiveThemeDemo
{
    private string SelectedColor { get; set; } = "#6750a4";

    private readonly record struct ColorPreset(string Hex, string Name);

    private static readonly ColorPreset[] _presets =
    [
        new("#6750a4", "Purple"),
        new("#ec4899", "Pink"),
        new("#14b8a6", "Teal"),
        new("#f59e0b", "Amber"),
        new("#3b82f6", "Blue"),
    ];

    private void SelectColor(string hex)
    {
        SelectedColor = hex;
    }

    private void OnCustomColorChanged(ChangeEventArgs e)
    {
        if (e.Value is string val && !string.IsNullOrWhiteSpace(val))
        {
            SelectedColor = val;
        }
    }
}
