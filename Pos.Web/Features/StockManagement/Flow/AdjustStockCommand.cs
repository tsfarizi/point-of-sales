using Pos.Web.Features.StockManagement.Core;

namespace Pos.Web.Features.StockManagement.Flow;

public record AdjustStockCommand(Guid StockId, MovementType Type, int Quantity, string Reason);
