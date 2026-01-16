using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Interfaces;

public interface IRoleRepository : IRepository<Role>
{
    Task<Role?> GetByNameAsync(string name);
}
