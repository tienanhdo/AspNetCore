using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class initialdatabase1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Application_Claim",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application_Claim", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Application_Role",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeColor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Application_UserClaim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application_UserClaim", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Application_UserLogin",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application_UserLogin", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Company",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Company", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Module",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Module", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Position",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: true),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Position", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Setting",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Setting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Application_RoleClaim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application_RoleClaim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Application_RoleClaim_Application_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Application_Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Office",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Office", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemAdministration_Office_SystemAdministration_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "SystemAdministration_Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Page",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Page", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemAdministration_Page_SystemAdministration_Module_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "SystemAdministration_Module",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Team",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Team", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemAdministration_Team_SystemAdministration_Office_OfficeId",
                        column: x => x.OfficeId,
                        principalTable: "SystemAdministration_Office",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Menu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    PageId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Menu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemAdministration_Menu_SystemAdministration_Menu_ParentId",
                        column: x => x.ParentId,
                        principalTable: "SystemAdministration_Menu",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SystemAdministration_Menu_SystemAdministration_Page_PageId",
                        column: x => x.PageId,
                        principalTable: "SystemAdministration_Page",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SystemAdministration_Menu_SystemAdministration_Page_PageId1",
                        column: x => x.PageId1,
                        principalTable: "SystemAdministration_Page",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SystemAdministration_Permission",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id bảng, khóa chính"),
                    PageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Xóa mềm"),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày tạo"),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người tạo"),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày cập nhật"),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true, comment: "Mã người cập nhật")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemAdministration_Permission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemAdministration_Permission_SystemAdministration_Page_PageId",
                        column: x => x.PageId,
                        principalTable: "SystemAdministration_Page",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Application_User",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSuperAdmin = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFirstLogin = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Birthdate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Avatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeamId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Application_User_SystemAdministration_Position_PositionId",
                        column: x => x.PositionId,
                        principalTable: "SystemAdministration_Position",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Application_User_SystemAdministration_Team_TeamId",
                        column: x => x.TeamId,
                        principalTable: "SystemAdministration_Team",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Application_UserRole",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application_UserRole", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_Application_UserRole_Application_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Application_Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Application_UserRole_Application_User_UserId",
                        column: x => x.UserId,
                        principalTable: "Application_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Application_UserToken",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CREATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_BY = table.Column<Guid>(type: "uniqueidentifier", maxLength: 16, nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application_UserToken", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_Application_UserToken_Application_User_UserId",
                        column: x => x.UserId,
                        principalTable: "Application_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Application_RoleClaim_RoleId",
                table: "Application_RoleClaim",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Application_User_PositionId",
                table: "Application_User",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_Application_User_TeamId",
                table: "Application_User",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Application_UserRole_RoleId",
                table: "Application_UserRole",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemAdministration_Menu_PageId",
                table: "SystemAdministration_Menu",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemAdministration_Menu_PageId1",
                table: "SystemAdministration_Menu",
                column: "PageId1");

            migrationBuilder.CreateIndex(
                name: "IX_SystemAdministration_Menu_ParentId",
                table: "SystemAdministration_Menu",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemAdministration_Office_CompanyId",
                table: "SystemAdministration_Office",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemAdministration_Page_ModuleId",
                table: "SystemAdministration_Page",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemAdministration_Permission_PageId",
                table: "SystemAdministration_Permission",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemAdministration_Team_OfficeId",
                table: "SystemAdministration_Team",
                column: "OfficeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Application_Claim");

            migrationBuilder.DropTable(
                name: "Application_RoleClaim");

            migrationBuilder.DropTable(
                name: "Application_UserClaim");

            migrationBuilder.DropTable(
                name: "Application_UserLogin");

            migrationBuilder.DropTable(
                name: "Application_UserRole");

            migrationBuilder.DropTable(
                name: "Application_UserToken");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Menu");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Permission");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Setting");

            migrationBuilder.DropTable(
                name: "Application_Role");

            migrationBuilder.DropTable(
                name: "Application_User");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Page");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Position");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Team");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Module");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Office");

            migrationBuilder.DropTable(
                name: "SystemAdministration_Company");
        }
    }
}
