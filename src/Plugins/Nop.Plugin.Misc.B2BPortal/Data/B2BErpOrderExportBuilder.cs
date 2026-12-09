using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Orders;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Data;
public class B2BErpOrderExportBuilder : NopEntityBuilder<B2BErpOrderExport>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(B2BErpOrderExport.OrderId)).AsInt32().ForeignKey<Order>()
            .WithColumn(nameof(B2BErpOrderExport.ErpAccountNumber)).AsString(50).NotNullable()
            .WithColumn(nameof(B2BErpOrderExport.ErpOrderNumber)).AsString(50).Nullable()
            .WithColumn(nameof(B2BErpOrderExport.ErpStatus)).AsString(50).Nullable()
            .WithColumn(nameof(B2BErpOrderExport.TrackingNumber)).AsString(100).Nullable()
            .WithColumn(nameof(B2BErpOrderExport.LastError)).AsString(int.MaxValue).Nullable();



    }
}
