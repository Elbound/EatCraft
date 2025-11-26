using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EatCraft.api.Migrations
{
    /// <inheritdoc />
    public partial class migrateCardinality : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Ingredients",
                table: "Ingredients");

            migrationBuilder.RenameTable(
                name: "Ingredients",
                newName: "tbl_ingredient");

            migrationBuilder.RenameColumn(
                name: "Source",
                table: "tbl_ingredient",
                newName: "source");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "tbl_ingredient",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "tbl_ingredient",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tbl_ingredient",
                newName: "id");

            migrationBuilder.AlterColumn<short>(
                name: "otp",
                table: "tbl_user",
                type: "smallint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "tbl_user",
                type: "nvarchar(10)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "tbl_ingredient",
                type: "nvarchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_ingredient",
                table: "tbl_ingredient",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_recipe_ingredient_ingredient_id",
                table: "tbl_recipe_ingredient",
                column: "ingredient_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_recipe_ingredient_recipe_id",
                table: "tbl_recipe_ingredient",
                column: "recipe_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_preference_user_id",
                table: "tbl_preference",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_order_item_food_id",
                table: "tbl_order_item",
                column: "food_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_order_item_order_id",
                table: "tbl_order_item",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_order_user_id",
                table: "tbl_order",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_food_recipe_id",
                table: "tbl_food",
                column: "recipe_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_food_tbl_recipes_recipe_id",
                table: "tbl_food",
                column: "recipe_id",
                principalTable: "tbl_recipes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_order_tbl_user_user_id",
                table: "tbl_order",
                column: "user_id",
                principalTable: "tbl_user",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_order_item_tbl_food_food_id",
                table: "tbl_order_item",
                column: "food_id",
                principalTable: "tbl_food",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_order_item_tbl_order_order_id",
                table: "tbl_order_item",
                column: "order_id",
                principalTable: "tbl_order",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_preference_tbl_user_user_id",
                table: "tbl_preference",
                column: "user_id",
                principalTable: "tbl_user",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_recipe_ingredient_tbl_ingredient_ingredient_id",
                table: "tbl_recipe_ingredient",
                column: "ingredient_id",
                principalTable: "tbl_ingredient",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_recipe_ingredient_tbl_recipes_recipe_id",
                table: "tbl_recipe_ingredient",
                column: "recipe_id",
                principalTable: "tbl_recipes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_food_tbl_recipes_recipe_id",
                table: "tbl_food");

            migrationBuilder.DropForeignKey(
                name: "FK_tbl_order_tbl_user_user_id",
                table: "tbl_order");

            migrationBuilder.DropForeignKey(
                name: "FK_tbl_order_item_tbl_food_food_id",
                table: "tbl_order_item");

            migrationBuilder.DropForeignKey(
                name: "FK_tbl_order_item_tbl_order_order_id",
                table: "tbl_order_item");

            migrationBuilder.DropForeignKey(
                name: "FK_tbl_preference_tbl_user_user_id",
                table: "tbl_preference");

            migrationBuilder.DropForeignKey(
                name: "FK_tbl_recipe_ingredient_tbl_ingredient_ingredient_id",
                table: "tbl_recipe_ingredient");

            migrationBuilder.DropForeignKey(
                name: "FK_tbl_recipe_ingredient_tbl_recipes_recipe_id",
                table: "tbl_recipe_ingredient");

            migrationBuilder.DropIndex(
                name: "IX_tbl_recipe_ingredient_ingredient_id",
                table: "tbl_recipe_ingredient");

            migrationBuilder.DropIndex(
                name: "IX_tbl_recipe_ingredient_recipe_id",
                table: "tbl_recipe_ingredient");

            migrationBuilder.DropIndex(
                name: "IX_tbl_preference_user_id",
                table: "tbl_preference");

            migrationBuilder.DropIndex(
                name: "IX_tbl_order_item_food_id",
                table: "tbl_order_item");

            migrationBuilder.DropIndex(
                name: "IX_tbl_order_item_order_id",
                table: "tbl_order_item");

            migrationBuilder.DropIndex(
                name: "IX_tbl_order_user_id",
                table: "tbl_order");

            migrationBuilder.DropIndex(
                name: "IX_tbl_food_recipe_id",
                table: "tbl_food");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_ingredient",
                table: "tbl_ingredient");

            migrationBuilder.RenameTable(
                name: "tbl_ingredient",
                newName: "Ingredients");

            migrationBuilder.RenameColumn(
                name: "source",
                table: "Ingredients",
                newName: "Source");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Ingredients",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Ingredients",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Ingredients",
                newName: "Id");

            migrationBuilder.AlterColumn<long>(
                name: "otp",
                table: "tbl_user",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "tbl_user",
                type: "nvarchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Ingredients",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ingredients",
                table: "Ingredients",
                column: "Id");
        }
    }
}
