using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IReviewService
    {
        Task<List<ReviewDto>> GetReviewsByProductIdAsync(int productId);
        Task CreateReviewAsync(int userId, ReviewCreateDto dto);
        Task UpdateReviewAsync(int reviewId, ReviewUpdateDto dto);
        Task DeleteReviewAsync(int userId, int reviewId);
    }
}
