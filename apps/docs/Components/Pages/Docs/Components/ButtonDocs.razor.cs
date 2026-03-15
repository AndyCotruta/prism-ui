using System.Text;
using Prism.Blazor.Enums.Actions;

namespace Prism.Docs.Components.Pages.Docs.Components;

public partial class ButtonDocs
{
    // ── Playground state ──────────────────────────────────────────────
    private string _playText = "Button";
    private ButtonVariant _playVariant = ButtonVariant.Filled;
    private ButtonSize _playSize = ButtonSize.Small;
    private ButtonShape _playShape = ButtonShape.Round;
    private bool _playIcon;
    private bool _playDisabled;

    // ── Toggle example state ──────────────────────────────────────────
    private bool _toggle1;
    private bool _toggle2;
    private bool _toggle3;

    // ── Playground control helpers ────────────────────────────────────
    private void SetVariant(ButtonVariant v) => _playVariant = v;
    private void SetSize(ButtonSize s) => _playSize = s;
    private void SetShape(ButtonShape sh) => _playShape = sh;
    private void ToggleIcon() => _playIcon = !_playIcon;
    private void ToggleDisabled() => _playDisabled = !_playDisabled;

    // ── Generated playground code snippet ────────────────────────────
    private string PlaygroundCode
    {
        get
        {
            var sb = new StringBuilder("<PrismButton");
            sb.Append($" Text=\"{System.Web.HttpUtility.HtmlEncode(_playText)}\"");

            if (_playVariant != ButtonVariant.Filled)
                sb.Append($"\n             Variant=\"ButtonVariant.{_playVariant}\"");

            if (_playSize != ButtonSize.Small)
                sb.Append($"\n             Size=\"ButtonSize.{_playSize}\"");

            if (_playShape != ButtonShape.Round)
                sb.Append($"\n             Shape=\"ButtonShape.{_playShape}\"");

            if (_playIcon)
                sb.Append("\n             LeadingIcon=\"favorite\"");

            if (_playDisabled)
                sb.Append("\n             Disabled=\"true\"");

            sb.Append(" />");
            return sb.ToString();
        }
    }

    // ── Static code snippets ──────────────────────────────────────────

    private static readonly string _variantsCode = string.Join("\n",
        "<PrismButton Text=\"Elevated\" Variant=\"ButtonVariant.Elevated\" />",
        "<PrismButton Text=\"Filled\"   Variant=\"ButtonVariant.Filled\" />",
        "<PrismButton Text=\"Tonal\"    Variant=\"ButtonVariant.Tonal\" />",
        "<PrismButton Text=\"Outlined\" Variant=\"ButtonVariant.Outlined\" />",
        "<PrismButton Text=\"Text\"     Variant=\"ButtonVariant.Text\" />"
    );

    private static readonly string _sizesCode = string.Join("\n",
        "<PrismButton Text=\"XS\"     Size=\"ButtonSize.ExtraSmall\" />",
        "<PrismButton Text=\"Small\"  Size=\"ButtonSize.Small\" />",
        "<PrismButton Text=\"Medium\" Size=\"ButtonSize.Medium\" />",
        "<PrismButton Text=\"Large\"  Size=\"ButtonSize.Large\" />",
        "<PrismButton Text=\"XL\"     Size=\"ButtonSize.ExtraLarge\" />"
    );

    private static readonly string _shapesCode = string.Join("\n",
        "<PrismButton Text=\"Round\"           Shape=\"ButtonShape.Round\" />",
        "<PrismButton Text=\"Square\"          Shape=\"ButtonShape.Square\" />",
        "<PrismButton Text=\"Round Outlined\"  Variant=\"ButtonVariant.Outlined\" Shape=\"ButtonShape.Round\" />",
        "<PrismButton Text=\"Square Outlined\" Variant=\"ButtonVariant.Outlined\" Shape=\"ButtonShape.Square\" />"
    );

    private static readonly string _iconsCode = string.Join("\n",
        "<PrismButton Text=\"Search\"   LeadingIcon=\"search\"   Variant=\"ButtonVariant.Filled\" />",
        "<PrismButton Text=\"Add\"      LeadingIcon=\"add\"      Variant=\"ButtonVariant.Tonal\" />",
        "<PrismButton Text=\"Favorite\" LeadingIcon=\"favorite\" Variant=\"ButtonVariant.Outlined\" />",
        "<PrismButton Text=\"Settings\" LeadingIcon=\"settings\" Variant=\"ButtonVariant.Text\" />",
        "<PrismButton Text=\"Upload\"   LeadingIcon=\"upload\"   Variant=\"ButtonVariant.Elevated\" />"
    );

    private static readonly string _toggleCode = string.Join("\n",
        "@code {",
        "    private bool _liked;",
        "    private bool _subscribed;",
        "    private bool _saved;",
        "}",
        "",
        "<PrismButton Text=\"@(_liked ? &quot;Liked&quot; : &quot;Like&quot;)\"",
        "             LeadingIcon=\"favorite\"",
        "             Type=\"ButtonType.Toggle\"",
        "             Variant=\"ButtonVariant.Outlined\"",
        "             IsPressed=\"@_liked\"",
        "             OnToggle=\"@((pressed) => _liked = pressed)\" />",
        "",
        "<PrismButton Text=\"@(_subscribed ? &quot;Subscribed&quot; : &quot;Subscribe&quot;)\"",
        "             LeadingIcon=\"@(_subscribed ? &quot;notifications_active&quot; : &quot;notifications&quot;)\"",
        "             Type=\"ButtonType.Toggle\"",
        "             Variant=\"ButtonVariant.Tonal\"",
        "             IsPressed=\"@_subscribed\"",
        "             OnToggle=\"@((pressed) => _subscribed = pressed)\" />",
        "",
        "<PrismButton Text=\"@(_saved ? &quot;Saved&quot; : &quot;Save&quot;)\"",
        "             LeadingIcon=\"bookmark\"",
        "             Type=\"ButtonType.Toggle\"",
        "             Variant=\"ButtonVariant.Filled\"",
        "             IsPressed=\"@_saved\"",
        "             OnToggle=\"@((pressed) => _saved = pressed)\" />"
    );

    private static readonly string _disabledCode = string.Join("\n",
        "<PrismButton Text=\"Elevated\" Variant=\"ButtonVariant.Elevated\" Disabled=\"true\" />",
        "<PrismButton Text=\"Filled\"   Variant=\"ButtonVariant.Filled\"   Disabled=\"true\" />",
        "<PrismButton Text=\"Tonal\"    Variant=\"ButtonVariant.Tonal\"    Disabled=\"true\" />",
        "<PrismButton Text=\"Outlined\" Variant=\"ButtonVariant.Outlined\" Disabled=\"true\" />",
        "<PrismButton Text=\"Text\"     Variant=\"ButtonVariant.Text\"     Disabled=\"true\" />"
    );
}
