using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sol.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class setEmployeetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dependents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ESSN = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    Dependent_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Sex = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Bdate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dependents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Dnum = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Start_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SSN = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    ProjectsPnumber = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Dnum);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    SSN = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    Fname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Lname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepartmentDnum = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.SSN);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentDnum",
                        column: x => x.DepartmentDnum,
                        principalTable: "Departments",
                        principalColumn: "Dnum");
                });

            migrationBuilder.CreateTable(
                name: "DependentEmployee",
                columns: table => new
                {
                    DependentsId = table.Column<int>(type: "int", nullable: false),
                    EmployeesSSN = table.Column<string>(type: "nvarchar(9)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DependentEmployee", x => new { x.DependentsId, x.EmployeesSSN });
                    table.ForeignKey(
                        name: "FK_DependentEmployee_Dependents_DependentsId",
                        column: x => x.DependentsId,
                        principalTable: "Dependents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DependentEmployee_Employees_EmployeesSSN",
                        column: x => x.EmployeesSSN,
                        principalTable: "Employees",
                        principalColumn: "SSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Pnumber = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Plocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeSSN = table.Column<string>(type: "nvarchar(9)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Pnumber);
                    table.ForeignKey(
                        name: "FK_Projects_Employees_EmployeeSSN",
                        column: x => x.EmployeeSSN,
                        principalTable: "Employees",
                        principalColumn: "SSN");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_ProjectsPnumber",
                table: "Departments",
                column: "ProjectsPnumber");

            migrationBuilder.CreateIndex(
                name: "IX_DependentEmployee_EmployeesSSN",
                table: "DependentEmployee",
                column: "EmployeesSSN");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentDnum",
                table: "Employees",
                column: "DepartmentDnum");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_EmployeeSSN",
                table: "Projects",
                column: "EmployeeSSN");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Projects_ProjectsPnumber",
                table: "Departments",
                column: "ProjectsPnumber",
                principalTable: "Projects",
                principalColumn: "Pnumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Projects_ProjectsPnumber",
                table: "Departments");

            migrationBuilder.DropTable(
                name: "DependentEmployee");

            migrationBuilder.DropTable(
                name: "Dependents");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
