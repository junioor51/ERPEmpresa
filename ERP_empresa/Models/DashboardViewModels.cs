using System.Collections.Generic;

namespace ERP_empresa.Models
{
    public class DashboardStatModel
    {
        public string Title { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string TrendText { get; set; } = string.Empty;
        public string TrendClass { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string ColorTheme { get; set; } = string.Empty;
    }

    public class DashboardCardModel
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FooterText { get; set; } = string.Empty;
        public string ActionUrl { get; set; } = "#";
        public string ControllerName { get; set; } = "Home";  // ← Nuevo
        public string ActionName { get; set; } = "Index";     // ← Nuevo
        public string? RouteId { get; set; } // ← Nuevo
        public string ColorTheme { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }

    public class SidebarItemModel
    {
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string ControllerName { get; set; } = "Home";
        public string ActionName { get; set; } = "Index";
        public bool IsActive { get; set; }
    }

    public class SidebarGroupModel
    {
        public string Header { get; set; } = string.Empty;
        public List<SidebarItemModel> Items { get; set; } = new();
    }

    public class DashboardViewModel
    {
        public List<DashboardStatModel> Stats { get; set; } = new();
        public List<DashboardCardModel> Modules { get; set; } = new();
        public List<SidebarGroupModel> SidebarGroups { get; set; } = new();
        public int NotificationCount { get; set; }
        public string CurrentUser { get; set; } = "Administrador";
        public string CurrentRole { get; set; } = "Super Admin";
    }
}
