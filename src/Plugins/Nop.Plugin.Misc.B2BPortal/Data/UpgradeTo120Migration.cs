using FluentMigrator;
using Nop.Data;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Data;

[NopMigration("2026/12/03 11:24:00", "Misc.B2BPortal base schema", MigrationProcessType.Update)]
public class UpgradeTo120Migration : Migration
{
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var tableName = NameCompatibilityManager.GetTableName(typeof(B2BCustomerAccount));
        if (!Schema.Table(tableName).Exists())
            Create.TableFor<B2BCustomerAccount>();
    }

    public override void Down()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(B2BCustomerAccount));
        if (Schema.Table(tableName).Exists())
            Delete.Table(tableName);
    }
}
