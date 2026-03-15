# Prism UI — Docs & Marketing Site Design Spec

**Date:** 2026-03-15
**Status:** Approved
**Author:** Andy-Aristide Cotruta + Claude

## Overview

A full marketing + documentation site for Prism UI, built as a Blazor Server app (.NET 8) using mixed render modes. Serves as the brand's public face, component documentation, and future SaaS landing page.

## Architecture

### App Location

New app at `apps/docs/` — Blazor Server with .NET 8 render modes.

### Render Mode Strategy

| Pages | Render Mode | Why |
|-------|------------|-----|
| Landing, Features, Pricing, About, Blog, Changelog | Static SSR | Fast first paint, SEO-friendly, no WebSocket |
| Docs component pages (playground, prop controls) | Interactive Server | SignalR for real-time interactivity |

**Render mode boundaries:**
- `App.razor` does NOT set a global render mode — it renders static SSR by default
- `DocsLayout.razor` declares `@rendermode InteractiveServer` — all docs pages inherit interactivity
- Marketing pages stay pure SSR (no `@rendermode` directive)
- The landing page's live theme demo section is an **interactive island**: a single component with `@rendermode InteractiveServer` embedded in the otherwise-static page

### Two Layouts

**MarketingLayout** — Top nav + full-width content + footer. Used by all marketing pages. Pure SSR.

**DocsLayout** — Top nav + left sidebar (nav) + center content + right rail (on-this-page TOC). Used by all `/docs/**` pages. Declares `@rendermode InteractiveServer`.

Both layouts share the same top navigation bar component.

### Route Structure

```
MARKETING LAYOUT (SSR static)
/                    — Landing page (hero, features, live demo island, CTA)
/features            — Detailed feature breakdown
/pricing             — Plans & pricing tiers
/about               — Team & brand story
/blog                — Blog listing (card grid)
/blog/{slug}         — Blog post (article layout)
/changelog           — Release history (timeline)

DOCS LAYOUT (Interactive Server via DocsLayout)
/docs                — Getting started overview
/docs/installation   — Setup guide
/docs/theming        — Theme system documentation
/docs/components/{name} — Component documentation pages
```

### App.razor Structure

```razor
<!DOCTYPE html>
<html lang="en" data-theme="light">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <base href="/" />
    <HeadOutlet />
    @* Flash prevention: sync script reads localStorage before first paint *@
    <script>
        (function() {
            var t = localStorage.getItem('prism-theme-mode');
            var c = localStorage.getItem('prism-seed-color') || '#6750a4';
            if (!t) t = window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
            document.documentElement.setAttribute('data-theme', t);
            document.documentElement.style.setProperty('--seed-color', c);
        })();
    </script>
    <link rel="stylesheet" href="css/app.css" />
</head>
<body>
    <Routes />
    <script src="_framework/blazor.web.js"></script>
</body>
</html>
```

Key points:
- No global `@rendermode` — defaults to SSR
- Inline `<script>` in `<head>` prevents theme flash by reading localStorage synchronously before any content renders
- `data-theme` attribute set before first paint
- `--seed-color` CSS variable set before first paint (used by Tailwind fallback values)

## Theme System

### Hot-Swappable Brand Color

The brand's accent color is a seed color that generates the full Material You palette. All pages use Material You CSS variable tokens — no hardcoded hex anywhere.

**SSR pages (marketing):** Theme colors come from CSS variables set by the inline `<head>` script (reads localStorage) + Tailwind fallback values in `input.css`. No PrismThemeProvider needed — the CSS variables are the same ones the theme provider would set.

**Interactive pages (docs):** `PrismThemeProvider` wraps the `DocsLayout` content, enabling live seed color changes via JS interop. The nav's color picker updates both the provider and localStorage.

**The landing page's live demo section** is an interactive island that uses its own scoped `PrismThemeProvider` for the demo area only.

### System Detection + Manual Override

1. Inline `<script>` in `<head>` reads `localStorage` first, falls back to `prefers-color-scheme` — runs synchronously before first paint (no flash)
2. Manual toggle in the top nav (sun/moon icon)
3. Persist both theme mode AND seed color to `localStorage`
4. Priority: localStorage override > system preference > light default

### Implementation

- All colors use Material You tokens (`bg-primary`, `text-on-surface`, etc.)
- `data-theme="light|dark"` attribute on `<html>` element
- Transition durations: **200ms** for light↔dark mode switch, **300ms** for seed color changes (different operations, different pacing)
- Marketing pages read CSS variables from `<html>` attributes (set by inline script)
- Docs pages get full PrismThemeProvider interactivity via DocsLayout

## Landing Page

### Sections (scroll order)

