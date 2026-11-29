using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Demo.Accounts.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Birthdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Username = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Birthdate", "Name", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(1815, 12, 10, 0, 0, 0, DateTimeKind.Utc), "Ada Lovelace", "@ada" },
                    { 2, new DateTime(1912, 6, 23, 0, 0, 0, DateTimeKind.Utc), "Alan Turing", "@alan" },
                    { 3, new DateTime(1906, 12, 9, 0, 0, 0, DateTimeKind.Utc), "Grace Hopper", "@grace" },
                    { 4, new DateTime(1936, 8, 17, 0, 0, 0, DateTimeKind.Utc), "Margaret Hamilton", "@margaret" },
                    { 5, new DateTime(1941, 9, 9, 0, 0, 0, DateTimeKind.Utc), "Dennis Ritchie", "@dennis" },
                    { 6, new DateTime(1939, 11, 7, 0, 0, 0, DateTimeKind.Utc), "Barbara Liskov", "@barbara" },
                    { 7, new DateTime(1969, 12, 28, 0, 0, 0, DateTimeKind.Utc), "Linus Torvalds", "@linus" },
                    { 8, new DateTime(1938, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Donald Knuth", "@donald" },
                    { 9, new DateTime(1930, 5, 11, 0, 0, 0, DateTimeKind.Utc), "Edsger Dijkstra", "@edsger" },
                    { 10, new DateTime(1918, 8, 26, 0, 0, 0, DateTimeKind.Utc), "Katherine Johnson", "@katherine" },
                    { 11, new DateTime(1955, 6, 8, 0, 0, 0, DateTimeKind.Utc), "Tim Berners-Lee", "@tim" },
                    { 12, new DateTime(1932, 8, 4, 0, 0, 0, DateTimeKind.Utc), "Frances Allen", "@frances" },
                    { 13, new DateTime(1943, 2, 4, 0, 0, 0, DateTimeKind.Utc), "Ken Thompson", "@ken" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('\"Users\"', 'Id'), COALESCE((SELECT MAX(\"Id\") FROM \"Users\"), 1), true);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
