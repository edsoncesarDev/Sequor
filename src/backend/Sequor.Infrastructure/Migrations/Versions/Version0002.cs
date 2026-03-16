using FluentMigrator;

namespace Sequor.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.SEED_DATA, "Add initial data.")]
public class Version0002 : ForwardOnlyMigration
{
    public override void Up()
    {
        Insert.IntoTable("Users").Row(new { Email = "teste@sequor.com.br", Name = "teste", InitialDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30) });

        Insert.IntoTable("Products").Row(new { ProductCode = "abc", ProductDescription = "xxx", Image = "0x000001", CycleTime = 30.3 });
        Insert.IntoTable("Products").Row(new { ProductCode = "def", ProductDescription = "yyy", Image = "0x00000", CycleTime = 45.5 });

        Insert.IntoTable("Orders").Row(new { OrderCode = "111", Quantity = 100.00, ProductCode = "abc" });
        Insert.IntoTable("Orders").Row(new { OrderCode = "222", Quantity = 200.00, ProductCode = "def" });

        Insert.IntoTable("Materials").Row(new { MaterialCode = "aaa", MaterialDescription = "desc1" });
        Insert.IntoTable("Materials").Row(new { MaterialCode = "bbb", MaterialDescription = "desc2" });
        Insert.IntoTable("Materials").Row(new { MaterialCode = "ccc", MaterialDescription = "desc3" });

        Insert.IntoTable("ProductMaterials").Row(new { ProductCode = "abc", MaterialCode = "aaa" });
        Insert.IntoTable("ProductMaterials").Row(new { ProductCode = "abc", MaterialCode = "bbb" });
        Insert.IntoTable("ProductMaterials").Row(new { ProductCode = "def", MaterialCode = "ccc" });
        Insert.IntoTable("ProductMaterials").Row(new { ProductCode = "def", MaterialCode = "bbb" });

        Insert.IntoTable("Productions").Row(
            new { 
                Email = "teste@sequor.com.br",
                OrderCode = "111",
                Date = DateTime.Now.AddDays(-2).AddHours(1).AddMinutes(10),
                Quantity = 1,
                MaterialCode = "aaa",
                CycleTime = 30.3M
            }
        );

        Insert.IntoTable("Productions").Row(
            new 
            {
                Email = "teste@sequor.com.br",
                OrderCode = "111",
                Date = DateTime.Now.AddDays(-1).AddHours(2).AddMinutes(11),
                Quantity = 50,
                MaterialCode = "aaa",
                CycleTime = 36.3M
            }
        );

        Insert.IntoTable("Productions").Row(
            new 
            {
                Email = "teste@sequor.com.br",
                OrderCode = "111",
                Date = DateTime.Now.AddDays(1).AddHours(3).AddMinutes(12),
                Quantity = 50,
                MaterialCode = "aaa",
                CycleTime = 120
            }
        );

        Insert.IntoTable("Productions").Row(
            new
            {
                Email = "teste@sequor.com.br",
                OrderCode = "111",
                Date = DateTime.Now.AddDays(2).AddHours(4).AddMinutes(13),
                Quantity = 50,
                MaterialCode = "aaa",
                CycleTime = 12
            }
        );
    }
}
