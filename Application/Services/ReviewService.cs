
namespace Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _repo;
        private readonly IMapper _mapper;
        public ReviewService(IReviewRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<ReviewDto>> GetReviewsByProductIdAsync(int productId)
        {
            var reviews = await _repo.GetByProductIdAsync(productId);
            return _mapper.Map<List<ReviewDto>>(reviews);
        }

        public async Task CreateReviewAsync(int userId, ReviewCreateDto dto)
        {
           var review = new Review
           {
               UserId = userId,
               ProductId = dto.ProductId,
               Star = dto.Star,
               Comment = dto.Comment,
               UpdateAt = DateTime.Now
           };

              await _repo.AddAsync(review);
        }
        public async Task UpdateReviewAsync(int userId, ReviewUpdateDto dto)
        {
            var review = await _repo.GetByIdAsync(dto.ReviewId);
            if (review == null)
                throw new KeyNotFoundException("Không tìm thấy đánh giá");

            if(review.UserId != userId)
                throw new UnauthorizedAccessException("Bạn không có quyền sửa đánh giá này.");

            review.Star = dto.Star;
            review.Comment = dto.Comment;
            review.UpdateAt = DateTime.Now;

            await _repo.UpdateAsync(review);
        }
        public async Task DeleteReviewAsync(int userId, int reviewId)
        {
                var review = await _repo.GetByIdAsync(reviewId);
                if (review == null)
                    throw new KeyNotFoundException("Không tìm thấy đánh giá");
                if(review.UserId != userId) 
                    throw new UnauthorizedAccessException("Bạn không có quyền xóa đánh giá này.");

                await _repo.DeleteAsync(review);
        }

       
    }
}
