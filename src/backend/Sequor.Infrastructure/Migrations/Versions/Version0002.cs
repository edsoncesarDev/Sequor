using FluentMigrator;

namespace Sequor.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.SEED_DATA, "Add initial data.")]
public class Version0002 : ForwardOnlyMigration
{
    public override void Up()
    {
        Insert.IntoTable("Users").Row(new { Email = "teste@sequor.com.br", Name = "teste", InitialDate = DateTime.Now, EndDate = DateTime.Now.AddDays(30) });

        Insert.IntoTable("Products").Row(new { ProductCode = "BAT-60AH", ProductDescription = "Bateria Automotiva 60Ah", Image = "0x000001", CycleTime = 30.3 });
        Insert.IntoTable("Products").Row(new { ProductCode = "BAT-75AH", ProductDescription = "Bateria Automotiva 75Ah", Image = "0x00000", CycleTime = 45.5 });

        Insert.IntoTable("Orders").Row(new { OrderCode = "ORD-001", Quantity = 100.00, ProductCode = "BAT-60AH" });
        Insert.IntoTable("Orders").Row(new { OrderCode = "ORD-002", Quantity = 200.00, ProductCode = "BAT-75AH" });

        Insert.IntoTable("Materials").Row(new { MaterialCode = "CHPL-001", MaterialDescription = "Chapa de Chumbo" });
        Insert.IntoTable("Materials").Row(new { MaterialCode = "SEP-001", MaterialDescription = "Separador Microporoso" });
        Insert.IntoTable("Materials").Row(new { MaterialCode = "ELE-001", MaterialDescription = "Eletrólito Ácido Sulfúrico" });

        Insert.IntoTable("ProductMaterials").Row(new { ProductCode = "BAT-60AH", MaterialCode = "CHPL-001" });
        Insert.IntoTable("ProductMaterials").Row(new { ProductCode = "BAT-60AH", MaterialCode = "SEP-001" });
        Insert.IntoTable("ProductMaterials").Row(new { ProductCode = "BAT-75AH", MaterialCode = "ELE-001" });
        Insert.IntoTable("ProductMaterials").Row(new { ProductCode = "BAT-75AH", MaterialCode = "SEP-001" });
        
    }
}
