using System.Security.Claims;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public interface IPermissionService
    {
        void EnsureAuthenticated(ClaimsPrincipal? user);

        void EnsurePermission(ClaimsPrincipal? user, string permission);

        bool HasPermission(ClaimsPrincipal? user, string permission);

        string GetRoleLabel(ClaimsPrincipal? user);
    }
}