1. **Hero** — Gradient text headline, alpha badge, tagline, dual CTA buttons (Get Started / View Components), code preview snippet with terminal chrome, ambient radial glow effect behind text
2. **Social proof** — Framework logos (Blazor, React, Vue), "Built with" technology badges
3. **Feature cards** — 3-column grid: Dynamic Theming, Cross-Framework, Tailwind Native. Icon + title + description per card.
4. **Live theme demo** — Interactive island (`@rendermode InteractiveServer`). Seed color picker on the left, live component preview on the right. Visitors pick a color and watch all components transform in real-time. This section uses its own `PrismThemeProvider`. This is the "wow" moment.
5. **Code examples** — Developer-focused: install → theme → component. Side-by-side code blocks.
6. **CTA + Footer** — Final call-to-action banner, footer with navigation links, GitHub link, social links, copyright.

### Animations & Polish

- **Scroll animations:** Sections fade-up + slide into view on scroll via IntersectionObserver. Staggered delays for grid items. CSS @keyframes + minimal JS.
- **Hero ambient glow:** Soft radial gradient behind hero text that reflects the brand color.
- **Seed color transitions:** 300ms ease on CSS color variable changes in the live demo section.
- **Mode transitions:** 200ms ease on light↔dark switch.
- **Hover states:** Feature cards lift with shadow on hover. CTA buttons have subtle scale + shadow transitions.

## Remaining Marketing Pages

### /features
Expanded feature breakdown. 6-8 features in alternating left-right layout (description + illustration/code snippet). SSR static.

### /pricing
2-3 tier cards (Free / Pro / Enterprise) with feature comparison table below. Placeholder tiers for MVP — pricing model TBD.

### /blog
Card grid listing. Blog posts are stored as static data entries in a `BlogRegistry` class.

### /blog/{slug}

`BlogPost.razor` receives `{slug}` as a route parameter and looks up the post from `BlogRegistry` — a static dictionary mapping slug strings to `BlogEntry` records (title, date, content as `RenderFragment`, tags). The slug format is kebab-case derived from the title (e.g., "Introducing Prism UI" → `introducing-prism-ui`).

If the slug is not found, the page renders a 404-style "Post not found" message.

For MVP, each blog entry's content is a `RenderFragment` defined inline in the registry. This can be migrated to markdown files + a parser later.

### /changelog
Timeline layout — version number, date, bullet points. Newest first. Hardcoded entries in a static list.

### /about
Brand story, mission statement, team section with photo + name + role cards.

## Component Showcase System

### Reusable Docs Components

Four Blazor components that compose to build any component documentation page. All run inside the Interactive Server context provided by `DocsLayout`.

#### ComponentPlayground

Interactive sandbox for a single component.

```razor
<ComponentPlayground>
    <Preview>
        @* Live rendered component *@
    </Preview>
    <Controls>
        @* Prop control toggles/selectors *@
    </Controls>
</ComponentPlayground>
```

Structure:
- **Preview area** — Renders the component live on a subtle checkered background
- **Controls bar** — Prop selectors (pill toggles for enums, switches for booleans, text inputs for strings)
- **Code output** — Auto-generated Razor code snippet reflecting current prop selections, with copy-to-clipboard

#### ComponentExample

Static showcase section for demonstrating specific features.

```razor
<ComponentExample Title="Variants" Code="@variantsCode">
    <Preview>
        @* All variants rendered side by side *@
    </Preview>
</ComponentExample>
```

Structure:
- **Title** — Section heading (also used for TOC generation and scroll anchor)
- **Preview area** — Rendered components
- **Collapsible code block** — "Show code" toggle, copy-to-clipboard

#### PropsTable

API reference table for component parameters.

```razor
<PropsTable For="typeof(PrismButton)" />
```

Reads `[Parameter]` attributes via reflection at runtime. Displays:
- **Prop name** — from property name
- **Type** — from property type (with enum values expanded)
- **Default value** — from property initializer via `Activator.CreateInstance`

**Description column:** The `Prism.Blazor` project must set `<GenerateDocumentationFile>true</GenerateDocumentationFile>` in its `.csproj`. This generates a `Prism.Blazor.xml` file alongside the DLL. `PropsTable` loads this XML file at startup, parses `<summary>` elements, and maps them to properties by member name. The XML file is included as an embedded resource or read from the output directory.

#### CodeBlock

Syntax-highlighted code display.

```razor
<CodeBlock Language="razor" Code="@snippet" />
```

Features:
- Razor/HTML syntax highlighting via CSS classes (regex-based tokenizer — no heavy JS library)
- Copy-to-clipboard button (JS interop: `navigator.clipboard.writeText`)
- Optional filename header
- Used inside ComponentExample and ComponentPlayground

### Component Page Structure

Each component documentation page follows this template:

