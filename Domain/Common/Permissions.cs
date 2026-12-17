namespace BrilliantSystem.Domain.Common;

/// <summary>
/// Well-known module/action names used as authorization policy names and
/// stored as role claims (claim type = <see cref="ClaimType"/>) so they can
/// be carried inside the JWT and enforced on both the API and the UI.
/// </summary>
public sealed record PermissionDef(string Name);

/// <summary>
/// A UI-facing bucket of permissions sharing the same label, e.g. "FINANCE".
/// </summary>
public sealed record PermissionGroupDef(string Key, string DisplayName, IReadOnlyList<PermissionDef> Permissions);

public static class Permissions
{
    /// <summary>Claim type used to embed permissions in JWTs and role claims.</summary>
    public const string ClaimType = "permission";

    /// <summary>Prefix used by the dynamic <c>IAuthorizationPolicyProvider</c>.</summary>
    public const string PolicyPrefix = "Permissions.";

    public const string View = "View";
    public const string Create = "Create";
    public const string Update = "Update";
    public const string Delete = "Delete";

    // ------------------------------------------------------------------ //
    //  Inventory / catalog                                                 //
    // ------------------------------------------------------------------ //
    public static class Products
    {
        public const string View = "Inventory.Products.View";
        public const string Create = "Inventory.Products.Create";
        public const string Update = "Inventory.Products.Update";
        public const string Delete = "Inventory.Products.Delete";
        public const string ViewPrice = "Inventory.Products.ViewPrice";
    }

    public static class Brands
    {
        public const string View = "Inventory.Brands.View";
        public const string Create = "Inventory.Brands.Create";
        public const string Update = "Inventory.Brands.Update";
        public const string Delete = "Inventory.Brands.Delete";
    }

    public static class Warehouses
    {
        public const string View = "Inventory.Warehouses.View";
        public const string Create = "Inventory.Warehouses.Create";
        public const string Update = "Inventory.Warehouses.Update";
        public const string Delete = "Inventory.Warehouses.Delete";
    }

    public static class Stock
    {
        public const string View = "Inventory.Stock.View";
        public const string Create = "Inventory.Stock.Create";
        public const string Update = "Inventory.Stock.Update";
        public const string Delete = "Inventory.Stock.Delete";
    }

    public static class AddOrders
    {
        public const string View = "Inventory.AddOrders.View";
        public const string Create = "Inventory.AddOrders.Create";
        public const string Edit = "Inventory.AddOrders.Edit";
        public const string Cancel = "Inventory.AddOrders.Cancel";
    }

    public static class ReleaseOrders
    {
        public const string View = "Inventory.ReleaseOrders.View";
        public const string Create = "Inventory.ReleaseOrders.Create";
        public const string Edit = "Inventory.ReleaseOrders.Edit";
        public const string Cancel = "Inventory.ReleaseOrders.Cancel";
    }

    // ------------------------------------------------------------------ //
    //  HR department                                                       //
    // ------------------------------------------------------------------ //
    public static class Departments
    {
        public const string View = "Hr.Departments.View";
        public const string Create = "Hr.Departments.Create";
        public const string Update = "Hr.Departments.Update";
        public const string Delete = "Hr.Departments.Delete";
    }

    public static class Employees
    {
        public const string View = "Hr.Employees.View";
        public const string Create = "Hr.Employees.Create";
        public const string Update = "Hr.Employees.Update";
        public const string Delete = "Hr.Employees.Delete";
    }

    public static class DocTypes
    {
        public const string View = "Hr.DocTypes.View";
        public const string Create = "Hr.DocTypes.Create";
        public const string Update = "Hr.DocTypes.Update";
        public const string Delete = "Hr.DocTypes.Delete";
    }

    public static class Leaves
    {
        public const string View = "Hr.Leaves.View";
        public const string Create = "Hr.Leaves.Create";
        public const string Update = "Hr.Leaves.Update";
        public const string Delete = "Hr.Leaves.Delete";
    }

    public static class LeaveRequests
    {
        public const string Create = "LeaveRequests.Create";
        public const string Cancel = "LeaveRequests.Cancel";
    }

    public static class Attendance
    {
        public const string View = "Hr.Attendance.View";
        public const string Create = "Hr.Attendance.Create";
        public const string Update = "Hr.Attendance.Update";
        public const string Delete = "Hr.Attendance.Delete";
    }

    public static class Shifts
    {
        public const string View = "Hr.Shifts.View";
        public const string Create = "Hr.Shifts.Create";
        public const string Update = "Hr.Shifts.Update";
        public const string Delete = "Hr.Shifts.Delete";
    }

