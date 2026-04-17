using Application.IServices;
using Microsoft.AspNetCore.Mvc;

namespace LTShop232.API.Controllers
{
    [ApiController]
    [Route("api/payment")]
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly IOrderService _orderService;

        public PaymentController(
            IPaymentService paymentService,
            IOrderService orderService)
        {
            _paymentService = paymentService;
            _orderService = orderService;
        }

        // =========================
        // CREATE VNPAY PAYMENT
        // =========================
        [HttpPost("vnpay/{orderId}")]
        public async Task<IActionResult> CreateVnpayPayment(int orderId)
        {
            // lấy order
            var order = await _orderService.GetOrderByIdForPaymentAsync(orderId);

            if (order == null)
                return BadRequest("Order not found");

            string paymentUrl = _paymentService.CreatePaymentUrl(
                order.OrderId,
                order.TotalPrice
            );

            return Ok(new
            {
                payUrl = paymentUrl
            });
        }

        // =========================
        // VNPAY RETURN URL
        // =========================
        [HttpGet("vnpay-return")]
        public async Task<IActionResult> VnpayReturn()
        {
            bool success = _paymentService.VerifyPayment(Request.Query);

            if (!Request.Query.ContainsKey("vnp_TxnRef"))
                return BadRequest();

            int orderId = int.Parse(Request.Query["vnp_TxnRef"]);

            if (success)
            {
                await _orderService.MarkOrderPaidAsync(orderId);

                return Redirect("http://localhost:5211/CustomersArea/Orders");
            }

            return Redirect("http://localhost:5211/CustomersArea/Orders");
        }
    }
}