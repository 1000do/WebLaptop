using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Application.Common.DTOs;

namespace Application.IServices
{
    public interface IMomoService
    {
        Task<MomoPaymentResponseDto> CreatePaymentAsync(MomoPaymentRequestDto request);
    }
}
