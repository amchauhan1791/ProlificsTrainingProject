using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Customers;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Data;
public class B2BCustomerAccountBuilder : NopEntityBuilder<B2BCustomerAccount>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            //deleting a customer deletes the account row (cascade is the default rule)
            .WithColumn(nameof(B2BCustomerAccount.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(B2BCustomerAccount.StoreId)).AsInt32()
            .WithColumn(nameof(B2BCustomerAccount.ERPAccountNumber)).AsString(50).NotNullable()
            .WithColumn(nameof(B2BCustomerAccount.CreditLimit)).AsDecimal(18, 4)
            .WithColumn(nameof(B2BCustomerAccount.LastSyncOnUtc)).AsDateTime2().Nullable();
    }
}
