using Pos.Core.Shared;
using Pos.Web.Features.PointOfSale.Flow;
using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Port;

namespace Pos.Web.Features.TransactionHistory.Flow;

public class HandleTransactionCompleted : IEventHandler<TransactionCompletedEvent>
{
    private readonly ITransactionRecordRepository _repository;

    public HandleTransactionCompleted(ITransactionRecordRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(TransactionCompletedEvent @event, CancellationToken ct = default)
    {
        var record = new TransactionRecord
        {
            OriginalTransactionId = @event.TransactionId,
            TransactionNumber = @event.TransactionNumber,
            TotalAmount = @event.TotalAmount,
            AmountPaid = @event.AmountPaid,
            ChangeAmount = @event.ChangeAmount,
            PaymentMethod = @event.PaymentMethod.ToString(),
            ItemCount = @event.ItemCount,
            TransactionDate = @event.OccurredAt
        };

        await _repository.AddAsync(record, ct);
    }
}
