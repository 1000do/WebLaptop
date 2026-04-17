namespace LTShop232.Razor.VMs
{
    public class MomoPaymentResponseVm
    {
        public string RequestId { get; set; }
        public int ErrorCode { get; set; }
        public string OrderId { get; set; }
        public string Message { get; set; }
        public string PayUrl { get; set; }
    }
}