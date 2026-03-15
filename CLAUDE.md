# Prism UI Design System

A cross-framework design system built with Material You principles and Tailwind CSS.
Version: 0.0.1-alpha.1 | License: MIT | Author: Andy-Aristide Cotruta

## Quick Reference

```bash
# Build
npm run build              # Build tokens + blazor
dotnet build               # Build .NET projects only

# Test
dotnet test                # Run all tests (xUnit)

# Run demos
npm run dev:blazor-server  # Blazor Server demo (hot reload)
npm run dev:blazor-wasm    # Blazor WASM demo

# Tailwind (rebuild CSS)
npx @tailwindcss/cli -i packages/blazor/src/Prism.Blazor/wwwroot/css/tailwind/input.css -o packages/blazor/src/Prism.Blazor/wwwroot/css/tailwind/output.css
```

## Project Structure

```
prism-ui/                          # npm workspaces monorepo
├── packages/
│   ├── blazor/                    # ACTIVE - .NET 8 Razor component library
│   │   ├── src/Prism.Blazor/
│   │   │   ├── Components/
│   │   │   │   ├── Base/          # PrismComponentBase (all components inherit this)
│   │   │   │   ├── Actions/       # PrismButton (done)
│   │   │   │   ├── Theme/         # PrismThemeProvider (done)
│   │   │   │   ├── Data/          # Data display (planned)
│   │   │   │   ├── Feedback/      # Snackbars, dialogs (planned)
│   │   │   │   ├── Forms/         # Inputs, selects (planned)
│   │   │   │   ├── Layout/        # Grids, cards (planned)
│   │   │   │   └── Navigation/    # Tabs, nav bars (planned)
│   │   │   ├── Enums/             # Enum definitions per category
│   │   │   └── wwwroot/           # Static assets (CSS, JS)
│   │   └── tests/Prism.Blazor.Tests/
│   ├── react/                     # Planned
│   ├── vue/                       # Planned
│   ├── tokens/                    # Planned - shared design tokens
│   └── shared/                    # Planned - shared utilities
├── apps/
│   ├── blazor-demo-server/        # Working demo app (Blazor Server)
│   └── blazor-demo-wasm/          # Minimal demo (Blazor WASM)
├── Prism.sln                      # .NET solution file
├── Directory.Build.props           # Shared .NET build properties
└── package.json                   # npm workspaces root
```

## Architecture Decisions

### Theming Pipeline
Seed color → `@material/material-color-utilities` → CSS variables → Tailwind utilities.
A single hex color generates the full Material You palette at runtime via JS interop.

### Component Pattern
All Blazor components follow this structure:
1. **Inherit** `PrismComponentBase` (provides CssClass, Disabled, AdditionalAttributes, ComponentId)
2. **Razor file** (`.razor`) — markup + private helper methods in `@code` block
3. **Code-behind** (`.razor.cs`) — parameters, event callbacks, public logic
4. **Enums** in `Enums/{Category}/` — variant, size, shape, type enums

### Styling Strategy
- Tailwind utility classes for all component styling (no CSS modules, no scoped CSS)
- Material You color tokens via CSS variables (`--color-primary`, `--color-on-primary`, etc.)
- Tailwind `@theme` directive maps CSS variables to utility classes (`bg-primary`, `text-on-primary`)
- Size/spacing uses explicit pixel values in brackets: `px-[16px]`, `h-[40px]`
- Material Symbols Outlined for icons (loaded per-icon via Google Fonts CDN)

### Naming Conventions
- Components: `Prism{Name}` (e.g., `PrismButton`, `PrismThemeProvider`)
- Enums: `{Name}Variant`, `{Name}Size`, `{Name}Shape`, `{Name}Type`
- CSS variables: `--color-{material-token}` (kebab-case)
- JS modules: kebab-case (e.g., `theme-generator.js`, `ripple.js`)
- Namespaces: `Prism.Blazor.Components.{Category}`, `Prism.Blazor.Enums.{Category}`

## Coding Standards

### C# / Blazor
- .NET 8, nullable enabled, implicit usings
- XML doc comments on all public members (parameters, methods, classes)
- Use `partial class` pattern: markup in `.razor`, logic in `.razor.cs`
- All Parameters must have `[Parameter]` attribute with XML summary
- Event callbacks: `EventCallback<T>` (not Action/Func)
- JS interop: import modules via `IJSRuntime.InvokeAsync<IJSObjectReference>("import", ...)`
- Dispose pattern: implement `IAsyncDisposable`, handle `JSDisconnectedException`

### Tailwind / CSS
- Component classes built via `BuildCssClass()` from base class
- Variant/size/shape selection via C# switch expressions returning Tailwind class strings
- Never use inline styles in components (only in demo apps when prototyping)
- Icon sizes use custom classes: `icon-20`, `icon-24`, `icon-32`, `icon-40`, `icon-48`

### JavaScript
- ES modules only (export/import)
- Import external packages from `esm.sh` CDN
- Functions return success booleans for Blazor interop
- Console logging with emoji prefixes for debugging

## Material You Design Tokens

Available CSS variables (set by PrismThemeProvider):
- `--color-primary`, `--color-on-primary`
- `--color-secondary`, `--color-on-secondary`
- `--color-secondary-container`, `--color-on-secondary-container`
- `--color-tertiary`, `--color-on-tertiary`
- `--color-tertiary-container`, `--color-on-tertiary-container`
- `--color-error`, `--color-on-error`
- `--color-error-container`, `--color-on-error-container`
- `--color-background`, `--color-on-background`
- `--color-surface`, `--color-on-surface`
- `--color-outline`, `--color-surface-variant`, `--color-on-surface-variant`

In Tailwind, use these as: `bg-primary`, `text-on-primary`, `border-outline`, etc.

## Adding a New Component

1. Create enum file: `Enums/{Category}/{Name}Enums.cs`
2. Create razor markup: `Components/{Category}/Prism{Name}.razor`
3. Create code-behind: `Components/{Category}/Prism{Name}.razor.cs`
4. Inherit `PrismComponentBase`, add parameters with XML docs
5. Use `BuildCssClass()` for styling, switch expressions for variant logic
6. Add demo section in `apps/blazor-demo-server/Components/Pages/Home.razor`
7. Add tests in `tests/Prism.Blazor.Tests/`
8. Rebuild Tailwind CSS if new utility classes are used

## Important Notes

- The PrismThemeProvider hides content until the theme is ready (`_isThemeReady` flag)
- Some console logs still reference "EuroThemeProvider" / "EuroBlaze" (legacy naming, pending cleanup)
- The `MainLayout.razor` header says "EuroBlaze Component Library Demo" (needs renaming to Prism UI)
- `output.css` is a compiled artifact — edit `input.css` instead
- Demo apps reference the component library via project reference, not NuGet
