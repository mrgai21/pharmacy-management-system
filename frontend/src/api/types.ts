export type EnumOption = { code: string; label: string };

export type PagedResult<T> = {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
};

export type ItemSummary = {
  id: number;
  code: string;
  nameAr: string;
  nameEn: string | null;
  barcode: string | null;
  category: string;
  categoryLabel: string;
  subCategory: string;
  subCategoryLabel: string;
  minUnit: string;
  minUnitLabel: string;
  isSellingSuspended: boolean;
  isPurchasingSuspended: boolean;
  requiresPrescription: boolean;
  minStockLevel: number;
  isBelowMinStock: boolean;
  totalQuantity: number;
};

export type ActiveIngredient = { id: number; name: string };

export type ItemDetail = ItemSummary & {
  usageMethod: string;
  usageMethodLabel: string;
  origin: string;
  originLabel: string;
  maxUnit: string;
  maxUnitLabel: string;
  midUnit: string;
  midUnitLabel: string;
  maxToMidAmount: number;
  midToMinAmount: number;
  companyId: number | null;
  companyName: string | null;
  activeIngredients: ActiveIngredient[];
};

export type ItemInput = {
  nameAr: string;
  nameEn: string | null;
  barcode: string | null;
  category: string;
  subCategory: string;
  usageMethod: string;
  origin: string;
  maxUnit: string;
  midUnit: string;
  minUnit: string;
  maxToMidAmount: number;
  midToMinAmount: number;
  isSellingSuspended: boolean;
  isPurchasingSuspended: boolean;
  requiresPrescription: boolean;
  minStockLevel: number;
  companyId: number | null;
  activeIngredientIds: number[];
};

export type StockBatch = {
  stockId: number;
  itemId: number;
  itemCode: string;
  itemNameAr: string;
  minUnit: string;
  minUnitLabel: string;
  batch: string | null;
  expDate: string;
  quantity: number;
  costPerBaseUnit: number;
  branchId: number;
  branchName: string;
  isExpired: boolean;
  daysToExpiry: number;
};

export type ReferenceData = {
  branches: { id: number; name: string }[];
  categories: EnumOption[];
  subCategories: EnumOption[];
  units: EnumOption[];
  usageMethods: EnumOption[];
  origins: EnumOption[];
  roles: EnumOption[];
  paymentTypes: EnumOption[];
  purchaseInvoiceStatuses: EnumOption[];
  salesInvoiceStatuses: EnumOption[];
  doseUnits: EnumOption[];
  chronicDiseases: EnumOption[];
  cashDrawerTransactionTypes: EnumOption[];
};

export type UserProfile = {
  id: number;
  userName: string;
  displayName: string;
  role: string;
  roleLabel: string;
  maxDiscountPercent: number;
  permissions: string[];
};

export type LoginResponse = {
  accessToken: string;
  expiresAtUtc: string;
  user: UserProfile;
};

export type UnitPrice = { unit: string; unitLabel: string; factor: number; unitPrice: number };

export type SalePrice = {
  itemId: number;
  itemCode: string;
  itemNameAr: string;
  minUnit: string;
  minUnitLabel: string;
  availableQuantity: number;
  requiresPrescription: boolean;
  prices: UnitPrice[];
};

export type SaleLineInput = {
  itemId: number;
  unit: string;
  quantity: number;
  unitPrice: number;
  discount: number;
  prescriptionId: number | null;
};

export type SaleLineAllocation = { batch: string | null; expDate: string; quantity: number };

export type SaleLine = {
  salesInvoiceItemId: number;
  itemId: number;
  itemCode: string;
  itemNameAr: string;
  selectedUnit: string;
  selectedUnitLabel: string;
  quantity: number;
  baseQuantity: number;
  unitPrice: number;
  discount: number;
  subtotal: number;
  prescriptionId: number | null;
  allocations: SaleLineAllocation[];
  returnedQuantity: number;
  remainingQuantity: number;
};

export type ReceiptLine = {
  itemName: string;
  unitLabel: string;
  quantity: number;
  unitPrice: number;
  discount: number;
  lineTotal: number;
  text: string;
};

export type Receipt = {
  pharmacyName: string;
  invoiceNo: string;
  issuedAt: string;
  cashierName: string;
  branchName: string;
  customerName: string | null;
  lines: ReceiptLine[];
  subtotal: number;
  discount: number;
  total: number;
  paymentType: string;
  paymentTypeLabel: string;
  paidAmount: number | null;
  change: number | null;
};

