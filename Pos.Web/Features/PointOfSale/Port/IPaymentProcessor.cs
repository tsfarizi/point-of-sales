using Pos.Web.Features.PointOfSale.Core;

namespace Pos.Web.Features.PointOfSale.Port;

public interface IPaymentProcessor
{
    Task<PaymentResult> ProcessAsync(PaymentMethod method, decimal amount, CancellationToken ct = default);
}

public record PaymentResult(bool Success, string ReferenceNumber, string? ErrorMessage = null);
