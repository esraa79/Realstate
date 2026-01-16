using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Infrastructure.Data;

namespace Pharmacy.Infrastructure.Repositories;

public class UserRoleRepository : IUserRoleRepository
{
    private readonly PharmacyDbContext _context;

    public UserRoleRepository(PharmacyDbContext context)
    {
        _context = context;
    }

    public async Task<UserRole> AddAsync(UserRole userRole)
    {
        userRole.AssignedAt = DateTime.UtcNow;
        await _context.UserRoles.AddAsync(userRole);
        await _context.SaveChangesAsync();
        return userRole;
    }

    public async Task RemoveAsync(int userId, int roleId)
    {
        var userRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        
        if (userRole != null)
        {
            _context.UserRoles.Remove(userRole);
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveAllUserRolesAsync(int userId)
    {
        var userRoles = await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .ToListAsync();
        
        _context.UserRoles.RemoveRange(userRoles);
        await _context.SaveChangesAsync();
    }
}
