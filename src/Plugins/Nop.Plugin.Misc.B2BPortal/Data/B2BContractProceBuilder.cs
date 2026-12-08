using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Data;
public class B2BContractProceBuilder : NopEntityBuilder<B2BContractPrice>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.
            WithColumn(nameof(B2BContractPrice.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(B2BContractPrice.ProductId)).AsInt32().ForeignKey<Product>()
            .WithColumn(nameof(B2BContractPrice.StoreId)).AsInt32()
            .WithColumn(nameof(B2BContractPrice.Price)).AsDecimal(18, 4);
    }
}
