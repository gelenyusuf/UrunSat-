using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Mig1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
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
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShippingAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PriceOfOrder = table.Column<decimal>(type: "money", nullable: false),
                    AppUserID = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_AppUserID",
                        column: x => x.AppUserID,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Profiles",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profiles", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Profiles_AspNetUsers_ID",
                        column: x => x.ID,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "money", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnitsInStock = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "Categories",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "OrderDetail",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "money", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetail", x => new { x.OrderID, x.ProductID });
                    table.ForeignKey(
                        name: "FK_OrderDetail_Orders_OrderID",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetail_Products_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { 1, "8f63e753-b176-41b4-8a6d-465a43e878a9", "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedDate", "DeletedDate", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 1, 0, "a684d9fe-242b-409e-9847-aededd30141b", new DateTime(2025, 10, 12, 6, 20, 55, 888, DateTimeKind.Utc).AddTicks(3066), null, "yusuf@gmail.com", true, false, null, null, "YUSUF@GMAIL.COM", "YSF123", "AQAAAAIAAYagAAAAEHKsPmNyVo46MDLc1W+xJTDp8H0GR8GjPSHc1dZYIlmTSM41x1zoc/onXi6V7sUe0w==", null, false, "530c50ac-a000-4c6b-b21d-151d44e15861", 1, false, "ysf123" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "ID", "CategoryName", "CreatedDate", "DeletedDate", "Description", "ModifiedDate", "Status" },
                values: new object[,]
                {
                    { 1, "Kids", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(90), null, "Vel dağılımı salladı çorba non sandalye voluptate adipisci masaya gülüyorum.", null, 1 },
                    { 2, "Grocery", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(629), null, "Ekşili cezbelendi aut veniam göze biber çıktılar teldeki mıknatıslı bahar.", null, 1 },
                    { 3, "Baby", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(733), null, "Çakıl voluptatem nesciunt oldular praesentium explicabo sokaklarda totam telefonu quis.", null, 1 },
                    { 4, "Sports", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(856), null, "Sequi odit ullam orta beatae çarpan beatae öyle göze sunt.", null, 1 },
                    { 5, "Toys", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(943), null, "Cezbelendi dergi göze nemo magnam koştum vel ducimus balıkhaneye incidunt.", null, 1 },
                    { 6, "Baby", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1033), null, "Amet voluptas voluptatum ötekinden numquam de dergi voluptatem minima beatae.", null, 1 },
                    { 7, "Industrial", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1116), null, "Dicta adanaya sandalye otobüs salladı quis consequatur kulu gül koştum.", null, 1 },
                    { 8, "Beauty", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1205), null, "Sarmal adanaya eaque sit açılmadan dicta sıradanlıktan aut masaya vel.", null, 1 },
                    { 9, "Sports", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1286), null, "Veritatis eaque yazın yazın sit beatae quis voluptatem dergi et.", null, 1 },
                    { 10, "Jewelery", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1363), null, "Tv quae quaerat ipsum consequatur hesap umut ab eum patlıcan.", null, 1 },
                    { 11, "Baby", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1447), null, "Dolore et otobüs dağılımı bilgisayarı filmini dolores sandalye koyun voluptatem.", null, 1 },
                    { 12, "Tools", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1536), null, "Mi ut dignissimos sıfat dignissimos nostrum ama sit layıkıyla accusantium.", null, 1 },
                    { 13, "Games", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1623), null, "Aperiam sequi sit sed magnam neque illo dolore ea duyulmamış.", null, 1 },
                    { 14, "Baby", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1705), null, "Dışarı reprehenderit kulu ipsum karşıdakine veritatis quia dolores dolor suscipit.", null, 1 },
                    { 15, "Health", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1782), null, "Ki düşünüyor quis velit çakıl incidunt yazın sevindi aliquam yapacakmış.", null, 1 },
                    { 16, "Toys", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1860), null, "Nesciunt veritatis yapacakmış dağılımı suscipit dolorem sevindi consequatur ea praesentium.", null, 1 },
                    { 17, "Computers", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(1941), null, "Modi cezbelendi gitti aliquam çorba adipisci vitae kulu bahar consequuntur.", null, 1 },
                    { 18, "Home", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2018), null, "Sandalye praesentium ducimus voluptatum gülüyorum için tempora et aliquam sed.", null, 1 },
                    { 19, "Music", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2090), null, "Nihil sokaklarda numquam tv ut düşünüyor ki tv mutlu batarya.", null, 1 },
                    { 20, "Electronics", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2164), null, "Voluptate blanditiis gördüm gülüyorum çorba reprehenderit mıknatıslı domates voluptate gördüm.", null, 1 },
                    { 21, "Tools", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2245), null, "Layıkıyla gülüyorum totam kapının domates voluptatem odio fugit kapının duyulmamış.", null, 1 },
                    { 22, "Automotive", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2318), null, "Teldeki esse ipsa biber koştum mutlu sokaklarda alias quis ötekinden.", null, 1 },
                    { 23, "Sports", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2395), null, "Ut aspernatur domates architecto uzattı ex ut telefonu dignissimos çıktılar.", null, 1 },
                    { 24, "Automotive", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2469), null, "Rem lakin esse qui fugit gitti veniam adipisci voluptas domates.", null, 1 },
                    { 25, "Games", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2550), null, "Masanın suscipit consequatur aliquid nesciunt cesurca voluptatem laboriosam koşuyorlar domates.", null, 1 },
                    { 26, "Electronics", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2628), null, "Ki incidunt duyulmamış telefonu neque ipsa commodi quam bilgisayarı kulu.", null, 1 },
                    { 27, "Shoes", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2698), null, "Sıfat kalemi inventore salladı balıkhaneye mutlu sarmal ut domates aut.", null, 1 },
                    { 28, "Grocery", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2772), null, "Çorba dicta okuma çıktılar cesurca makinesi vitae dergi dışarı commodi.", null, 1 },
                    { 29, "Tools", new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(2850), null, "Consequuntur dolayı veritatis enim aspernatur aspernatur doğru voluptatem ama corporis.", null, 1 }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { 1, 1 });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ID", "CategoryID", "CreatedDate", "DeletedDate", "ImagePath", "ModifiedDate", "ProductName", "Status", "UnitPrice", "UnitsInStock" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(3015), null, "http://lorempixel.com/640/480/nightlife", null, "Licensed Fresh Tuna", 1, 139.21m, 100 },
                    { 2, 2, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(3404), null, "http://lorempixel.com/640/480/nightlife", null, "Refined Rubber Chair", 1, 104.18m, 100 },
                    { 3, 3, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(3507), null, "http://lorempixel.com/640/480/nightlife", null, "Licensed Cotton Salad", 1, 215.10m, 100 },
                    { 4, 4, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(3604), null, "http://lorempixel.com/640/480/nightlife", null, "Practical Wooden Shoes", 1, 252.58m, 100 },
                    { 5, 5, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(3690), null, "http://lorempixel.com/640/480/nightlife", null, "Licensed Rubber Pizza", 1, 938.15m, 100 },
                    { 6, 6, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(3778), null, "http://lorempixel.com/640/480/nightlife", null, "Sleek Wooden Ball", 1, 112.98m, 100 },
                    { 7, 7, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(3865), null, "http://lorempixel.com/640/480/nightlife", null, "Licensed Frozen Shoes", 1, 769.96m, 100 },
                    { 8, 8, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(3949), null, "http://lorempixel.com/640/480/nightlife", null, "Refined Wooden Bike", 1, 986.64m, 100 },
                    { 9, 9, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4043), null, "http://lorempixel.com/640/480/nightlife", null, "Incredible Cotton Chips", 1, 767.11m, 100 },
                    { 10, 10, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4126), null, "http://lorempixel.com/640/480/nightlife", null, "Incredible Steel Chips", 1, 351.05m, 100 },
                    { 11, 11, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4211), null, "http://lorempixel.com/640/480/nightlife", null, "Ergonomic Rubber Sausages", 1, 134.97m, 100 },
                    { 12, 12, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4293), null, "http://lorempixel.com/640/480/nightlife", null, "Fantastic Frozen Pizza", 1, 545.44m, 100 },
                    { 13, 13, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4387), null, "http://lorempixel.com/640/480/nightlife", null, "Intelligent Cotton Chair", 1, 972.80m, 100 },
                    { 14, 14, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4470), null, "http://lorempixel.com/640/480/nightlife", null, "Refined Plastic Towels", 1, 459.25m, 100 },
                    { 15, 15, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4552), null, "http://lorempixel.com/640/480/nightlife", null, "Incredible Metal Bacon", 1, 523.57m, 100 },
                    { 16, 16, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4637), null, "http://lorempixel.com/640/480/nightlife", null, "Gorgeous Soft Towels", 1, 113.43m, 100 },
                    { 17, 17, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4718), null, "http://lorempixel.com/640/480/nightlife", null, "Fantastic Soft Sausages", 1, 779.00m, 100 },
                    { 18, 18, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4814), null, "http://lorempixel.com/640/480/nightlife", null, "Small Metal Chips", 1, 903.69m, 100 },
                    { 19, 19, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4897), null, "http://lorempixel.com/640/480/nightlife", null, "Incredible Steel Table", 1, 993.43m, 100 },
                    { 20, 20, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(4980), null, "http://lorempixel.com/640/480/nightlife", null, "Handcrafted Soft Shoes", 1, 114.16m, 100 },
                    { 21, 21, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5063), null, "http://lorempixel.com/640/480/nightlife", null, "Small Granite Bacon", 1, 344.62m, 100 },
                    { 22, 22, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5156), null, "http://lorempixel.com/640/480/nightlife", null, "Tasty Rubber Pants", 1, 389.31m, 100 },
                    { 23, 23, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5238), null, "http://lorempixel.com/640/480/nightlife", null, "Practical Rubber Bike", 1, 114.97m, 100 },
                    { 24, 24, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5319), null, "http://lorempixel.com/640/480/nightlife", null, "Licensed Granite Table", 1, 960.23m, 100 },
                    { 25, 25, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5401), null, "http://lorempixel.com/640/480/nightlife", null, "Refined Concrete Table", 1, 277.78m, 100 },
                    { 26, 26, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5489), null, "http://lorempixel.com/640/480/nightlife", null, "Sleek Frozen Shirt", 1, 830.84m, 100 },
                    { 27, 27, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5571), null, "http://lorempixel.com/640/480/nightlife", null, "Gorgeous Rubber Table", 1, 434.32m, 100 },
                    { 28, 28, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5651), null, "http://lorempixel.com/640/480/nightlife", null, "Practical Metal Keyboard", 1, 300.64m, 100 },
                    { 29, 29, new DateTime(2025, 10, 12, 6, 20, 55, 962, DateTimeKind.Utc).AddTicks(5732), null, "http://lorempixel.com/640/480/nightlife", null, "Handcrafted Granite Bike", 1, 173.62m, 100 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetail_ProductID",
                table: "OrderDetail",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AppUserID",
                table: "Orders",
                column: "AppUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryID",
                table: "Products",
                column: "CategoryID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "OrderDetail");

            migrationBuilder.DropTable(
                name: "Profiles");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
