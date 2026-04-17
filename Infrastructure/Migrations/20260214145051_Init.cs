using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    AddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.AddressId);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "ChatRooms",
                columns: table => new
                {
                    ChatRoomId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatRooms", x => x.ChatRoomId);
                });

            migrationBuilder.CreateTable(
                name: "Colors",
                columns: table => new
                {
                    ColorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HexCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colors", x => x.ColorId);
                });

            migrationBuilder.CreateTable(
                name: "Cpus",
                columns: table => new
                {
                    CpuId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CpuName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cpus", x => x.CpuId);
                });

            migrationBuilder.CreateTable(
                name: "MethodPayments",
                columns: table => new
                {
                    MethodPaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MethodPayments", x => x.MethodPaymentId);
                });

            migrationBuilder.CreateTable(
                name: "ProductTypes",
                columns: table => new
                {
                    TypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TypeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductTypes", x => x.TypeId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Rolename = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", precision: 5, scale: 2, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: true),
                    ColorId = table.Column<int>(type: "int", nullable: true),
                    CpuId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Colors_ColorId",
                        column: x => x.ColorId,
                        principalTable: "Colors",
                        principalColumn: "ColorId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Products_Cpus_CpuId",
                        column: x => x.CpuId,
                        principalTable: "Cpus",
                        principalColumn: "CpuId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_ProductTypes_TypeId",
                        column: x => x.TypeId,
                        principalTable: "ProductTypes",
                        principalColumn: "TypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Avatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Wallet = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductImages",
                columns: table => new
                {
                    ProductImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsMain = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductImages", x => x.ProductImageId);
                    table.ForeignKey(
                        name: "FK_ProductImages_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    CartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.CartId);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    ChatMessageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChatRoomId = table.Column<int>(type: "int", nullable: false),
                    SenderId = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.ChatMessageId);
                    table.ForeignKey(
                        name: "FK_ChatMessages_ChatRooms_ChatRoomId",
                        column: x => x.ChatRoomId,
                        principalTable: "ChatRooms",
                        principalColumn: "ChatRoomId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChatMessages_Users_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    ReadByUserIds = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TotalQuantity = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StatusPayment = table.Column<int>(type: "int", nullable: false),
                    StatusTransport = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderAddressId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Star = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewId);
                    table.ForeignKey(
                        name: "FK_Reviews_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserAddresses",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AddressId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAddresses", x => new { x.UserId, x.AddressId });
                    table.ForeignKey(
                        name: "FK_UserAddresses_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "AddressId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserAddresses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Wishlist",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wishlist", x => new { x.UserId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_Wishlist_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Wishlist_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    CartItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.CartItemId);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "CartId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MethodId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_Payments_MethodPayments_MethodId",
                        column: x => x.MethodId,
                        principalTable: "MethodPayments",
                        principalColumn: "MethodPaymentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "AddressId", "DetailAddress" },
                values: new object[,]
                {
                    { 1, "123 Đường Nguyễn Văn Linh, Quận 7, TP.HCM" },
                    { 2, "456 Đường Cầu Giấy, Hà Nội" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, null, "laptop" },
                    { 2, null, "mouse" },
                    { 3, null, "keyboard" },
                    { 4, null, "headphone" }
                });

            migrationBuilder.InsertData(
                table: "Colors",
                columns: new[] { "ColorId", "HexCode", "Name" },
                values: new object[,]
                {
                    { 1, null, "black" },
                    { 2, null, "white" },
                    { 3, null, "red" },
                    { 4, null, "blue" },
                    { 5, null, "green" },
                    { 6, null, "gray" },
                    { 7, null, "yellow" },
                    { 8, null, "pink" },
                    { 9, null, "purple" },
                    { 10, null, "orange" },
                    { 11, null, "silver" },
                    { 12, null, "gold" },
                    { 13, null, "brown" },
                    { 14, null, "cyan" },
                    { 15, null, "magenta" },
                    { 16, null, "lime" },
                    { 17, null, "teal" },
                    { 18, null, "navy" }
                });

            migrationBuilder.InsertData(
                table: "Cpus",
                columns: new[] { "CpuId", "CpuName" },
                values: new object[,]
                {
                    { 1, "Intel Core i5-12500H" },
                    { 2, "Intel Core i7-12700H" },
                    { 3, "Intel Core i9-12900H" },
                    { 4, "AMD Ryzen 5 6600H" },
                    { 5, "AMD Ryzen 7 6800H" },
                    { 6, "AMD Ryzen 9 6900HX" }
                });

            migrationBuilder.InsertData(
                table: "ProductTypes",
                columns: new[] { "TypeId", "TypeDescription", "TypeName" },
                values: new object[,]
                {
                    { 1, "thiết bị gaming", "gaming" },
                    { 2, "thiết bị văn phòng", "office" },
                    { 3, "laptop siêu nhẹ", "ultrabook" },
                    { 4, " thiết bị kết nối bluetooth", "bluetooth" },
                    { 5, "thiết bị kết nối có dây", "wired" },
                    { 6, "thiết bị kết nối không dây", "wireless" },
                    { 7, "thiết bị cơ (dành cho bàn phím và chuột)", "mechanical" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "Description", "Rolename" },
                values: new object[,]
                {
                    { "ADMIN", null, "Administrator" },
                    { "USER", null, "Customer" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "ColorId", "Company", "CpuId", "CreatedAt", "Description", "Discount", "ImageUrl", "Name", "Price", "Stock", "TypeId" },
                values: new object[,]
                {
                    { 1, 1, 11, "ASUS", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10m, null, "ASUS ROG Strix G15", 35000000m, 10, 1 },
                    { 2, 1, 1, "MSI", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5m, null, "MSI Katana GF66", 32000000m, 8, 1 },
                    { 3, 1, 6, "Dell", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7m, null, "Dell G15 5520", 33000000m, 12, 1 },
                    { 4, 1, 1, "Acer", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8m, null, "Acer Nitro 5", 29000000m, 15, 1 },
                    { 5, 1, 18, "Lenovo", 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6m, null, "Lenovo Legion 5", 34000000m, 9, 1 },
                    { 6, 1, 11, "Dell", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5m, null, "Dell XPS 13", 42000000m, 7, 3 },
                    { 7, 1, 11, "HP", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5m, null, "HP Spectre x360", 41000000m, 6, 3 },
                    { 8, 1, 12, "Apple", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 0m, null, "MacBook Air M2", 38000000m, 20, 2 },
                    { 20, 1, 6, "ASUS", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10m, null, "ASUS VivoBook 15", 18000000m, 30, 2 },
                    { 21, 2, 1, "Logitech", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Logitech G Pro X", 2500000m, 50, 6 },
                    { 22, 2, 1, "Razer", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Razer DeathAdder", 1800000m, 40, 5 },
                    { 23, 2, 6, "SteelSeries", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "SteelSeries Rival 3", 1200000m, 60, 5 },
                    { 24, 2, 6, "Logitech", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Logitech MX Master 3", 2900000m, 25, 4 },
                    { 25, 2, 1, "Corsair", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Corsair Harpoon", 1500000m, 35, 5 },
                    { 26, 3, 11, "Keychron", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Keychron K2", 2200000m, 30, 7 },
                    { 27, 3, 1, "Logitech", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Logitech G Pro Keyboard", 3000000m, 20, 7 },
                    { 28, 3, 1, "Razer", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Razer Huntsman Mini", 3500000m, 15, 7 },
                    { 29, 3, 9, "Akko", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Akko 3068B", 2000000m, 25, 7 },
                    { 30, 3, 1, "DareU", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "DareU EK87", 1300000m, 40, 7 },
                    { 31, 4, 1, "Sony", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Sony WH-1000XM5", 9000000m, 10, 4 },
                    { 32, 4, 6, "Bose", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Bose QC45", 8500000m, 12, 4 },
                    { 33, 4, 1, "HyperX", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "HyperX Cloud II", 3500000m, 25, 5 },
                    { 34, 4, 1, "Razer", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Razer BlackShark V2", 4200000m, 18, 5 },
                    { 35, 4, 4, "Logitech", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Logitech G733", 3800000m, 22, 6 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Avatar", "CreateAt", "Email", "Name", "Password", "PhoneNumber", "RoleId", "Status", "Username", "Wallet" },
                values: new object[] { 1, "avata.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "mastertu0s@gmail.com", "Master Tú", "Abcd.123", "0777821206", "USER", true, "tunquyen0s", 100000000m });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "CartId", "CreateAt", "UserId" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 });

            migrationBuilder.InsertData(
                table: "ProductImages",
                columns: new[] { "ProductImageId", "ImageUrl", "IsMain", "ProductId" },
                values: new object[,]
                {
                    { 1, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313342/6e7f1fc9-dc76-45fb-bfe0-6aa93540c71d.png", true, 1 },
                    { 2, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313324/51361d43-098b-4f01-9a3b-d19025251a05.png", false, 1 },
                    { 3, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313455/8c3e6431-ec53-41b4-86d9-833d1abb802f.png", true, 2 },
                    { 4, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313445/3ed5940a-5ef2-4f1a-ac3e-6e84dadd9126.png", false, 2 },
                    { 5, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313534/6ca069dd-e40b-40c0-866a-9bb8d0c971d0.png", true, 3 },
                    { 6, "", false, 3 },
                    { 7, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313592/58d754a1-7b11-4bb0-8ae8-7a58c0076a52.png", true, 4 },
                    { 8, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313589/040726c1-45f2-4e7a-86f9-42fab5886000.png", false, 4 },
                    { 9, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313658/3b72cbc6-8b52-4f0c-91d7-d974dee730ee.png", true, 5 },
                    { 10, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313624/9fc68fa6-7ce2-4dcd-87cb-c1f187322087.png", false, 5 },
                    { 11, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313725/16bbfdc8-9a7e-4b17-925e-43010530e752.png", true, 6 },
                    { 12, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313753/87a63317-b0c4-4791-b5bf-d96bc7fe5860.png", false, 6 },
                    { 13, "", true, 7 },
                    { 14, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313753/87a63317-b0c4-4791-b5bf-d96bc7fe5860.png", false, 7 },
                    { 15, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313872/d3277561-1dea-46b6-aa84-315a2a503d1b.png", true, 8 },
                    { 16, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313913/8a25911f-ef97-4231-865f-0451a0a159ec.png", false, 8 },
                    { 17, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313941/bed75978-58c3-4bae-83a0-a8f089941cc8.png", true, 20 },
                    { 18, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770313922/0f26e143-1119-4f2b-b396-37858c4285a6.png", false, 20 },
                    { 19, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314008/cc14eaea-d4d7-4d9e-acca-b04274c4ea4d.png", true, 21 },
                    { 20, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314086/13e68288-c8f1-497d-95a1-8b4690886bc4.png", false, 21 },
                    { 21, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314191/95e5c402-b0d8-40f0-ba05-5cc244debbe9.png", true, 22 },
                    { 22, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314148/f8fad9b6-d904-4458-bf9a-22b2450ffaeb.png", false, 22 },
                    { 23, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314213/c0def919-b3f9-405c-8b53-2708527910a1.png", true, 23 },
                    { 24, "", false, 23 },
                    { 25, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314254/4a4102c4-8a80-4506-bebf-dc2121744942.png", true, 24 },
                    { 26, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314279/e6e14a32-8a54-4262-818b-71ebafdaa07a.png", false, 24 },
                    { 27, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314802/73ce578c-47fe-42a0-bdee-80f3413ef38f.png", true, 25 },
                    { 28, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314814/c8e9ffd1-bee2-4c62-9398-be788da845fa.png", false, 25 },
                    { 29, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314935/4c8e5c62-0920-46d2-8723-74d66eb0e915.png", true, 26 },
                    { 30, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770314885/4dde134b-48da-4295-b2cf-17510b588504.png", false, 26 },
                    { 31, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315146/5f5ad332-2673-41bd-8d81-3c86795dbac5.png", true, 27 },
                    { 32, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315011/fc28a780-8c53-44d2-9020-ff1d517f839c.png", false, 27 },
                    { 33, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315056/9235e639-6480-4671-a1bf-bf281110ae76.png", true, 28 },
                    { 34, "", false, 28 },
                    { 35, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315152/2ce3d014-b578-465c-9e18-8a2a7ecf26f3.png", true, 29 },
                    { 36, "", false, 29 },
                    { 37, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315186/34774bd4-d166-4a42-b583-749c6b71fc15.png", true, 30 },
                    { 38, "", false, 30 },
                    { 39, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315328/32633cbc-c92e-4c06-bfca-2d454a299df0.png", true, 31 },
                    { 40, "", false, 31 },
                    { 41, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315450/4b5a9fe6-7292-4bf1-8128-3342078183b3.png", true, 32 },
                    { 42, "", false, 32 },
                    { 43, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315402/96c460c4-7f98-4f09-a1f9-b65753919ca7.png", true, 33 },
                    { 44, "", false, 33 },
                    { 45, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770315466/ac96d846-61ba-4d4d-87da-a73ec4440463.png", true, 34 },
                    { 46, "", false, 34 },
                    { 47, "https://res.cloudinary.com/dnvzobm4g/image/upload/v1770316876/1d6ef30d-950f-4a10-aa13-1c0a6e8cf822.png", true, 35 },
                    { 48, "", false, 35 }
                });

            migrationBuilder.InsertData(
                table: "UserAddresses",
                columns: new[] { "AddressId", "UserId" },
                values: new object[] { 1, 1 });

            migrationBuilder.InsertData(
                table: "CartItems",
                columns: new[] { "CartItemId", "CartId", "Price", "ProductId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 35000000m, 1, 1 },
                    { 2, 1, 2500000m, 21, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId",
                table: "CartItems",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ChatRoomId",
                table: "ChatMessages",
                column: "ChatRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SenderId",
                table: "ChatMessages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_MethodId",
                table: "Payments",
                column: "MethodId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId_IsMain",
                table: "ProductImages",
                columns: new[] { "ProductId", "IsMain" },
                unique: true,
                filter: "[IsMain] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ColorId",
                table: "Products",
                column: "ColorId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CpuId",
                table: "Products",
                column: "CpuId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_TypeId",
                table: "Products",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProductId",
                table: "Reviews",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAddresses_AddressId",
                table: "UserAddresses",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Wishlist_ProductId",
                table: "Wishlist",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "ProductImages");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "UserAddresses");

            migrationBuilder.DropTable(
                name: "Wishlist");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "ChatRooms");

            migrationBuilder.DropTable(
                name: "MethodPayments");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Addresses");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Colors");

            migrationBuilder.DropTable(
                name: "Cpus");

            migrationBuilder.DropTable(
                name: "ProductTypes");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
