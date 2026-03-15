# Agent Guidelines for Prism UI

## Code Review Agent

When reviewing Prism UI code, check for:
- Components inherit `PrismComponentBase`
- All `[Parameter]` properties have XML doc comments
- Variant/size styling uses Tailwind utility classes (no inline styles in components)
- Material You color tokens used correctly (`bg-primary` not `bg-blue-500`)
- Switch expressions are exhaustive with `_ => ""` fallback
- JS interop modules implement `IAsyncDisposable` and handle `JSDisconnectedException`
- No hardcoded colors — everything goes through the theme system
- Enums are in `Enums/{Category}/` matching the component category

## Explorer Agent

Key areas to investigate:
- Component implementations: `packages/blazor/src/Prism.Blazor/Components/`
- Theming system: `wwwroot/js/theme-generator.js` + `wwwroot/css/tailwind/input.css`
- Base class: `Components/Base/PrismComponentBase.cs`
- Demo usage: `apps/blazor-demo-server/Components/Pages/Home.razor`
- The `PrismButton` in `Components/Actions/` is the reference implementation for all components

## Architecture Agent

Design decisions to respect:
- Monorepo with npm workspaces (packages/*, apps/*)
- Blazor-first, with React/Vue planned later
- Material You theming via runtime seed color generation
- Tailwind CSS for all styling (no CSS modules, no scoped CSS)
- Components organized by category (Actions, Forms, Layout, Navigation, Feedback, Data)
- Enums separated from components into `Enums/{Category}/`
