using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projeto.Migrations
{
    /// <inheritdoc />
    public partial class PopularActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Actives(CategoryId,NameActive,Nserie,ImgUrl,GeneratorId,DateCreated,LastUpdate) VALUES (1, 'Computador HP', '123456789', 'https://br-media.hptiendaenlinea.com/catalog/product/cache/314dec89b3219941707ad62ccc90e585/9/5/957J9LA-1_T1733773352.png', NEWID(), GETDATE(), GETDATE())");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Actives");
        }
    }
}
