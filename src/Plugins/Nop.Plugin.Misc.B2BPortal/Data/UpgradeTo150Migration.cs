using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentMigrator;
using Nop.Data;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Data;
[NopMigration("2026/12/07 14:00:00", "Misc.B2BPortal 150: contact pricing", MigrationProcessType.Update)]
public class UpgradeTo150Migration : Migration
{
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var tableName = NameCompatibilityManager.GetTableName(typeof(B2BContractPrice));
        if (!Schema.Table(tableName).Exists())
            Create.TableFor<B2BContractPrice>();
    }

    public override void Down()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(B2BContractPrice));
        if (Schema.Table(tableName).Exists())
            Delete.Table(tableName);
    }
}
