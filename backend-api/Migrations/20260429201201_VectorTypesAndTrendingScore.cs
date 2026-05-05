using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Pgvector;

#nullable disable

namespace BackendApi.Migrations
{
    /// <inheritdoc />
    public partial class VectorTypesAndTrendingScore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.DropColumn(name: "ShortTermEmbedding", table: "UserInterestProfiles");
            migrationBuilder.DropColumn(name: "LongTermEmbedding",  table: "UserInterestProfiles");
            migrationBuilder.DropColumn(name: "TagEmbedding",       table: "RawTags");
            migrationBuilder.DropColumn(name: "PostEmbedding",      table: "Posts");
            migrationBuilder.DropColumn(name: "TagEmbedding",       table: "KeyTags");
            migrationBuilder.DropColumn(name: "TagEmbedding",       table: "ClusterTags");

            migrationBuilder.AddColumn<Vector>(
                name: "ShortTermEmbedding", table: "UserInterestProfiles",
                type: "vector", nullable: true);
            migrationBuilder.AddColumn<Vector>(
                name: "LongTermEmbedding", table: "UserInterestProfiles",
                type: "vector", nullable: true);
            migrationBuilder.AddColumn<Vector>(
                name: "TagEmbedding", table: "RawTags",
                type: "vector", nullable: true);
            migrationBuilder.AddColumn<Vector>(
                name: "PostEmbedding", table: "Posts",
                type: "vector", nullable: true);
            migrationBuilder.AddColumn<Vector>(
                name: "TagEmbedding", table: "KeyTags",
                type: "vector", nullable: true);
            migrationBuilder.AddColumn<Vector>(
                name: "TagEmbedding", table: "ClusterTags",
                type: "vector", nullable: true);

            migrationBuilder.CreateTable(
                name: "PostTrendingScores",
                columns: table => new
                {
                    PostId = table.Column<int>(type: "integer", nullable: false),
                    Score = table.Column<double>(type: "double precision", nullable: false),
                    ComputedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostTrendingScores", x => x.PostId);
                    table.ForeignKey(
                        name: "FK_PostTrendingScores_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PostTrendingScores");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.DropColumn(name: "ShortTermEmbedding", table: "UserInterestProfiles");
            migrationBuilder.DropColumn(name: "LongTermEmbedding",  table: "UserInterestProfiles");
            migrationBuilder.DropColumn(name: "TagEmbedding",       table: "RawTags");
            migrationBuilder.DropColumn(name: "PostEmbedding",      table: "Posts");
            migrationBuilder.DropColumn(name: "TagEmbedding",       table: "KeyTags");
            migrationBuilder.DropColumn(name: "TagEmbedding",       table: "ClusterTags");

            migrationBuilder.AddColumn<string>(
                name: "ShortTermEmbedding", table: "UserInterestProfiles",
                type: "text", nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "LongTermEmbedding", table: "UserInterestProfiles",
                type: "text", nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "TagEmbedding", table: "RawTags",
                type: "text", nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "PostEmbedding", table: "Posts",
                type: "text", nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "TagEmbedding", table: "KeyTags",
                type: "text", nullable: true);
            migrationBuilder.AddColumn<string>(
                name: "TagEmbedding", table: "ClusterTags",
                type: "text", nullable: true);
        }
    }
}
