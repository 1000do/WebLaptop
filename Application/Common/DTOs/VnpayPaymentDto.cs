namespace Application.Common.DTOs
{
    public class VnpayPaymentDto
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentUrl { get; set; }
    }
}