    public static class Salaries
    {
        public const string View = "Hr.Salaries.View";
        public const string Create = "Hr.Salaries.Create";
        public const string Update = "Hr.Salaries.Update";
        public const string Delete = "Hr.Salaries.Delete";
    }

    public static class ExitPermits
    {
        public const string View = "Hr.ExitPermits.View";
        public const string Create = "Hr.ExitPermits.Create";
        public const string Update = "Hr.ExitPermits.Update";
        public const string Delete = "Hr.ExitPermits.Delete";
    }
    public static class Workflows
    {
        public const string View = "Workflows.View";
        public const string Create = "Workflows.Create";
        public const string Update = "Workflows.Update";
        public const string Delete = "Workflows.Delete";
    }

    public static class Requests
    {
        public const string View = "Requests.View";
    }

    // ------------------------------------------------------------------ //
    //  Projects                                                          //
    // ------------------------------------------------------------------ //

    public static class ProjectEmployees
    {
        public const string View = "Projects.Employees.View";
        public const string Create = "Projects.Employees.Create";
        public const string Update = "Projects.Employees.Update";
        public const string Delete = "Projects.Employees.Delete";
    }

    public static class ProjectLeaves
    {
        public const string View = "Projects.Leaves.View";
        public const string Create = "Projects.Leaves.Create";
        public const string Update = "Projects.Leaves.Update";
        public const string Delete = "Projects.Leaves.Delete";
    }

    public static class ProjectAttendance
    {
        public const string View = "Projects.Attendance.View";
        public const string Create = "Projects.Attendance.Create";
        public const string Update = "Projects.Attendance.Update";
        public const string Delete = "Projects.Attendance.Delete";
    }

    public static class ProjectExitPermits
    {
        public const string View = "Projects.ExitPermits.View";
        public const string Create = "Projects.ExitPermits.Create";
        public const string Update = "Projects.ExitPermits.Update";
        public const string Delete = "Projects.ExitPermits.Delete";
    }

    public static class ProjectDocTypes
    {
        public const string View = "Projects.DocTypes.View";
        public const string Create = "Projects.DocTypes.Create";
        public const string Update = "Projects.DocTypes.Update";
        public const string Delete = "Projects.DocTypes.Delete";
    }

    // ------------------------------------------------------------------ //
    //  Manufacturing                                                     //
    // ------------------------------------------------------------------ //
    public static class Bom
    {
        public const string View = "Manufacturing.Bom.View";
        public const string Create = "Manufacturing.Bom.Create";
        public const string Update = "Manufacturing.Bom.Update";
        public const string Delete = "Manufacturing.Bom.Delete";
    }

    public static class ManufacturingOrders
    {
        public const string View = "Manufacturing.Orders.View";
        public const string Create = "Manufacturing.Orders.Create";
        public const string Update = "Manufacturing.Orders.Update";
        public const string Delete = "Manufacturing.Orders.Delete";
    }

    // ------------------------------------------------------------------ //
    //  Purchasing                                                          //
    // ------------------------------------------------------------------ //
    public static class PurchaseOrders
    {
        public const string View = "Purchasing.Orders.View";
        public const string Create = "Purchasing.Orders.Create";
        public const string Update = "Purchasing.Orders.Update";
        public const string Delete = "Purchasing.Orders.Delete";
    }

    // ------------------------------------------------------------------ //
    //  Finance                                                             //
    // ------------------------------------------------------------------ //
    public static class ChartOfAccounts
    {
        public const string View = "Finance.ChartOfAccounts.View";
        public const string Create = "Finance.ChartOfAccounts.Create";
        public const string Update = "Finance.ChartOfAccounts.Update";
        public const string Delete = "Finance.ChartOfAccounts.Delete";
    }

    public static class Banks
    {
        public const string View = "Finance.Banks.View";
        public const string Create = "Finance.Banks.Create";
        public const string Update = "Finance.Banks.Update";
        public const string Delete = "Finance.Banks.Delete";
    }

    public static class BankAccounts
    {
        public const string View = "Finance.BankAccounts.View";
        public const string Create = "Finance.BankAccounts.Create";
        public const string Update = "Finance.BankAccounts.Update";
        public const string Delete = "Finance.BankAccounts.Delete";
    }

    public static class Customers
    {
        public const string View = "Finance.Customers.View";
        public const string Create = "Finance.Customers.Create";
        public const string Update = "Finance.Customers.Update";
        public const string Delete = "Finance.Customers.Delete";
    }