export type Sale = {
  id: number;
  invoiceNo: string;
  invoiceDate: string;
  customerId: number | null;
  customerName: string | null;
  userId: number;
  cashierName: string;
  branchId: number;
  branchName: string;
  shiftId: number;
  paymentType: string;
  paymentTypeLabel: string;
  status: string | null;
  subtotal: number;
  discount: number;
  totalAmount: number;
  paidAmount: number | null;
  change: number | null;
  lines: SaleLine[];
  receipt: Receipt;
};

export type SaleSummary = {
  id: number;
  invoiceNo: string;
  invoiceDate: string;
  customerName: string | null;
  cashierName: string;
  paymentType: string;
  paymentTypeLabel: string;
  totalAmount: number;
  discount: number;
  itemCount: number;
  status: string | null;
  statusLabel: string | null;
};

export type SalesSummary = { salesCount: number; totalAmount: number; averageSale: number };

export type Shift = {
  id: number;
  openedBy: number;
  openedByName: string;
  openedAt: string;
  openingCash: number;
  closedAt: string | null;
  expectedCash: number | null;
  countedCash: number | null;
  difference: number | null;
  isOpen: boolean;
};

export type ShiftSummary = {
  shift: Shift;
  salesCount: number;
  salesTotal: number;
  cashSales: number;
  nonCashSales: number;
  expectedCash: number;
  countedCash: number;
  difference: number;
};

export type CustomerSummary = {
  id: number;
  code: string;
  fullName: string;
  phone: string | null;
  chronicDiseaseCount: number;
  chronicDiseaseLabels: string[];
};

export type ChronicDiseaseItem = {
  disease: string;
  label: string;
  diagnosedDate: string | null;
  notes: string | null;
};

export type Customer = {
  id: number;
  code: string;
  fullName: string;
  phone: string | null;
  phone2: string | null;
  address: string | null;
  isActive: boolean;
  chronicDiseases: ChronicDiseaseItem[];
};

export type CustomerInput = {
  fullName: string;
  phone: string | null;
  phone2: string | null;
  address: string | null;
  chronicDiseases: string[];
};

export type DashboardOpenShift = {
  id: number;
  openedByName: string;
  openedAt: string;
  openingCash: number;
  cashSales: number;
};

export type DashboardTopItem = { itemNameAr: string; quantity: number; total: number };
export type DashboardDay = { date: string; dayLabel: string; count: number; total: number };
export type DashboardRecentSale = {
  id: number;
  invoiceNo: string;
  at: string;
  customerName: string | null;
  total: number;
  paymentTypeLabel: string;
};

export type Dashboard = {
  today: string;
  todaySalesCount: number;
  todayTotal: number;
  monthSalesCount: number;
  monthTotal: number;
  monthAverage: number;
  itemsCount: number;
  customersCount: number;
  lowStockCount: number;
  expiringSoonCount: number;
  expiredCount: number;
  stockValue: number;
  openShift: DashboardOpenShift | null;
  topItems: DashboardTopItem[];
  lastSevenDays: DashboardDay[];
  recentSales: DashboardRecentSale[];
};

export type Supplier = {
  id: number;
  code: string;
  name: string;
  phone: string | null;
  address: string | null;
};

export type PurchaseSummary = {
  id: number;
  supplierInvoiceNo: string | null;
  supplierName: string;
  invoiceDate: string;
  branchName: string;
  userName: string;
  status: string;
  statusLabel: string;
  totalCost: number;
  lineCount: number;
};

export type PurchaseLine = {
  id: number;
  itemId: number;
  itemCode: string;
  itemNameAr: string;
  unit: string;
  unitLabel: string;
  quantity: number;
  costUnit: number;
  sellPrice: number;
  totalCost: number;
  batch: string | null;
  expDate: string;
  isExpired: boolean;
};

export type Purchase = {
  id: number;
  supplierInvoiceNo: string | null;
  supplierId: number;
  supplierName: string;
  invoiceDate: string;
  branchName: string;
  userName: string;
  status: string;
  statusLabel: string;
  notes: string | null;
  totalCost: number;
  lines: PurchaseLine[];
};

