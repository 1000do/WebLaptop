using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.IRepositories
{
    public interface IRoleRepository
    {
        Task<IList<Role>> GetAllAsync();
    }
}