    public static class Projects
    {
        public const string View = "Finance.Projects.View";
        public const string Create = "Finance.Projects.Create";
        public const string Update = "Finance.Projects.Update";
        public const string Delete = "Finance.Projects.Delete";
    }

    public static class Suppliers
    {
        public const string View = "Finance.Suppliers.View";
        public const string Create = "Finance.Suppliers.Create";
        public const string Update = "Finance.Suppliers.Update";
        public const string Delete = "Finance.Suppliers.Delete";
    }

    public static class Cash
    {
        public const string View = "Finance.Cash.View";
        public const string Create = "Finance.Cash.Create";
        public const string Update = "Finance.Cash.Update";
        public const string Delete = "Finance.Cash.Delete";
    }

    public static class Advances
    {
        public const string View = "Finance.Advances.View";
        public const string Create = "Finance.Advances.Create";
        public const string Update = "Finance.Advances.Update";
        public const string Delete = "Finance.Advances.Delete";
    }

    public static class Journal
    {
        public const string View = "Finance.Journal.View";
        public const string Create = "Finance.Journal.Create";
        public const string Update = "Finance.Journal.Update";
        public const string Delete = "Finance.Journal.Delete";
    }

    public static class SheetOffers
    {
        public const string View = "Finance.SheetOffers.View";
        public const string Create = "Finance.SheetOffers.Create";
        public const string Update = "Finance.SheetOffers.Update";
        public const string Delete = "Finance.SheetOffers.Delete";
    }

    // ------------------------------------------------------------------ //
    //  Sales                                                               //
    // ------------------------------------------------------------------ //
    public static class SalesData
    {
        public const string View = "Sales.SalesData.View";
        public const string Create = "Sales.SalesData.Create";
        public const string Update = "Sales.SalesData.Update";
        public const string Delete = "Sales.SalesData.Delete";
    }

    public static class BOQRequests
    {
        public const string Create = "Sales.BOQRequests.Create";
    }

    // ------------------------------------------------------------------ //
    //  Public website                                                      //
    // ------------------------------------------------------------------ //
    public static class Website
    {
        public static class Hiring
        {
            public const string View = "Website.Hiring.View";
            public const string Create = "Website.Hiring.Create";
            public const string Update = "Website.Hiring.Update";
            public const string Delete = "Website.Hiring.Delete";
        }
    }

    // ------------------------------------------------------------------ //
    //  Administration                                                      //
    // ------------------------------------------------------------------ //
    public static class Roles
    {
        public const string View = "Administration.Roles.View";
        public const string Create = "Administration.Roles.Create";
        public const string Update = "Administration.Roles.Update";
        public const string Delete = "Administration.Roles.Delete";
    }

    public static class Users
    {
        public const string View = "Administration.Users.View";
        public const string Create = "Administration.Users.Create";
        public const string Update = "Administration.Users.Update";
        public const string Delete = "Administration.Users.Delete";
    }

    public static class Notifications
    {
        public const string View = "Administration.Notifications.View";
        public const string Create = "Administration.Notifications.Create";
        public const string Update = "Administration.Notifications.Update";
        public const string Delete = "Administration.Notifications.Delete";
    }

    // ------------------------------------------------------------------ //
    //  UI catalog                                                          //
    // ------------------------------------------------------------------ //
    private static PermissionGroupDef Group(string key, string displayName, params PermissionDef[] permissions)
        => new(key, displayName, permissions);

    private static PermissionDef P(string name) => new(name);

