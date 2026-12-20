using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261220180413_RemovePatientWhatsAppAndOwnerModules : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SalesInvoiceItems_Prescriptions_PrescriptionId",
            table: "SalesInvoiceItems");

        migrationBuilder.DropForeignKey(
            name: "FK_SalesInvoices_Customers_customer_id",
            table: "SalesInvoices");

        migrationBuilder.DropTable(
            name: "AuditEntries");

        migrationBuilder.DropTable(
            name: "CustomerConditions");

        migrationBuilder.DropTable(
            name: "CustomerCreditEntries");

        migrationBuilder.DropTable(
            name: "DiseaseMonographs");

        migrationBuilder.DropTable(
            name: "MedicationPlans");

        migrationBuilder.DropTable(
            name: "Prescriptions");

        migrationBuilder.DropTable(
            name: "ShortageItems");

        migrationBuilder.DropTable(
            name: "TradeInItems");

        migrationBuilder.DropTable(
            name: "Diseases");

        migrationBuilder.DropTable(
            name: "Monographs");

        migrationBuilder.DropTable(
            name: "TradeIns");

        migrationBuilder.DropTable(
            name: "Customers");

        migrationBuilder.DropIndex(
            name: "IX_SalesInvoices_customer_id",
            table: "SalesInvoices");

        migrationBuilder.DropIndex(
            name: "IX_SalesInvoiceItems_PrescriptionId",
            table: "SalesInvoiceItems");

        migrationBuilder.DropColumn(
            name: "DebtReduction",
            table: "SalesReturns");

        migrationBuilder.DropColumn(
            name: "customer_id",
            table: "SalesInvoices");

        migrationBuilder.DropColumn(
            name: "PrescriptionId",
            table: "SalesInvoiceItems");

        migrationBuilder.DropColumn(
            name: "RequiresPrescription",
            table: "Items");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "DebtReduction",
            table: "SalesReturns",
            type: "decimal(18,2)",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "customer_id",
            table: "SalesInvoices",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PrescriptionId",
            table: "SalesInvoiceItems",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "RequiresPrescription",
            table: "Items",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateTable(
            name: "AuditEntries",
            columns: table => new
            {
                AuditEntryId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Action = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                EntityId = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                EntityType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Summary = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                UserId = table.Column<int>(type: "int", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditEntries", x => x.AuditEntryId);
            });

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                customer_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CreditLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 5000m),
                full_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Phone2 = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.customer_id);
                table.CheckConstraint("CK_Customers_PositiveCreditLimit", "[CreditLimit] > 0");
            });

        migrationBuilder.CreateTable(
            name: "Diseases",
            columns: table => new
            {
                Disease_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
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
                ChemicalConstituents = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Contraindications = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DrivingMachines = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FertilityPregnancyLactation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Interactions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                NameEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Overdose = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ScientificName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                UndesirableEffects = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Warnings = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Monographs", x => x.Monograph_id);
            });

        migrationBuilder.CreateTable(
            name: "ShortageItems",
            columns: table => new
            {
                ShortageItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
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
            name: "CustomerConditions",
            columns: table => new
            {
                CustomerConditionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customerId = table.Column<int>(type: "int", nullable: false),
                ChronicCondition = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                DiagnosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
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
            name: "CustomerCreditEntries",
            columns: table => new
            {
                customer_credit_entry_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customer_id = table.Column<int>(type: "int", nullable: false),
                SalesInvoiceId = table.Column<int>(type: "int", nullable: true),
                SalesReturnId = table.Column<int>(type: "int", nullable: true),
                ShiftId = table.Column<int>(type: "int", nullable: true),
                user_id = table.Column<int>(type: "int", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                Reference = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomerCreditEntries", x => x.customer_credit_entry_id);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_AppUsers_user_id",
                    column: x => x.user_id,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_Customers_customer_id",
                    column: x => x.customer_id,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_SalesInvoices_SalesInvoiceId",
                    column: x => x.SalesInvoiceId,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_SalesReturns_SalesReturnId",
                    column: x => x.SalesReturnId,
                    principalTable: "SalesReturns",
                    principalColumn: "SalesReturnId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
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
                SalesInvoiceItemId = table.Column<int>(type: "int", nullable: true),
                userId = table.Column<int>(type: "int", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                DoseAmount = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                DoseUnit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                DosesPerDay = table.Column<int>(type: "int", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                FirstDoseTime = table.Column<TimeSpan>(type: "time", nullable: false),
                IntervalHours = table.Column<decimal>(type: "decimal(9,2)", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false)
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
            name: "Prescriptions",
            columns: table => new
            {
                PrescriptionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customerId = table.Column<int>(type: "int", nullable: false),
                DispensedByUserId = table.Column<int>(type: "int", nullable: false),
                ItemId = table.Column<int>(type: "int", nullable: false),
                DispensedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                PatientIdCardImagePath = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                PatientIdCardNumber = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                PrescriptionImagePath = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Prescriptions", x => x.PrescriptionId);
                table.ForeignKey(
                    name: "FK_Prescriptions_AppUsers_DispensedByUserId",
                    column: x => x.DispensedByUserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Prescriptions_Customers_customerId",
                    column: x => x.customerId,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Prescriptions_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TradeIns",
            columns: table => new
            {
                TradeInId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BranchId = table.Column<int>(type: "int", nullable: false),
                CustomerId = table.Column<int>(type: "int", nullable: true),
                SalesInvoiceId = table.Column<int>(type: "int", nullable: true),
                ShiftId = table.Column<int>(type: "int", nullable: true),
                UserId = table.Column<int>(type: "int", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                IncomingTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                NetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                OutgoingTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeIns", x => x.TradeInId);
                table.ForeignKey(
                    name: "FK_TradeIns_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeIns_Branches_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branches",
                    principalColumn: "branch_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeIns_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeIns_SalesInvoices_SalesInvoiceId",
                    column: x => x.SalesInvoiceId,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeIns_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Restrict);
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
            name: "TradeInItems",
            columns: table => new
            {
                TradeInItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InventoryStockId = table.Column<int>(type: "int", nullable: true),
                ItemId = table.Column<int>(type: "int", nullable: false),
                TradeInId = table.Column<int>(type: "int", nullable: false),
                AgreedUnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Batch = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                ExpDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeInItems", x => x.TradeInItemId);
                table.ForeignKey(
                    name: "FK_TradeInItems_InventoryStocks_InventoryStockId",
                    column: x => x.InventoryStockId,
                    principalTable: "InventoryStocks",
                    principalColumn: "InventoryStockId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeInItems_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeInItems_TradeIns_TradeInId",
                    column: x => x.TradeInId,
                    principalTable: "TradeIns",
                    principalColumn: "TradeInId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_customer_id",
            table: "SalesInvoices",
            column: "customer_id");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoiceItems_PrescriptionId",
            table: "SalesInvoiceItems",
            column: "PrescriptionId",
            unique: true,
            filter: "[PrescriptionId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AuditEntries_OccurredAt",
            table: "AuditEntries",
            column: "OccurredAt");

        migrationBuilder.CreateIndex(
            name: "IX_AuditEntries_UserId_OccurredAt",
            table: "AuditEntries",
            columns: new[] { "UserId", "OccurredAt" });

        migrationBuilder.CreateIndex(
            name: "IX_CustomerConditions_customerId_ChronicCondition",
            table: "CustomerConditions",
            columns: new[] { "customerId", "ChronicCondition" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_customer_id_EntryDate",
            table: "CustomerCreditEntries",
            columns: new[] { "customer_id", "EntryDate" });

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_SalesInvoiceId",
            table: "CustomerCreditEntries",
            column: "SalesInvoiceId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_SalesReturnId",
            table: "CustomerCreditEntries",
            column: "SalesReturnId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_ShiftId",
            table: "CustomerCreditEntries",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_user_id",
            table: "CustomerCreditEntries",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_Customers_Code",
            table: "Customers",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Customers_full_name",
            table: "Customers",
            column: "full_name");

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
            name: "IX_Prescriptions_customerId",
            table: "Prescriptions",
            column: "customerId");

        migrationBuilder.CreateIndex(
            name: "IX_Prescriptions_DispensedByUserId",
            table: "Prescriptions",
            column: "DispensedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Prescriptions_ItemId",
            table: "Prescriptions",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ShortageItems_ItemId",
            table: "ShortageItems",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ShortageItems_UserId",
            table: "ShortageItems",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeInItems_InventoryStockId",
            table: "TradeInItems",
            column: "InventoryStockId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeInItems_ItemId",
            table: "TradeInItems",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeInItems_TradeInId_ItemId",
            table: "TradeInItems",
            columns: new[] { "TradeInId", "ItemId" });

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_BranchId",
            table: "TradeIns",
            column: "BranchId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_CustomerId",
            table: "TradeIns",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_Date",
            table: "TradeIns",
            column: "Date");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_SalesInvoiceId",
            table: "TradeIns",
            column: "SalesInvoiceId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_ShiftId",
            table: "TradeIns",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_UserId",
            table: "TradeIns",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_SalesInvoiceItems_Prescriptions_PrescriptionId",
            table: "SalesInvoiceItems",
            column: "PrescriptionId",
            principalTable: "Prescriptions",
            principalColumn: "PrescriptionId",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SalesInvoices_Customers_customer_id",
            table: "SalesInvoices",
            column: "customer_id",
            principalTable: "Customers",
            principalColumn: "customer_id",
            onDelete: ReferentialAction.Restrict);
    }
}
