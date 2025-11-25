using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EatCraft.api.Migrations
{
    /// <inheritdoc />
    public partial class migrateProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Recipes",
                table: "Recipes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeIngredients",
                table: "RecipeIngredients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Preferences",
                table: "Preferences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Orders",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderItems",
                table: "OrderItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Foods",
                table: "Foods");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "tbl_user");

            migrationBuilder.RenameTable(
                name: "Recipes",
                newName: "tbl_recipes");

            migrationBuilder.RenameTable(
                name: "RecipeIngredients",
                newName: "tbl_recipe_ingredient");

            migrationBuilder.RenameTable(
                name: "Preferences",
                newName: "tbl_preference");

            migrationBuilder.RenameTable(
                name: "Orders",
                newName: "tbl_order");

            migrationBuilder.RenameTable(
                name: "OrderItems",
                newName: "tbl_order_item");

            migrationBuilder.RenameTable(
                name: "Foods",
                newName: "tbl_food");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "tbl_user",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "tbl_user",
                newName: "password");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "tbl_user",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "tbl_user",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tbl_user",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Steps",
                table: "tbl_recipes",
                newName: "steps");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tbl_recipes",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "CookingTime",
                table: "tbl_recipes",
                newName: "cooking_time");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "tbl_recipe_ingredient",
                newName: "quantity");

            migrationBuilder.RenameColumn(
                name: "Measurement",
                table: "tbl_recipe_ingredient",
                newName: "measurement");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tbl_recipe_ingredient",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RecipeId",
                table: "tbl_recipe_ingredient",
                newName: "recipe_id");

            migrationBuilder.RenameColumn(
                name: "IngredientId",
                table: "tbl_recipe_ingredient",
                newName: "ingredient_id");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "tbl_preference",
                newName: "type");

            migrationBuilder.RenameColumn(
                name: "Goals",
                table: "tbl_preference",
                newName: "goals");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tbl_preference",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "tbl_preference",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "tbl_order",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tbl_order",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "date",
                table: "tbl_order",
                newName: "order_date");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "tbl_order",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "tbl_order_item",
                newName: "quantity");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tbl_order_item",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "tbl_order_item",
                newName: "order_id");

            migrationBuilder.RenameColumn(
                name: "FoodId",
                table: "tbl_order_item",
                newName: "food_id");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "tbl_food",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "tbl_food",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "tbl_food",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tbl_food",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RecipeId",
                table: "tbl_food",
                newName: "recipe_id");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "tbl_user",
                type: "nvarchar(20)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "tbl_user",
                type: "nvarchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "tbl_user",
                type: "nvarchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "expired",
                table: "tbl_user",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_used",
                table: "tbl_user",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "otp",
                table: "tbl_user",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "measurement",
                table: "tbl_recipe_ingredient",
                type: "nvarchar(20)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "tbl_preference",
                type: "nvarchar(20)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "goals",
                table: "tbl_preference",
                type: "nvarchar(20)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "tbl_order",
                type: "nvarchar(20)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<double>(
                name: "price",
                table: "tbl_food",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "tbl_food",
                type: "nvarchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_user",
                table: "tbl_user",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_recipes",
                table: "tbl_recipes",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_recipe_ingredient",
                table: "tbl_recipe_ingredient",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_preference",
                table: "tbl_preference",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_order",
                table: "tbl_order",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_order_item",
                table: "tbl_order_item",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_food",
                table: "tbl_food",
                column: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_user",
                table: "tbl_user");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_recipes",
                table: "tbl_recipes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_recipe_ingredient",
                table: "tbl_recipe_ingredient");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_preference",
                table: "tbl_preference");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_order_item",
                table: "tbl_order_item");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_order",
                table: "tbl_order");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_food",
                table: "tbl_food");

            migrationBuilder.DropColumn(
                name: "expired",
                table: "tbl_user");

            migrationBuilder.DropColumn(
                name: "is_used",
                table: "tbl_user");

            migrationBuilder.DropColumn(
                name: "otp",
                table: "tbl_user");

            migrationBuilder.RenameTable(
                name: "tbl_user",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "tbl_recipes",
                newName: "Recipes");

            migrationBuilder.RenameTable(
                name: "tbl_recipe_ingredient",
                newName: "RecipeIngredients");

            migrationBuilder.RenameTable(
                name: "tbl_preference",
                newName: "Preferences");

            migrationBuilder.RenameTable(
                name: "tbl_order_item",
                newName: "OrderItems");

            migrationBuilder.RenameTable(
                name: "tbl_order",
                newName: "Orders");

            migrationBuilder.RenameTable(
                name: "tbl_food",
                newName: "Foods");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "Users",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "Users",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Users",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Users",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "steps",
                table: "Recipes",
                newName: "Steps");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Recipes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "cooking_time",
                table: "Recipes",
                newName: "CookingTime");

            migrationBuilder.RenameColumn(
                name: "quantity",
                table: "RecipeIngredients",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "measurement",
                table: "RecipeIngredients",
                newName: "Measurement");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "RecipeIngredients",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "recipe_id",
                table: "RecipeIngredients",
                newName: "RecipeId");

            migrationBuilder.RenameColumn(
                name: "ingredient_id",
                table: "RecipeIngredients",
                newName: "IngredientId");

            migrationBuilder.RenameColumn(
                name: "type",
                table: "Preferences",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "goals",
                table: "Preferences",
                newName: "Goals");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Preferences",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "Preferences",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "quantity",
                table: "OrderItems",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "OrderItems",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "order_id",
                table: "OrderItems",
                newName: "OrderId");

            migrationBuilder.RenameColumn(
                name: "food_id",
                table: "OrderItems",
                newName: "FoodId");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Orders",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Orders",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "Orders",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "order_date",
                table: "Orders",
                newName: "date");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "Foods",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Foods",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Foods",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Foods",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "recipe_id",
                table: "Foods",
                newName: "RecipeId");

            migrationBuilder.AlterColumn<int>(
                name: "Role",
                table: "Users",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)");

            migrationBuilder.AlterColumn<int>(
                name: "Measurement",
                table: "RecipeIngredients",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "Preferences",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)");

            migrationBuilder.AlterColumn<int>(
                name: "Goals",
                table: "Preferences",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Orders",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Foods",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Foods",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Recipes",
                table: "Recipes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeIngredients",
                table: "RecipeIngredients",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Preferences",
                table: "Preferences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderItems",
                table: "OrderItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Orders",
                table: "Orders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Foods",
                table: "Foods",
                column: "Id");
        }
    }
}
