using FluentMigrator;

namespace Sequor.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.CREATE_TABLES, "Create initial database tables.")]
public class Version0001 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("Orders")
           .WithColumn("OrderCode").AsString(50).PrimaryKey()
           .WithColumn("Quantity").AsDecimal(18, 2).NotNullable()
           .WithColumn("ProductCode").AsString(50).NotNullable();

        Create.Table("Products")
            .WithColumn("ProductCode").AsString(50).PrimaryKey()
            .WithColumn("ProductDescription").AsString(50).NotNullable()
            .WithColumn("Image").AsString(500).NotNullable()
            .WithColumn("CycleTime").AsDecimal(18, 2).NotNullable();

        Create.Table("Materials")
            .WithColumn("MaterialCode").AsString(50).PrimaryKey()
            .WithColumn("MaterialDescription").AsString(500).NotNullable();

        Create.Table("ProductMaterials")
            .WithColumn("ProductCode").AsString(50).PrimaryKey("PK_ProductMaterial")
            .WithColumn("MaterialCode").AsString(50).PrimaryKey("PK_ProductMaterial");

        Create.Table("Users")
            .WithColumn("Email").AsString(100).PrimaryKey()
            .WithColumn("Name").AsString(50).NotNullable()
            .WithColumn("InitialDate").AsDateTime().NotNullable()
            .WithColumn("EndDate").AsDateTime().Nullable();

        Create.Table("Productions")
            .WithColumn("Id").AsInt64().Identity().PrimaryKey("PK_Production")
            .WithColumn("Email").AsString(100).PrimaryKey("PK_Production")
            .WithColumn("OrderCode").AsString(50).PrimaryKey("PK_Production")
            .WithColumn("Date").AsDateTime().PrimaryKey("PK_Production")
            .WithColumn("Quantity").AsDecimal(18, 2).NotNullable()
            .WithColumn("MaterialCode").AsString(50).NotNullable()
            .WithColumn("CycleTime").AsDecimal(18, 2).NotNullable();
    }
}
