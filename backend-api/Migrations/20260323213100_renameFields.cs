using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendApi.Migrations
{
    /// <inheritdoc />
    public partial class renameFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Interactions_NewsArticles_NewsArticleId",
                table: "Interactions");

            migrationBuilder.RenameColumn(
                name: "NewsArticleId",
                table: "Interactions",
                newName: "NewsId");

            migrationBuilder.RenameIndex(
                name: "IX_Interactions_NewsArticleId",
                table: "Interactions",
                newName: "IX_Interactions_NewsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Interactions_NewsArticles_NewsId",
                table: "Interactions",
                column: "NewsId",
                principalTable: "NewsArticles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Interactions_NewsArticles_NewsId",
                table: "Interactions");

            migrationBuilder.RenameColumn(
                name: "NewsId",
                table: "Interactions",
                newName: "NewsArticleId");

            migrationBuilder.RenameIndex(
                name: "IX_Interactions_NewsId",
                table: "Interactions",
                newName: "IX_Interactions_NewsArticleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Interactions_NewsArticles_NewsArticleId",
                table: "Interactions",
                column: "NewsArticleId",
                principalTable: "NewsArticles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
