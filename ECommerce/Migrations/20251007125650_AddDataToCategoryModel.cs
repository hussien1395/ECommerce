using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class AddDataToCategoryModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"insert into Categories (Name, Description, Status) values ('Mobiles', 'Nam tristique tortor eu pede.', 1);
                                   insert into Categories (Name, Description, Status) values ('Computers', 'Duis consequat dui nec nisi volutpat eleifend.', 1);
                                   insert into Categories (Name, Description, Status) values ('Laptops', 'Donec ut dolor.', 1);
                                   insert into Categories (Name, Description, Status) values ('Cameras', 'Nulla mollis molestie lorem.', 1);
                                   insert into Categories (Name, Description, Status) values ('Accessories', 'Vivamus in felis eu sapien cursus vestibulum.', 1);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"delete from Categories");
        }
    }
}
