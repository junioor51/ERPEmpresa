using ERP_empresa.Models;
using ErpEmpresa = ERP_empresa;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Collections.Generic;

namespace ERP_empresa.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                NotificationCount = 2,
                CurrentUser = "Administrador",
                CurrentRole = "Super Admin",
                
                Stats = new List<DashboardStatModel>
                {
                    new() { Title = "Usuarios Activos", Value = "1,284", TrendText = "+ 12.5%", TrendClass = "trend-up", Icon = "bi-people-fill", ColorTheme = "success" },
                    new() { Title = "Ventas del Mes", Value = "348", TrendText = "+ 8.1%", TrendClass = "trend-up", Icon = "bi-cart-fill", ColorTheme = "success" },
                    new() { Title = "Facturas Emitidas", Value = "217", TrendText = "+ 3.2%", TrendClass = "trend-up", Icon = "bi-file-earmark-text-fill", ColorTheme = "warning" },
                    new() { Title = "Ingresos Totales", Value = "$89,540", TrendText = "+ 18.7%", TrendClass = "trend-up", Icon = "bi-currency-dollar", ColorTheme = "danger" }
                },

                SidebarGroups = new List<SidebarGroupModel>
                {
                    new() {
                        Header = "PRINCIPAL",
                        Items = new List<SidebarItemModel> {
                            new() { Title = "Dashboard", Icon = "bi-grid-fill", IsActive = true },
                            new() { Title = "Reportes", Icon = "bi-bar-chart-line-fill" },
                            new() { Title = "Auditoría", Icon = "bi-journal-check" },
                            new() { Title = "Configuración", Icon = "bi-gear-fill" }
                        }
                    },
                    new() {
                        Header = "GESTIÓN",
                        Items = new List<SidebarItemModel> {
                            new() { Title = "Usuarios", Icon = "bi-people-fill" },
                            new() { Title = "Roles y Permisos", Icon = "bi-shield-check" }
                        }
                    },
                    new() {
                        Header = "COMERCIAL",
                        Items = new List<SidebarItemModel> {
                            new() { Title = "Clientes", Icon = "bi-building" },
                            new() { Title = "Proveedores", Icon = "bi-truck" },
                            new() { Title = "Productos", Icon = "bi-box-seam" }
                        }
                    },
                    new() {
                        Header = "OPERACIONES",
                        Items = new List<SidebarItemModel> {
                            new() { Title = "Ventas", Icon = "bi-cart-fill" },
                            new() { Title = "Compras", Icon = "bi-bag-fill" },
                            new() { Title = "Facturación", Icon = "bi-file-earmark-text-fill" },
                            new() { Title = "Inventario", Icon = "bi-archive-fill" },
                            new() { Title = "Proyectos", Icon = "bi-kanban-fill" }
                        }
                    },
                    new() {
                        Header = "FINANZAS",
                        Items = new List<SidebarItemModel> {
                            new() { Title = "Impuestos", Icon = "bi-receipt" },
                            new() { Title = "Contabilidad", Icon = "bi-calculator-fill" },
                            new() { Title = "Caja y Bancos", Icon = "bi-bank" },
                            new() { Title = "Activos Fijos", Icon = "bi-cash-coin" }
                        }
                    },
                    new() {
                        Header = "RECURSOS HUMANOS",
                        Items = new List<SidebarItemModel> {
                            new() { Title = "Recursos Humanos", Icon = "bi-person-badge-fill" }
                        }
                    }
                },

                Modules = new List<DashboardCardModel>
                {
                    // Gestión
                    new() { Id = "usuarios", Title = "Usuarios", Icon = "bi-people-fill", Description = "Gestión de usuarios del sistema, altas, bajas y modificaciones.", FooterText = "1,284 registros", ColorTheme = "blue", Category = "gestion", ControllerName = "Usuarios", ActionName = "Index" },
                    new() { Id = "roles-permisos", Title = "Roles y Permisos", Icon = "bi-shield-check", Description = "Administración de roles, permisos y niveles de acceso.", FooterText = "12 roles", ColorTheme = "teal", Category = "gestion", ControllerName = "Roles", ActionName = "Index" },
    
                    // Comercial
                    new() { Id = "clientes", Title = "Clientes", Icon = "bi-building", Description = "Directorio de clientes, historial comercial y contactos.", FooterText = "567 clientes", ColorTheme = "purple", Category = "comercial", ControllerName = "Clientes", ActionName = "Index" },
                    new() { Id = "proveedores", Title = "Proveedores", Icon = "bi-truck", Description = "Gestión de proveedores, catálogos y evaluaciones.", FooterText = "189 proveedores", ColorTheme = "blue", Category = "comercial", ControllerName = "Proveedores", ActionName = "Index" },
                    new() { Id = "productos", Title = "Productos", Icon = "bi-box-seam", Description = "Catálogo de productos y servicios, precios y categorías.", FooterText = "2,340 items", ColorTheme = "orange", Category = "comercial", ControllerName = "Productos", ActionName = "Index" },
    
                    // Operaciones
                    new() { Id = "ventas", Title = "Ventas", Icon = "bi-cart-fill", Description = "Órdenes de venta, cotizaciones y seguimiento de pedidos.", FooterText = "348 órdenes", ColorTheme = "green", Category = "operaciones", ControllerName = "Ventas", ActionName = "Index" },
                    new() { Id = "compras", Title = "Compras", Icon = "bi-bag-fill", Description = "Órdenes de compra, recepciones y autorizaciones.", FooterText = "156 órdenes", ColorTheme = "teal", Category = "operaciones", ControllerName = "Compras", ActionName = "Index" },
                    new() { Id = "facturacion", Title = "Facturación", Icon = "bi-file-earmark-text-fill", Description = "Emisión de facturas, notas de crédito y cobranza.", FooterText = "217 facturas", ColorTheme = "red", Category = "operaciones", ControllerName = "Facturacion", ActionName = "Index" },
                    new() { Id = "inventario", Title = "Inventario", Icon = "bi-archive-fill", Description = "Stock, almacenes, entradas, salidas y ajustes.", FooterText = "4 almacenes", ColorTheme = "orange", Category = "operaciones", ControllerName = "Inventario", ActionName = "Index" },
    
                    // Finanzas
                    new() { Id = "impuestos", Title = "Impuestos", Icon = "bi-receipt", Description = "Configuración tributaria, declaraciones y retenciones.", FooterText = "47 declaraciones", ColorTheme = "green", Category = "finanzas", ControllerName = "Impuestos", ActionName = "Index" },
                    new() { Id = "contabilidad", Title = "Contabilidad", Icon = "bi-calculator-fill", Description = "Libros contables, asientos, plan de cuentas y cierres.", FooterText = "Periodo activo", ColorTheme = "orange", Category = "finanzas", ControllerName = "Contabilidad", ActionName = "Index" },
                    new() { Id = "caja-bancos", Title = "Caja y Bancos", Icon = "bi-bank", Description = "Cuentas bancarias, conciliaciones y movimientos de caja.", FooterText = "8 cuentas", ColorTheme = "teal", Category = "finanzas", ControllerName = "CajaBancos", ActionName = "Index" },
                    new() { Id = "activos-fijos", Title = "Activos Fijos", Icon = "bi-cash-coin", Description = "Registro, depreciación y gestión de activos de la empresa.", FooterText = "142 activos", ColorTheme = "orange", Category = "finanzas", ControllerName = "ActivosFijos", ActionName = "Index" },
    
                    // Recursos Humanos
                    new() { Id = "recursos-humanos", Title = "Recursos Humanos", Icon = "bi-person-badge-fill", Description = "Empleados, contratos, asistencias y evaluaciones.", FooterText = "94 empleados", ColorTheme = "purple", Category = "rrhh", ControllerName = "RecursosHumanos", ActionName = "Index" },
                    new() { Id = "nomina", Title = "Nómina", Icon = "bi-credit-card-2-front-fill", Description = "Cálculo de salarios, deducciones, prestaciones y pagos.", FooterText = "Mayo 2026", ColorTheme = "blue", Category = "rrhh", ControllerName = "Nomina", ActionName = "Index" },
    
                    // Sistema
                    new() { Id = "reportes", Title = "Reportes", Icon = "bi-bar-chart-line-fill", Description = "Generación de informes detallados y estadísticas del sistema.", FooterText = "Módulo de análisis", ColorTheme = "blue", Category = "sistema", ControllerName = "Reportes", ActionName = "Index" },
                    new() { Id = "auditoria", Title = "Auditoría", Icon = "bi-journal-check", Description = "Registro de actividades y seguimiento de cambios en el sistema.", FooterText = "Log de eventos", ColorTheme = "teal", Category = "sistema", ControllerName = "Auditoria", ActionName = "Index" },
                    new() { Id = "configuracion", Title = "Configuración", Icon = "bi-gear-fill", Description = "Ajustes globales, personalización y parámetros generales.", FooterText = "Ajustes", ColorTheme = "orange", Category = "sistema", ControllerName = "Configuracion", ActionName = "Index" }
                }
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
