namespace Application.IServices
{
    public interface IStatisticService
    {
        Task<List<StatisticDto>> GetRevenueByYearAsync(int year);
        Task<List<TopProductDto>> GetTopProductsAsync(int year, int top);
        Task<byte[]> ExportRevenueToExcelAsync(int year);
        Task<List<TopCustomerDto>> GetTopCustomersAsync(int year, int top);
    }
}