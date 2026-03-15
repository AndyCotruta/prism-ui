---
name: ui-review
description: Review Prism UI components for accessibility, Material You compliance, and code quality
---

# UI Component Review

Perform a comprehensive review of Prism UI components checking accessibility, Material You compliance, and code quality.

## Arguments

Optional: specific component name (e.g., `/ui-review PrismButton`). If none given, review all components.

## Review Checklist

### 1. Material You Compliance

- [ ] All colors use Material You tokens (`bg-primary`, `text-on-primary`, etc.) — no hardcoded hex values
- [ ] Component supports both light and dark mode (inherits from PrismThemeProvider)
- [ ] Variants follow Material Design 3 specification (Elevated, Filled, Tonal, Outlined, Text where applicable)
- [ ] Elevation/shadow follows MD3 levels (`shadow-sm`, `shadow-md`, `shadow-lg`)
- [ ] Border radius follows MD3 shape system
- [ ] State layers present: hover, focus, pressed, disabled
- [ ] Typography uses Material type scale where possible

### 2. Accessibility (a11y)

- [ ] Interactive elements are focusable with keyboard
- [ ] `focus:outline` or `focus:ring` styles present on interactive elements
- [ ] Disabled state uses `opacity-50 cursor-not-allowed` AND sets HTML `disabled` attribute
- [ ] Color contrast meets WCAG 2.1 AA (on-primary on primary, on-surface on surface, etc.)
- [ ] ARIA attributes present where needed (`aria-label`, `aria-pressed` for toggles, `role` for non-semantic HTML)
- [ ] Icons have text alternatives (either visible text or `aria-label`)
- [ ] Touch targets are at least 48x48px for mobile

### 3. Component Architecture

- [ ] Inherits `PrismComponentBase`
- [ ] Uses `partial class` pattern: markup in `.razor`, logic in `.razor.cs`
- [ ] All `[Parameter]` properties have XML doc comments
- [ ] Uses `BuildCssClass()` for CSS class construction
- [ ] Uses `BuildAttributes()` for HTML attribute merging
- [ ] Switch expressions for variant/size/shape mapping are exhaustive with `_ => ""` fallback
- [ ] `CaptureUnmatchedValues` handled via base class `AdditionalAttributes`

### 4. Blazor Best Practices

- [ ] Event callbacks use `EventCallback<T>` (not Action/Func)
- [ ] JS interop uses module pattern with `IJSObjectReference`
- [ ] `IAsyncDisposable` implemented when JS interop is used
- [ ] `JSDisconnectedException` and `ObjectDisposedException` caught in DisposeAsync
- [ ] No inline styles in component markup (only Tailwind classes)
- [ ] `StateHasChanged()` called only when necessary

### 5. Naming & Consistency

- [ ] Component named `Prism{Name}` matching namespace `Prism.Blazor.Components.{Category}`
- [ ] Enums in `Prism.Blazor.Enums.{Category}` with `{Name}Variant`, `{Name}Size` pattern
- [ ] File structure: `Components/{Category}/Prism{Name}.razor` + `.razor.cs`
- [ ] Consistent with PrismButton patterns for similar features

## Process

1. Read all component files (razor, code-behind, enums)
2. Check each item on the checklist
3. Report findings grouped by severity:
   - **Critical** — breaks accessibility or theming
   - **Warning** — deviates from patterns or MD3 spec
   - **Suggestion** — improvements for consistency or polish
4. For each finding, provide the exact file path, line number, and recommended fix