```razor
@page "/docs/components/button"
@layout DocsLayout

@* Header: breadcrumb, title, description *@

@* 1. Interactive Playground *@
<ComponentPlayground>...</ComponentPlayground>

@* 2. Feature sections (one per notable prop/behavior) *@
<ComponentExample Title="Variants">...</ComponentExample>
<ComponentExample Title="Sizes">...</ComponentExample>
<ComponentExample Title="Shapes">...</ComponentExample>
<ComponentExample Title="Icons">...</ComponentExample>
<ComponentExample Title="Toggle">...</ComponentExample>
<ComponentExample Title="Disabled">...</ComponentExample>

@* 3. API Reference *@
<PropsTable For="typeof(PrismButton)" />
```

### Right-side TOC

Auto-generated from ComponentExample titles + fixed entries (Playground, API Reference). Highlights current section on scroll via IntersectionObserver JS interop.

### Docs Sidebar Navigation

Grouped by component category:

```
Getting Started
  Installation
  Theming
Actions
  Button ✓
Data (coming soon)
Feedback (coming soon)
Forms (coming soon)
Layout (coming soon)
Navigation (coming soon)
```

Active item highlighted. Categories collapsible. "Coming soon" items shown but grayed out.

## Shared Top Navigation

```
[Logo] Prism UI    Features  Pricing  Docs  Blog    [theme toggle] [Get Started CTA]
```

- Logo links to `/`
- "Docs" links to `/docs`
- Theme toggle: sun/moon icon, toggles light/dark, updates `localStorage` + `data-theme`
- "Get Started" CTA button: links to `/docs/installation`
- Sticky on scroll with subtle backdrop blur
- On `/docs/**` pages, "Docs" link is visually active
- On marketing (SSR) pages, the toggle uses a small inline JS onclick handler (no SignalR needed)
- On docs (interactive) pages, the toggle uses Blazor event handling

## Technical Decisions

### Project Setup
- Blazor Server app targeting .NET 8
- Project reference to `Prism.Blazor` component library (dogfooding)
- Tailwind CSS for all styling (same setup as component library)
- `Prism.Blazor.csproj` must add `<GenerateDocumentationFile>true</GenerateDocumentationFile>` for PropsTable

### Static Assets
- Marketing illustrations: CSS/SVG-based (no image dependencies for MVP)
- Framework logos: inline SVGs
- Code syntax highlighting: CSS classes (no heavy JS library)

### Content Management
- All content hardcoded as Razor components for MVP
- Blog posts registered in `BlogRegistry.cs` — static dictionary of slug → BlogEntry
- Changelog entries as data in a static list
- Easy to migrate to a CMS or markdown pipeline later

### Folder Structure (within apps/docs/)
```
apps/docs/
├── App.razor                          — Root: <html>, <head> with flash-prevention script, <Routes>
├── Program.cs                         — Service registration, app builder
├── _Imports.razor                     — Global usings
├── Components/
│   ├── Layout/
│   │   ├── MarketingLayout.razor      — Top nav + footer (SSR)
│   │   ├── DocsLayout.razor           — Sidebar + content + TOC (@rendermode InteractiveServer)
│   │   ├── TopNav.razor               — Shared navigation bar
│   │   └── Footer.razor               — Shared footer
│   ├── Pages/
│   │   ├── Marketing/
│   │   │   ├── Landing.razor          — /
│   │   │   ├── Features.razor         — /features
│   │   │   ├── Pricing.razor          — /pricing
│   │   │   ├── About.razor            — /about
│   │   │   ├── Blog.razor             — /blog
│   │   │   ├── BlogPost.razor         — /blog/{slug}
│   │   │   └── Changelog.razor        — /changelog
│   │   └── Docs/
│   │       ├── DocsIndex.razor        — /docs
│   │       ├── Installation.razor     — /docs/installation
│   │       ├── Theming.razor          — /docs/theming
│   │       └── Components/
│   │           └── ButtonDocs.razor   — /docs/components/button
│   └── Shared/
│       ├── Showcase/
│       │   ├── ComponentPlayground.razor{.cs}
│       │   ├── ComponentExample.razor{.cs}
│       │   ├── PropsTable.razor{.cs}
│       │   └── CodeBlock.razor{.cs}
│       ├── ThemeToggle.razor          — Dark/light mode switch
│       ├── LiveThemeDemo.razor        — Interactive island for landing page (@rendermode InteractiveServer)
│       └── DocsSidebar.razor          — Docs navigation
├── Data/
│   ├── BlogRegistry.cs                — Static slug → BlogEntry dictionary
│   └── ChangelogData.cs               — Static changelog entries
├── wwwroot/
│   ├── css/
│   │   └── tailwind/
│   │       ├── input.css              — Tailwind config + theme tokens
│   │       └── output.css             — Compiled (don't edit)
│   └── js/
│       ├── theme-init.js              — System theme detection + localStorage persistence
│       └── scroll-animations.js       — IntersectionObserver for fade-in animations
└── Prism.Docs.csproj
```
