using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212133526_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ActiveIngredients",
            columns: table => new
            {
                ActiveIngredient_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Ingredient_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActiveIngredients", x => x.ActiveIngredient_id);
            });

        migrationBuilder.CreateTable(
            name: "Branches",
            columns: table => new
            {
                branch_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                branch_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Branches", x => x.branch_id);
            });

        migrationBuilder.CreateTable(
            name: "Companies",
            columns: table => new
            {
                Id_comp = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Companies", x => x.Id_comp);
            });

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                customer_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                full_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Phone2 = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.customer_id);
            });

        migrationBuilder.CreateTable(
            name: "Diseases",
            columns: table => new
            {
                Disease_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Diseases", x => x.Disease_id);
            });

        migrationBuilder.CreateTable(
            name: "Monographs",
            columns: table => new
            {
                Monograph_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ScientificName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                ChemicalConstituents = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Contraindications = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Warnings = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Interactions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FertilityPregnancyLactation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DrivingMachines = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UndesirableEffects = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Overdose = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Monographs", x => x.Monograph_id);
            });

        migrationBuilder.CreateTable(
            name: "Permissions",
            columns: table => new
            {
                PermissionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Key = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Permissions", x => x.PermissionId);
            });

        migrationBuilder.CreateTable(
            name: "Settings",
            columns: table => new
            {
                Key = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Value = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Settings", x => x.Key);
            });

        migrationBuilder.CreateTable(
            name: "Suppliers",
            columns: table => new
            {
                supplier_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                supplier_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                branchCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                Phone1 = table.Column<string>(name: "Phone 1", type: "nvarchar(30)", maxLength: 30, nullable: true),
                Phone2 = table.Column<string>(name: "Phone 2", type: "nvarchar(30)", maxLength: 30, nullable: true),
                Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Suppliers", x => x.supplier_id);
            });

        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                EmployeeId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                full_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Phone2 = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                JobTitle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                hire_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                branch_id = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                table.ForeignKey(
                    name: "FK_Employees_Branches_branch_id",
                    column: x => x.branch_id,
                    principalTable: "Branches",
                    principalColumn: "branch_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Items",
            columns: table => new
            {
                Item_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Item_name_ar = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                Item_name_en = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Barcode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                category = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                subCategory = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                usageMethod = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                origin = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                max_unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                mid_unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                min_unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                MaxToMid_amount = table.Column<int>(type: "int", nullable: false),
                MidToMin_amount = table.Column<int>(type: "int", nullable: false),
                IsSellingSuspended = table.Column<bool>(type: "bit", nullable: false),
                IsPurchasingSuspended = table.Column<bool>(type: "bit", nullable: false),
                id_comp = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Items", x => x.Item_id);
                table.ForeignKey(
                    name: "FK_Items_Companies_id_comp",
                    column: x => x.id_comp,
                    principalTable: "Companies",
                    principalColumn: "Id_comp",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CustomerConditions",
            columns: table => new
            {
                CustomerConditionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customerId = table.Column<int>(type: "int", nullable: false),
                ChronicCondition = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                DiagnosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomerConditions", x => x.CustomerConditionId);
                table.ForeignKey(
                    name: "FK_CustomerConditions_Customers_customerId",
                    column: x => x.customerId,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "DiseaseMonographs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DiseaseId = table.Column<int>(type: "int", nullable: false),
                MonographId = table.Column<int>(type: "int", nullable: false),
                Dose = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                MethodOfUse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DiseaseMonographs", x => x.Id);
                table.ForeignKey(
                    name: "FK_DiseaseMonographs_Diseases_DiseaseId",
                    column: x => x.DiseaseId,
                    principalTable: "Diseases",
                    principalColumn: "Disease_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DiseaseMonographs_Monographs_MonographId",
                    column: x => x.MonographId,
                    principalTable: "Monographs",
                    principalColumn: "Monograph_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppUsers",
            columns: table => new
            {
                User_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                role = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                EmployeeId = table.Column<int>(type: "int", nullable: true),
                MaxDiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUsers", x => x.User_id);
                table.ForeignKey(
                    name: "FK_AppUsers_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "EmployeeId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ItemActiveIngredients",
            columns: table => new
            {
                ItemId = table.Column<int>(type: "int", nullable: false),
                ActiveIngredient_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ItemActiveIngredients", x => new { x.ItemId, x.ActiveIngredient_id });
                table.ForeignKey(
                    name: "FK_ItemActiveIngredients_ActiveIngredients_ActiveIngredient_id",
                    column: x => x.ActiveIngredient_id,
                    principalTable: "ActiveIngredients",
                    principalColumn: "ActiveIngredient_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ItemActiveIngredients_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseInvoices",
            columns: table => new
            {
                purchase_invoice_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                supplier_id = table.Column<int>(type: "int", nullable: false),
                SupplierInvoiceNo = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Expenses = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TotalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                User_id = table.Column<int>(type: "int", nullable: false),
                branch_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseInvoices", x => x.purchase_invoice_id);
                table.ForeignKey(
                    name: "FK_PurchaseInvoices_AppUsers_User_id",
                    column: x => x.User_id,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseInvoices_Branches_branch_id",
                    column: x => x.branch_id,
                    principalTable: "Branches",
                    principalColumn: "branch_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseInvoices_Suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "Suppliers",
                    principalColumn: "supplier_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Shifts",
            columns: table => new
            {
                ShiftId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OpenedBy = table.Column<int>(type: "int", nullable: false),
                OpenedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                OpeningCash = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ExpectedCash = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                CountedCash = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                Difference = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                HandedOverTo = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Shifts", x => x.ShiftId);
                table.ForeignKey(
                    name: "FK_Shifts_AppUsers_HandedOverTo",
                    column: x => x.HandedOverTo,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Shifts_AppUsers_OpenedBy",
                    column: x => x.OpenedBy,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ShortageItems",
            columns: table => new
            {
                ShortageItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemId = table.Column<int>(type: "int", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShortageItems", x => x.ShortageItemId);
                table.ForeignKey(
                    name: "FK_ShortageItems_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ShortageItems_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserPermissions",
            columns: table => new
            {
                UserId = table.Column<int>(type: "int", nullable: false),
                PermissionId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserPermissions", x => new { x.UserId, x.PermissionId });
                table.ForeignKey(
                    name: "FK_UserPermissions_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserPermissions_Permissions_PermissionId",
                    column: x => x.PermissionId,
                    principalTable: "Permissions",
                    principalColumn: "PermissionId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseInvoiceItems",
            columns: table => new
            {
                purchase_invoice_item_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                purchase_invoice_id = table.Column<int>(type: "int", nullable: false),
                item_id = table.Column<int>(type: "int", nullable: false),
                UnitUsed = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                BonusQuantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                cost_unit = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                Discount_percentage = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                SellPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                Total_cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                batch = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                Exp_date = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseInvoiceItems", x => x.purchase_invoice_item_id);
                table.ForeignKey(
                    name: "FK_PurchaseInvoiceItems_Items_item_id",
                    column: x => x.item_id,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseInvoiceItems_PurchaseInvoices_purchase_invoice_id",
                    column: x => x.purchase_invoice_id,
                    principalTable: "PurchaseInvoices",
                    principalColumn: "purchase_invoice_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CashDrawerTransactions",
            columns: table => new
            {
                CashDrawerTransactionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ShiftId = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CashDrawerTransactions", x => x.CashDrawerTransactionId);
                table.ForeignKey(
                    name: "FK_CashDrawerTransactions_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SalesInvoices",
            columns: table => new
            {
                sales_invoice_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customer_id = table.Column<int>(type: "int", nullable: true),
                InvoiceNo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                total_amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaymentType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                ShiftId = table.Column<int>(type: "int", nullable: false),
                user_id = table.Column<int>(type: "int", nullable: false),
                branch_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesInvoices", x => x.sales_invoice_id);
                table.ForeignKey(
                    name: "FK_SalesInvoices_AppUsers_user_id",
                    column: x => x.user_id,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesInvoices_Branches_branch_id",
                    column: x => x.branch_id,
                    principalTable: "Branches",
                    principalColumn: "branch_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesInvoices_Customers_customer_id",
                    column: x => x.customer_id,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesInvoices_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GeneralReturns",
            columns: table => new
            {
                GeneralReturnId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false),
                ShiftId = table.Column<int>(type: "int", nullable: false),
                ExchangeInvoiceId = table.Column<int>(type: "int", nullable: true),
                NetBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Settled = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GeneralReturns", x => x.GeneralReturnId);
                table.ForeignKey(
                    name: "FK_GeneralReturns_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GeneralReturns_SalesInvoices_ExchangeInvoiceId",
                    column: x => x.ExchangeInvoiceId,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GeneralReturns_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SalesInvoiceItems",
            columns: table => new
            {
                sales_invoice_item_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                sales_invoice_id = table.Column<int>(type: "int", nullable: false),
                item_id = table.Column<int>(type: "int", nullable: false),
                selected_unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                unit_price = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesInvoiceItems", x => x.sales_invoice_item_id);
                table.ForeignKey(
                    name: "FK_SalesInvoiceItems_Items_item_id",
                    column: x => x.item_id,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesInvoiceItems_SalesInvoices_sales_invoice_id",
                    column: x => x.sales_invoice_id,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SalesReturns",
            columns: table => new
            {
                SalesReturnId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OriginalInvoiceId = table.Column<int>(type: "int", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                RefundAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false),
                ShiftId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesReturns", x => x.SalesReturnId);
                table.ForeignKey(
                    name: "FK_SalesReturns_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturns_SalesInvoices_OriginalInvoiceId",
                    column: x => x.OriginalInvoiceId,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturns_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GeneralReturnItems",
            columns: table => new
            {
                GeneralReturnItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GeneralReturnId = table.Column<int>(type: "int", nullable: false),
                ItemId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                RetailPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                DiscountPercent = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                CostPerUnit = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GeneralReturnItems", x => x.GeneralReturnItemId);
                table.ForeignKey(
                    name: "FK_GeneralReturnItems_GeneralReturns_GeneralReturnId",
                    column: x => x.GeneralReturnId,
                    principalTable: "GeneralReturns",
                    principalColumn: "GeneralReturnId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GeneralReturnItems_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MedicationPlans",
            columns: table => new
            {
                MedicationPlanId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customerId = table.Column<int>(type: "int", nullable: false),
                itemId = table.Column<int>(type: "int", nullable: false),
                userId = table.Column<int>(type: "int", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FirstDoseTime = table.Column<TimeSpan>(type: "time", nullable: false),
                notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                DosesPerDay = table.Column<int>(type: "int", nullable: false),
                IntervalHours = table.Column<decimal>(type: "decimal(9,2)", nullable: true),
                DoseAmount = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                DoseUnit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                SalesInvoiceItemId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicationPlans", x => x.MedicationPlanId);
                table.ForeignKey(
                    name: "FK_MedicationPlans_AppUsers_userId",
                    column: x => x.userId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MedicationPlans_Customers_customerId",
                    column: x => x.customerId,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MedicationPlans_Items_itemId",
                    column: x => x.itemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MedicationPlans_SalesInvoiceItems_SalesInvoiceItemId",
                    column: x => x.SalesInvoiceItemId,
                    principalTable: "SalesInvoiceItems",
                    principalColumn: "sales_invoice_item_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "InventoryStocks",
            columns: table => new
            {
                InventoryStockId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemId = table.Column<int>(type: "int", nullable: false),
                branch_id = table.Column<int>(type: "int", nullable: false),
                PurchaseInvoiceItemId = table.Column<int>(type: "int", nullable: true),
                GeneralReturnItemId = table.Column<int>(type: "int", nullable: true),
                batch = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                Exp_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                CostPerBaseUnit = table.Column<decimal>(type: "decimal(18,4)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryStocks", x => x.InventoryStockId);
                table.ForeignKey(
                    name: "FK_InventoryStocks_Branches_branch_id",
                    column: x => x.branch_id,
                    principalTable: "Branches",
                    principalColumn: "branch_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryStocks_GeneralReturnItems_GeneralReturnItemId",
                    column: x => x.GeneralReturnItemId,
                    principalTable: "GeneralReturnItems",
                    principalColumn: "GeneralReturnItemId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryStocks_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryStocks_PurchaseInvoiceItems_PurchaseInvoiceItemId",
                    column: x => x.PurchaseInvoiceItemId,
                    principalTable: "PurchaseInvoiceItems",
                    principalColumn: "purchase_invoice_item_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SalesInvoiceItemStocks",
            columns: table => new
            {
                sales_invoice_item_id = table.Column<int>(type: "int", nullable: false),
                inventory_stock_id = table.Column<int>(type: "int", nullable: false),
                DedicatedQuantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesInvoiceItemStocks", x => new { x.sales_invoice_item_id, x.inventory_stock_id });
                table.ForeignKey(
                    name: "FK_SalesInvoiceItemStocks_InventoryStocks_inventory_stock_id",
                    column: x => x.inventory_stock_id,
                    principalTable: "InventoryStocks",
                    principalColumn: "InventoryStockId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesInvoiceItemStocks_SalesInvoiceItems_sales_invoice_item_id",
                    column: x => x.sales_invoice_item_id,
                    principalTable: "SalesInvoiceItems",
                    principalColumn: "sales_invoice_item_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SalesReturnItems",
            columns: table => new
            {
                SalesReturnItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SalesReturnId = table.Column<int>(type: "int", nullable: false),
                SalesInvoiceItemId = table.Column<int>(type: "int", nullable: false),
                StockId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesReturnItems", x => x.SalesReturnItemId);
                table.ForeignKey(
                    name: "FK_SalesReturnItems_InventoryStocks_StockId",
                    column: x => x.StockId,
                    principalTable: "InventoryStocks",
                    principalColumn: "InventoryStockId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturnItems_SalesInvoiceItems_SalesInvoiceItemId",
                    column: x => x.SalesInvoiceItemId,
                    principalTable: "SalesInvoiceItems",
                    principalColumn: "sales_invoice_item_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturnItems_SalesReturns_SalesReturnId",
                    column: x => x.SalesReturnId,
                    principalTable: "SalesReturns",
                    principalColumn: "SalesReturnId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ActiveIngredients_Ingredient_name",
            table: "ActiveIngredients",
            column: "Ingredient_name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AppUsers_EmployeeId",
            table: "AppUsers",
            column: "EmployeeId",
            unique: true,
            filter: "[EmployeeId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AppUsers_UserName",
            table: "AppUsers",
            column: "UserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CashDrawerTransactions_ShiftId",
            table: "CashDrawerTransactions",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_Companies_Name",
            table: "Companies",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomerConditions_customerId",
            table: "CustomerConditions",
            column: "customerId");

        migrationBuilder.CreateIndex(
            name: "IX_Customers_Code",
            table: "Customers",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Customers_Phone",
            table: "Customers",
            column: "Phone");

        migrationBuilder.CreateIndex(
            name: "IX_DiseaseMonographs_DiseaseId",
            table: "DiseaseMonographs",
            column: "DiseaseId");

        migrationBuilder.CreateIndex(
            name: "IX_DiseaseMonographs_MonographId",
            table: "DiseaseMonographs",
            column: "MonographId");

        migrationBuilder.CreateIndex(
            name: "IX_Diseases_NameEn",
            table: "Diseases",
            column: "NameEn",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Employees_branch_id",
            table: "Employees",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturnItems_GeneralReturnId",
            table: "GeneralReturnItems",
            column: "GeneralReturnId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturnItems_ItemId",
            table: "GeneralReturnItems",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturns_ExchangeInvoiceId",
            table: "GeneralReturns",
            column: "ExchangeInvoiceId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturns_ShiftId",
            table: "GeneralReturns",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturns_UserId",
            table: "GeneralReturns",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryStocks_branch_id",
            table: "InventoryStocks",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryStocks_Exp_date",
            table: "InventoryStocks",
            column: "Exp_date");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryStocks_GeneralReturnItemId",
            table: "InventoryStocks",
            column: "GeneralReturnItemId",
            unique: true,
            filter: "[GeneralReturnItemId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryStocks_ItemId_branch_id_Exp_date",
            table: "InventoryStocks",
            columns: new[] { "ItemId", "branch_id", "Exp_date" });

        migrationBuilder.CreateIndex(
            name: "IX_InventoryStocks_PurchaseInvoiceItemId",
            table: "InventoryStocks",
            column: "PurchaseInvoiceItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemActiveIngredients_ActiveIngredient_id",
            table: "ItemActiveIngredients",
            column: "ActiveIngredient_id");

        migrationBuilder.CreateIndex(
            name: "IX_Items_Barcode",
            table: "Items",
            column: "Barcode",
            unique: true,
            filter: "[Barcode] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Items_Code",
            table: "Items",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Items_id_comp",
            table: "Items",
            column: "id_comp");

        migrationBuilder.CreateIndex(
            name: "IX_Items_Item_name_ar",
            table: "Items",
            column: "Item_name_ar");

        migrationBuilder.CreateIndex(
            name: "IX_MedicationPlans_customerId_IsActive",
            table: "MedicationPlans",
            columns: new[] { "customerId", "IsActive" });

        migrationBuilder.CreateIndex(
            name: "IX_MedicationPlans_itemId",
            table: "MedicationPlans",
            column: "itemId");

        migrationBuilder.CreateIndex(
            name: "IX_MedicationPlans_SalesInvoiceItemId",
            table: "MedicationPlans",
            column: "SalesInvoiceItemId");

        migrationBuilder.CreateIndex(
            name: "IX_MedicationPlans_userId",
            table: "MedicationPlans",
            column: "userId");

        migrationBuilder.CreateIndex(
            name: "IX_Monographs_ScientificName",
            table: "Monographs",
            column: "ScientificName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Permissions_Key",
            table: "Permissions",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseInvoiceItems_item_id",
            table: "PurchaseInvoiceItems",
            column: "item_id");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseInvoiceItems_purchase_invoice_id",
            table: "PurchaseInvoiceItems",
            column: "purchase_invoice_id");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseInvoices_branch_id",
            table: "PurchaseInvoices",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseInvoices_InvoiceDate",
            table: "PurchaseInvoices",
            column: "InvoiceDate");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseInvoices_supplier_id",
            table: "PurchaseInvoices",
            column: "supplier_id");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseInvoices_User_id",
            table: "PurchaseInvoices",
            column: "User_id");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoiceItems_item_id",
            table: "SalesInvoiceItems",
            column: "item_id");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoiceItems_sales_invoice_id",
            table: "SalesInvoiceItems",
            column: "sales_invoice_id");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoiceItemStocks_inventory_stock_id",
            table: "SalesInvoiceItemStocks",
            column: "inventory_stock_id");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_branch_id",
            table: "SalesInvoices",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_customer_id",
            table: "SalesInvoices",
            column: "customer_id");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_InvoiceDate",
            table: "SalesInvoices",
            column: "InvoiceDate");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_InvoiceNo",
            table: "SalesInvoices",
            column: "InvoiceNo",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_ShiftId",
            table: "SalesInvoices",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_user_id",
            table: "SalesInvoices",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturnItems_SalesInvoiceItemId",
            table: "SalesReturnItems",
            column: "SalesInvoiceItemId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturnItems_SalesReturnId",
            table: "SalesReturnItems",
            column: "SalesReturnId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturnItems_StockId",
            table: "SalesReturnItems",
            column: "StockId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturns_OriginalInvoiceId",
            table: "SalesReturns",
            column: "OriginalInvoiceId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturns_ShiftId",
            table: "SalesReturns",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturns_UserId",
            table: "SalesReturns",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Shifts_HandedOverTo",
            table: "Shifts",
            column: "HandedOverTo");

        migrationBuilder.CreateIndex(
            name: "IX_Shifts_OpenedBy",
            table: "Shifts",
            column: "OpenedBy");

        migrationBuilder.CreateIndex(
            name: "IX_ShortageItems_ItemId",
            table: "ShortageItems",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ShortageItems_UserId",
            table: "ShortageItems",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Suppliers_Code",
            table: "Suppliers",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserPermissions_PermissionId",
            table: "UserPermissions",
            column: "PermissionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CashDrawerTransactions");

        migrationBuilder.DropTable(
            name: "CustomerConditions");

        migrationBuilder.DropTable(
            name: "DiseaseMonographs");

        migrationBuilder.DropTable(
            name: "ItemActiveIngredients");

        migrationBuilder.DropTable(
            name: "MedicationPlans");

        migrationBuilder.DropTable(
            name: "SalesInvoiceItemStocks");

        migrationBuilder.DropTable(
            name: "SalesReturnItems");

        migrationBuilder.DropTable(
            name: "Settings");

        migrationBuilder.DropTable(
            name: "ShortageItems");

        migrationBuilder.DropTable(
            name: "UserPermissions");

        migrationBuilder.DropTable(
            name: "Diseases");

        migrationBuilder.DropTable(
            name: "Monographs");

        migrationBuilder.DropTable(
            name: "ActiveIngredients");

        migrationBuilder.DropTable(
            name: "InventoryStocks");

        migrationBuilder.DropTable(
            name: "SalesInvoiceItems");

        migrationBuilder.DropTable(
            name: "SalesReturns");

        migrationBuilder.DropTable(
            name: "Permissions");

        migrationBuilder.DropTable(
            name: "GeneralReturnItems");

        migrationBuilder.DropTable(
            name: "PurchaseInvoiceItems");

        migrationBuilder.DropTable(
            name: "GeneralReturns");

        migrationBuilder.DropTable(
            name: "Items");

        migrationBuilder.DropTable(
            name: "PurchaseInvoices");

        migrationBuilder.DropTable(
            name: "SalesInvoices");

        migrationBuilder.DropTable(
            name: "Companies");

        migrationBuilder.DropTable(
            name: "Suppliers");

        migrationBuilder.DropTable(
            name: "Customers");

        migrationBuilder.DropTable(
            name: "Shifts");

        migrationBuilder.DropTable(
            name: "AppUsers");

        migrationBuilder.DropTable(
            name: "Employees");

        migrationBuilder.DropTable(
            name: "Branches");
    }
}
