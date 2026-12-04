using FluentMigrator;
using Nop.Data;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Data;

[NopMigration("2026/12/04 13:26:00", "Misc.B2BPortal 1.30: store-mapped notices", MigrationProcessType.Update)]
public class UpgradeTo130Migration : Migration
{
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var tableName = NameCompatibilityManager.GetTableName(typeof(B2BNotice));
        if (!Schema.Table(tableName).Exists())
            Create.TableFor<B2BNotice>();
    }

    public override void Down()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(B2BNotice));
        if (Schema.Table(tableName).Exists())
            Delete.Table(tableName);
    }
}
