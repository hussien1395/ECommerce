using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class AddDataToBrandModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"insert into Brands (Name, Description, Status) values ('Apple', 'Vestibulum ac est lacinia nisi venenatis tristique.', 1);
                                   insert into Brands (Name, Description, Status) values ('Samsung', 'Mauris enim leo, rhoncus sed, vestibulum sit amet, cursus id, turpis.', 0);
                                   insert into Brands (Name, Description, Status) values ('Oppo', 'Fusce posuere felis sed lacus.', 1);
                                   insert into Brands (Name, Description, Status) values ('Dell', 'Mauris sit amet eros.', 1);
                                   insert into Brands (Name, Description, Status) values ('Apple', 'Nulla nisl.', 1);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"delete from Brands");
        }
    }
}
