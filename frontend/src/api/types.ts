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