export type PurchaseLineInput = {
  itemId: number;
  unit: string;
  quantity: number;
  costUnit: number;
  sellPrice: number;
  batch: string | null;
  expDate: string;
};

export type PrescriptionListItem = {
  id: number;
  itemNameAr: string;
  customerName: string;
  customerPhone: string;
  dispensedAt: string;
  dispensedByName: string;
  notes: string | null;
  isAttachedToSale: boolean;
};

export type UserListItem = {
  id: number;
  userName: string;
  displayName: string;
  role: string;
  roleLabel: string;
  jobTitle: string | null;
  branchName: string | null;
  maxDiscountPercent: number;
  isActive: boolean;
};

export type SalesReturnLine = {
  id: number;
  salesInvoiceItemId: number;
  itemNameAr: string;
  quantity: number;
  unitLabel: string;
  unitPrice: number;
  refundAmount: number;
  batch: string | null;
  expDate: string;
  restocked: boolean;
};

export type SalesReturn = {
  id: number;
  originalInvoiceId: number;
  invoiceNo: string;
  date: string;
  customerName: string | null;
  userName: string;
  refundAmount: number;
  refundMethod: string;
  refundMethodLabel: string;
  lines: SalesReturnLine[];
};

export type SalesReturnSummary = {
  id: number;
  invoiceNo: string;
  date: string;
  customerName: string | null;
  userName: string;
  refundAmount: number;
  lineCount: number;
};

export type GeneralReturnLine = {
  id: number;
  itemId: number;
  itemCode: string;
  itemNameAr: string;
  unit: string;
  unitLabel: string;
  quantity: number;
  retailPrice: number;
  discountPercent: number;
  costPerUnit: number;
  totalValue: number;
  expiryDate: string;
  batch: string | null;
  addedToStock: boolean;
};

export type GeneralReturn = {
  id: number;
  date: string;
  userName: string;
  totalValue: number;
  netBalance: number;
  settled: boolean;
  exchangeInvoiceNo: string | null;
  lines: GeneralReturnLine[];
};

export type GeneralReturnSummary = {
  id: number;
  date: string;
  userName: string;
  totalValue: number;
  netBalance: number;
  settled: boolean;
  lineCount: number;
};

export type ShiftListItem = {
  id: number;
  openedByName: string;
  openedAt: string;
  closedAt: string | null;
  openingCash: number;
  expectedCash: number | null;
  countedCash: number | null;
  difference: number | null;
  handedOverToName: string | null;
  salesCount: number;
  salesTotal: number;
  isOpen: boolean;
};

export type ShiftReceiver = { id: number; displayName: string; roleLabel: string };

export type ShiftTotals = {
  shiftId: number;
  openingCash: number;
  salesCount: number;
  salesTotal: number;
  cashSales: number;
  nonCashSales: number;
  drawerNet: number;
  expectedCash: number;
};

export type ShiftHandover = {
  closed: ShiftSummary;
  opened: Shift;
};

export type ReportTotals = {
  salesCount: number;
  salesTotal: number;
  discountTotal: number;
  averageSale: number;
  returnsCount: number;
  returnsTotal: number;
  netTotal: number;
  cashTotal: number;
  cardTotal: number;
  creditTotal: number;
};

export type ReportDay = { date: string; dayLabel: string; count: number; total: number };
export type ReportCashier = { name: string; count: number; total: number };
export type ReportPayment = { code: string; label: string; count: number; total: number };
export type ReportItem = { itemNameAr: string; quantity: number; total: number };

export type SalesReport = {
  from: string;
  to: string;
  totals: ReportTotals;
  byDay: ReportDay[];
  byCashier: ReportCashier[];
  byPayment: ReportPayment[];
  topItems: ReportItem[];
};

export type StockCategory = { label: string; quantity: number; value: number };

export type StockReport = {
  itemsCount: number;
  batchesCount: number;
  stockValue: number;
  lowStockCount: number;
  expiringSoonCount: number;
  expiredCount: number;
  expiredValue: number;
  byCategory: StockCategory[];
};

export type AuditEntry = {
  id: number;
  occurredAt: string;
  userId: number | null;
  userName: string;
  action: string;
  actionLabel: string;
  entityType: string | null;
  entityId: string | null;
  summary: string;
};

export type BackupStatus = { hasData: boolean; schemaVersion: number };

export type RestoreSummary = {
  restoredAt: string;
  written: Record<string, number>;
};
