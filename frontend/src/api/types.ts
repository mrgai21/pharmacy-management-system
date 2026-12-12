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
  chronicConditions: EnumOption[];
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
