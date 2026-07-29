using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Port;

namespace Pos.Web.Features.PointOfSale.Adapter;

public class CashPaymentProcessor : IPaymentProcessor
{
    public Task<PaymentResult> ProcessAsync(PaymentMethod method, decimal amount, CancellationToken ct = default)
    {
        var referenceNumber = $"CASH-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..8]}";
        return Task.FromResult(new PaymentResult(true, referenceNumber));
    }
}
