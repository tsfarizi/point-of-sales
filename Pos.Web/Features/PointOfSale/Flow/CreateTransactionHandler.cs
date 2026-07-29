using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Port;

namespace Pos.Web.Features.PointOfSale.Flow;

public sealed class CreateTransactionHandler
{
    private readonly ITransactionRepository _transactionRepository;

    public CreateTransactionHandler(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<Transaction?> HandleAsync(CreateTransactionCommand command, CancellationToken ct = default)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            TransactionNumber = POSRules.GenerateTransactionNumber(),
            UserId = command.UserId,
            Status = TransactionStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _transactionRepository.AddAsync(transaction, ct);

        return transaction;
    }
}
