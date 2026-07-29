using Pos.Web.Features.StockManagement.Core;

namespace Pos.Web.Features.StockManagement.Flow;

public record GetStockQuery(bool LowStockOnly = false);
