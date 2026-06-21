using System.Net;
using System.Security.Claims;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public sealed class PermissionService : IPermissionService
    {
        private static readonly IReadOnlyDictionary<string, string[]> PermissionRoles = new Dictionary<string, string[]>
        {
            ["inventory.view"] = ["Admin", "WarehouseStaff", "SalesStaff"],
            ["inventory.view_low_stock"] = ["Admin", "WarehouseStaff", "SalesStaff"],
            ["slip.view"] = ["Admin", "WarehouseStaff"],
            ["report.export"] = ["Admin", "WarehouseStaff"],
            ["inventory_count.create"] = ["Admin", "WarehouseStaff"],
            ["inventory_count.view"] = ["Admin", "WarehouseStaff"],
            ["stock_adjustment.create"] = ["Admin", "WarehouseStaff"],
            ["stock_adjustment.approve"] = ["Admin"],
            ["stock_adjustment.reject"] = ["Admin"]
        };

        public void EnsureAuthenticated(ClaimsPrincipal? user)
        {
            if (user?.Identity?.IsAuthenticated != true)
            {
                throw new ChatRequestException(HttpStatusCode.Unauthorized, "Bạn cần đăng nhập để sử dụng chatbox.");
            }
        }

        public void EnsurePermission(ClaimsPrincipal? user, string permission)
        {
            EnsureAuthenticated(user);

            if (HasPermission(user, permission))
            {
                return;
            }

            throw new ChatRequestException(HttpStatusCode.Forbidden, "Bạn không có quyền thực hiện thao tác này.");
        }

        public bool HasPermission(ClaimsPrincipal? user, string permission)
        {
            if (user?.Identity?.IsAuthenticated != true)
            {
                return false;
            }

            if (!PermissionRoles.TryGetValue(permission, out var roles))
            {
                return false;
            }

            return roles.Any(user.IsInRole);
        }

        public string GetRoleLabel(ClaimsPrincipal? user)
        {
            if (user?.Identity?.IsAuthenticated != true)
            {
                return "Khách";
            }

            if (user.IsInRole("Admin"))
            {
                return "Admin";
            }

            if (user.IsInRole("WarehouseStaff"))
            {
                return "WarehouseStaff";
            }

            if (user.IsInRole("SalesStaff"))
            {
                return "SalesStaff";
            }

            return "Người dùng đã đăng nhập";
        }
    }
}
