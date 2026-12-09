using FluentMigrator;
using Nop.Data;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Data;

[NopMigration("2026/12/09 16:52:00", "Misc.B2BPortal 1.70: ERP order export", MigrationProcessType.Update)]
public class UpgradeTo170Migration : Migration
{
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var tableName = NameCompatibilityManager.GetTableName(typeof(B2BErpOrderExport));
        if (!Schema.Table(tableName).Exists())
            Create.TableFor<B2BErpOrderExport>();
    }

    public override void Down()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(B2BErpOrderExport));
        if (Schema.Table(tableName).Exists())
            Delete.Table(tableName);
    }    
}
