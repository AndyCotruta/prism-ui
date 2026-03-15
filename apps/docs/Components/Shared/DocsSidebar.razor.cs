using Microsoft.AspNetCore.Components;

namespace Prism.Docs.Components.Shared;

public partial class DocsSidebar
{
    /// <summary>
    /// Whether the sidebar is visible (used for mobile toggle).
    /// </summary>
    [Parameter]
    public bool IsOpen { get; set; } = true;

    /// <summary>
    /// Callback when the sidebar requests to be closed (mobile overlay tap).
    /// </summary>
    [Parameter]
    public EventCallback OnClose { get; set; }

    private string SidebarClasses
    {
        get
        {
            var baseClasses = "sticky top-16 h-[calc(100vh-4rem)] w-64 shrink-0 overflow-y-auto bg-surface border-r border-outline/20";
            var mobileClasses = IsOpen ? "block" : "hidden lg:block";
            return $"{baseClasses} {mobileClasses}";
        }
    }

    private List<SidebarSection> _sections = new();

    protected override void OnInitialized()
    {
        _sections = new List<SidebarSection>
        {
            new("Getting Started", false, new List<SidebarItem>
            {
                new("Installation", "/docs/installation"),
                new("Theming", "/docs/theming"),
            }),
            new("Actions", false, new List<SidebarItem>
            {
                new("Button", "/docs/components/button"),
            }),
            new("Data", false, new List<SidebarItem>
            {
                SidebarItem.ComingSoon("Data Table"),
            }),
            new("Feedback", false, new List<SidebarItem>
            {
                SidebarItem.ComingSoon("Alert"),
                SidebarItem.ComingSoon("Snackbar"),
            }),
            new("Forms", false, new List<SidebarItem>
            {
                SidebarItem.ComingSoon("Text Field"),
                SidebarItem.ComingSoon("Select"),
                SidebarItem.ComingSoon("Checkbox"),
            }),
            new("Layout", false, new List<SidebarItem>
            {
                SidebarItem.ComingSoon("Card"),
                SidebarItem.ComingSoon("Divider"),
            }),
            new("Navigation", false, new List<SidebarItem>
            {
                SidebarItem.ComingSoon("Tabs"),
                SidebarItem.ComingSoon("Drawer"),
            }),
        };
    }

    private void ToggleSection(string sectionName)
    {
        var section = _sections.FirstOrDefault(s => s.Name == sectionName);
        if (section is not null)
        {
            section.IsCollapsed = !section.IsCollapsed;
        }
    }

    // --- Inner models ---

    private class SidebarSection
    {
        public string Name { get; set; }
        public bool IsCollapsed { get; set; }
        public List<SidebarItem> Items { get; set; }

        public SidebarSection(string name, bool isCollapsed, List<SidebarItem> items)
        {
            Name = name;
            IsCollapsed = isCollapsed;
            Items = items;
        }
    }

    private class SidebarItem
    {
        public string Label { get; set; }
        public string Href { get; set; }
        public bool IsComingSoon { get; set; }

        public SidebarItem(string label, string href, bool isComingSoon = false)
        {
            Label = label;
            Href = href;
            IsComingSoon = isComingSoon;
        }

        public static SidebarItem ComingSoon(string label) => new(label, "#", isComingSoon: true);
    }
}
