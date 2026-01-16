using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces;

public interface IUserRoleRepository
{
    Task<UserRole> AddAsync(UserRole userRole);
    Task RemoveAsync(int userId, int roleId);
    Task RemoveAllUserRolesAsync(int userId);
}
