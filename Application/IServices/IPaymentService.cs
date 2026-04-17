using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IPaymentService
    {
        string CreatePaymentUrl(int orderId, decimal amount);

        bool VerifyPayment(IQueryCollection query);
    }
}
    