    /// <summary>Every permission the application knows about, grouped for the admin UI.</summary>
    public static IReadOnlyList<PermissionGroupDef> Groups { get; } =
    [
        Group("Inventory", "INVENTORY",
            P(Products.View), P(Products.Create), P(Products.Update), P(Products.Delete), P(Products.ViewPrice),
            P(Brands.View), P(Brands.Create), P(Brands.Update), P(Brands.Delete),
            P(Warehouses.View), P(Warehouses.Create), P(Warehouses.Update), P(Warehouses.Delete),
            P(Stock.View), P(Stock.Create), P(Stock.Update), P(Stock.Delete),
            P(AddOrders.View), P(AddOrders.Create), P(AddOrders.Edit), P(AddOrders.Cancel),
            P(ReleaseOrders.View), P(ReleaseOrders.Create), P(ReleaseOrders.Edit), P(ReleaseOrders.Cancel)),

        Group("Projects","PROJECTS",
            P(ProjectEmployees.View),P(ProjectEmployees.Update),P(ProjectEmployees.Create),P(ProjectEmployees.Delete),
            P(ProjectLeaves.View),P(ProjectLeaves.Update),P(ProjectLeaves.Create),P(ProjectLeaves.Delete),
            P(ProjectAttendance.View),P(ProjectAttendance.Update),P(ProjectAttendance.Create),P(ProjectAttendance.Delete),
            P(ProjectExitPermits.View),P(ProjectExitPermits.Update),P(ProjectExitPermits.Create),P(ProjectExitPermits.Delete),
            P(ProjectDocTypes.View),P(ProjectDocTypes.Update),P(ProjectDocTypes.Create),P(ProjectDocTypes.Delete)),

        Group("Hr", "HR DEPARTMENT",
            P(Departments.View), P(Departments.Create), P(Departments.Update), P(Departments.Delete),
            P(Employees.View), P(Employees.Create), P(Employees.Update), P(Employees.Delete),
            P(DocTypes.View), P(DocTypes.Create), P(DocTypes.Update), P(DocTypes.Delete),
            P(Leaves.View), P(Leaves.Create), P(Leaves.Update), P(Leaves.Delete),
            P(Attendance.View), P(Attendance.Create), P(Attendance.Update), P(Attendance.Delete),
            P(Shifts.View), P(Shifts.Create), P(Shifts.Update), P(Shifts.Delete),
            P(ExitPermits.View), P(ExitPermits.Create), P(ExitPermits.Update), P(ExitPermits.Delete),
            P(Salaries.View), P(Salaries.Create), P(Salaries.Update), P(Salaries.Delete),
            P(LeaveRequests.Create), P(LeaveRequests.Cancel)),


        Group("Finance", "FINANCE",
            P(ChartOfAccounts.View), P(ChartOfAccounts.Create), P(ChartOfAccounts.Update), P(ChartOfAccounts.Delete),
            P(Banks.View), P(Banks.Create), P(Banks.Update), P(Banks.Delete),
            P(BankAccounts.View), P(BankAccounts.Create), P(BankAccounts.Update), P(BankAccounts.Delete),
            P(Customers.View), P(Customers.Create), P(Customers.Update), P(Customers.Delete),
            P(Projects.View), P(Projects.Create), P(Projects.Update), P(Projects.Delete),
            P(Suppliers.View), P(Suppliers.Create), P(Suppliers.Update), P(Suppliers.Delete),
            P(Cash.View), P(Cash.Create), P(Cash.Update), P(Cash.Delete),
            P(Advances.View), P(Advances.Create), P(Advances.Update), P(Advances.Delete),
            P(Journal.View), P(Journal.Create), P(Journal.Update), P(Journal.Delete),
            P(SheetOffers.View), P(SheetOffers.Create), P(SheetOffers.Update), P(SheetOffers.Delete)),

        Group("Administration", "ADMINISTRATION",
            P(Roles.View), P(Roles.Create), P(Roles.Update), P(Roles.Delete),
            P(Users.View), P(Users.Create), P(Users.Update), P(Users.Delete),
            P(Notifications.View), P(Notifications.Create), P(Notifications.Update), P(Notifications.Delete)),

        Group("Manufacturing", "MANUFACTURING",
            P(Bom.View), P(Bom.Create), P(Bom.Update), P(Bom.Delete),
            P(ManufacturingOrders.View), P(ManufacturingOrders.Create), P(ManufacturingOrders.Update), P(ManufacturingOrders.Delete)),

        Group("Sales", "SALES",
            P(SalesData.View), P(SalesData.Create), P(SalesData.Update), P(SalesData.Delete),
            P(BOQRequests.Create)),

        Group("Website", "WEBSITE",
            P(Website.Hiring.View), P(Website.Hiring.Create), P(Website.Hiring.Update), P(Website.Hiring.Delete)),

        Group("Purchasing", "PURCHASING",
            P(PurchaseOrders.View), P(PurchaseOrders.Create), P(PurchaseOrders.Update), P(PurchaseOrders.Delete)),

        Group("Requests", "REQUESTS",
            P(Requests.View)),

        Group("Workflows", "WORKFLOWS",
            P(Workflows.View), P(Workflows.Create), P(Workflows.Update), P(Workflows.Delete)),
    ];

    /// <summary>Flat list of every module/action permission name.</summary>
    public static IReadOnlyList<PermissionDef> All { get; } =
        Groups.SelectMany(g => g.Permissions).ToList();

    /// <summary>Returns true when <paramref name="name"/> is a known permission.</summary>
    public static bool Exists(string name)
        => All.Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
}