    using Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Infrastructure.IRepositories
    {
        public interface IOrderDetailRepository
        {
        Task AddAsync(OrderDetail detail);
        Task AddRangeAsync(IEnumerable<OrderDetail> details);
        Task<List<OrderDetail>> GetByOrderIdAsync(int orderId);
    }
}
    