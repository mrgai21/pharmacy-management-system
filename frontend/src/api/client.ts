import type { LoginResponse, UserProfile } from './types';

const API_URL = (import.meta.env.VITE_API_URL as string | undefined) ?? 'http://localhost:5199';
const TOKEN_KEY = 'pharmacy.accessToken';

export class ApiError extends Error {
  readonly status: number;
  readonly fieldErrors: Record<string, string[]>;

  constructor(message: string, status: number, fieldErrors: Record<string, string[]> = {}) {
    super(message);
    this.status = status;
    this.fieldErrors = fieldErrors;
  }
}

export const tokenStore = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: (token: string) => localStorage.setItem(TOKEN_KEY, token),
  clear: () => localStorage.removeItem(TOKEN_KEY)
};

type ProblemDetails = {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
};

async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
  const token = tokenStore.get();
  const headers = new Headers(init.headers);

  if (!(init.body instanceof FormData)) {
    headers.set('Content-Type', 'application/json');
  }

  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  const response = await fetch(`${API_URL}${path}`, { ...init, headers });

  if (response.status === 401 && !path.startsWith('/api/auth/login')) {
    tokenStore.clear();
    window.location.assign('/login');
    throw new ApiError('انتهت الجلسة. سجّل الدخول من جديد.', 401);
  }

  if (!response.ok) {
    let problem: ProblemDetails = {};

    try {
      problem = (await response.json()) as ProblemDetails;
    } catch {
      // A non-JSON error body: fall back to the status text.
    }

    throw new ApiError(
      problem.title ?? problem.detail ?? `فشل الطلب (${response.status}).`,
      response.status,
      problem.errors ?? {}
    );
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

export const api = {
  login: (userName: string, password: string) =>
    request<LoginResponse>('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ userName, password })
    }),

  me: () => request<UserProfile & { roleLabel: string }>('/api/auth/me'),

  items: (params: { search?: string; category?: string; page?: number; pageSize?: number }) => {
    const query = new URLSearchParams();

    if (params.search) query.set('search', params.search);
    if (params.category) query.set('category', params.category);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    return request<import('./types').PagedResult<import('./types').ItemSummary>>(`/api/items?${query}`);
  },

  item: (id: number) => request<import('./types').ItemDetail>(`/api/items/${id}`),

  createItem: (input: import('./types').ItemInput) =>
    request<import('./types').ItemDetail>('/api/items', {
      method: 'POST',
      body: JSON.stringify(input)
    }),

  updateItem: (id: number, input: import('./types').ItemInput) =>
    request<import('./types').ItemDetail>(`/api/items/${id}`, {
      method: 'PUT',
      body: JSON.stringify(input)
    }),

  itemStock: (id: number, includeExpired = false) =>
    request<import('./types').PagedResult<import('./types').StockBatch>>(
      `/api/items/${id}/stock?includeExpired=${includeExpired}&pageSize=100`
    ),

  addStock: (body: {
    itemId: number;
    branchId: number;
    batch: string | null;
    expDate: string;
    quantity: number;
    costPerBaseUnit: number;
  }) =>
    request<import('./types').StockBatch>('/api/inventory/stock', {
      method: 'POST',
      body: JSON.stringify(body)
    }),

  inventoryStock: (includeExpired: boolean) =>
    request<import('./types').PagedResult<import('./types').StockBatch>>(
      `/api/inventory/stock?includeExpired=${includeExpired}&pageSize=100`
    ),

  referenceData: () => request<import('./types').ReferenceData>('/api/reference-data/items'),

  currentShift: () => request<import('./types').Shift | null>('/api/shifts/current'),

  openShift: (openingCash: number) =>
    request<import('./types').Shift>('/api/shifts/open', {
      method: 'POST',
      body: JSON.stringify({ openingCash })
    }),

  closeShift: (shiftId: number, countedCash: number) =>
    request<import('./types').ShiftSummary>(`/api/shifts/${shiftId}/close`, {
      method: 'POST',
      body: JSON.stringify({ countedCash })
    }),

  salePrice: (itemId: number) => request<import('./types').SalePrice>(`/api/sales/price/${itemId}`),

  createSale: (body: {
    customerId: number | null;
    paymentType: string;
    invoiceDiscount: number;
    paidAmount: number | null;
    lines: import('./types').SaleLineInput[];
  }) =>
    request<import('./types').Sale>('/api/sales', {
      method: 'POST',
      body: JSON.stringify(body)
    }),

  sales: (params: {
    from?: string;
    to?: string;
    paymentType?: string;
    search?: string;
    page?: number;
    pageSize?: number;
  }) => {
    const query = new URLSearchParams();

    if (params.from) query.set('from', params.from);
    if (params.to) query.set('to', params.to);
    if (params.paymentType) query.set('paymentType', params.paymentType);
    if (params.search) query.set('search', params.search);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    return request<import('./types').PagedResult<import('./types').SaleSummary>>(`/api/sales?${query}`);
  },

  sale: (id: number) => request<import('./types').Sale>(`/api/sales/${id}`),

  salesSummary: (params: { from?: string; to?: string; paymentType?: string; search?: string }) => {
    const query = new URLSearchParams();

    if (params.from) query.set('from', params.from);
    if (params.to) query.set('to', params.to);
    if (params.paymentType) query.set('paymentType', params.paymentType);
    if (params.search) query.set('search', params.search);

    return request<{ salesCount: number; totalAmount: number; averageSale: number }>(
      `/api/sales/summary?${query}`
    );
  }

  ,

  dashboard: () => request<import('./types').Dashboard>('/api/dashboard'),

  customers: (params: { search?: string; page?: number; pageSize?: number }) => {
    const query = new URLSearchParams();

    if (params.search) query.set('search', params.search);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    return request<import('./types').PagedResult<import('./types').CustomerSummary>>(`/api/customers?${query}`);
  },

  customer: (id: number) => request<import('./types').Customer>(`/api/customers/${id}`),

  registerCustomer: (input: import('./types').CustomerInput) =>
    request<import('./types').Customer>('/api/customers', {
      method: 'POST',
      body: JSON.stringify(input)
    }),

  updateCustomer: (id: number, input: import('./types').CustomerInput & { isActive: boolean }) =>
    request<import('./types').Customer>(`/api/customers/${id}`, {
      method: 'PUT',
      body: JSON.stringify(input)
    }),

  suppliers: () => request<import('./types').Supplier[]>('/api/suppliers'),

  purchases: (params: { search?: string; page?: number; pageSize?: number }) => {
    const query = new URLSearchParams();

    if (params.search) query.set('search', params.search);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    return request<import('./types').PagedResult<import('./types').PurchaseSummary>>(`/api/purchases?${query}`);
  },

  purchase: (id: number) => request<import('./types').Purchase>(`/api/purchases/${id}`),

  createPurchase: (input: {
    supplierId: number;
    branchId: number;
    supplierInvoiceNo: string | null;
    invoiceDate: string | null;
    notes: string | null;
    lines: import('./types').PurchaseLineInput[];
  }) =>
    request<import('./types').Purchase>('/api/purchases', {
      method: 'POST',
      body: JSON.stringify(input)
    }),

  prescriptions: (params: { search?: string; page?: number; pageSize?: number }) => {
    const query = new URLSearchParams();

    if (params.search) query.set('search', params.search);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 20));

    return request<import('./types').PagedResult<import('./types').PrescriptionListItem>>(`/api/prescriptions?${query}`);
  },

  users: () => request<import('./types').UserListItem[]>('/api/users')

  ,

  salesReturns: (params: { search?: string; page?: number; pageSize?: number }) => {
    const query = new URLSearchParams();

    if (params.search) query.set('search', params.search);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 10));

    return request<import('./types').PagedResult<import('./types').SalesReturnSummary>>(`/api/returns/sales?${query}`);
  },

  salesReturn: (id: number) => request<import('./types').SalesReturn>(`/api/returns/sales/${id}`),

  createSalesReturn: (input: {
    invoiceId: number;
    lines: { salesInvoiceItemId: number; quantity: number; restock: boolean }[];
  }) =>
    request<import('./types').SalesReturn>('/api/returns/sales', {
      method: 'POST',
      body: JSON.stringify(input)
    }),

  generalReturns: (params: { search?: string; page?: number; pageSize?: number }) => {
    const query = new URLSearchParams();

    if (params.search) query.set('search', params.search);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 10));

    return request<import('./types').PagedResult<import('./types').GeneralReturnSummary>>(`/api/returns/general?${query}`);
  },

  generalReturn: (id: number) => request<import('./types').GeneralReturn>(`/api/returns/general/${id}`),

  createGeneralReturn: (input: {
    lines: {
      itemId: number;
      unit: string;
      quantity: number;
      retailPrice: number;
      discountPercent: number;
      expiryDate: string;
      addToStock: boolean;
      batch: string | null;
    }[];
    exchangeInvoiceId: number | null;
    settled: boolean;
  }) =>
    request<import('./types').GeneralReturn>('/api/returns/general', {
      method: 'POST',
      body: JSON.stringify(input)
    })

  ,

  shifts: (params: { page?: number; pageSize?: number }) => {
    const query = new URLSearchParams();
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 10));

    return request<import('./types').PagedResult<import('./types').ShiftListItem>>(`/api/shifts?${query}`);
  },

  shiftReceivers: () => request<import('./types').ShiftReceiver[]>('/api/shifts/receivers'),

  shiftTotals: (id: number) => request<import('./types').ShiftTotals>(`/api/shifts/${id}/totals`),

  handoverShift: (id: number, countedCash: number, toUserId: number) =>
    request<import('./types').ShiftHandover>(`/api/shifts/${id}/handover`, {
      method: 'POST',
      body: JSON.stringify({ countedCash, toUserId })
    })

  ,

  salesReport: (params: { from?: string; to?: string }) => {
    const query = new URLSearchParams();
    if (params.from) query.set('from', params.from);
    if (params.to) query.set('to', params.to);

    return request<import('./types').SalesReport>(`/api/reports/sales?${query}`);
  },

  stockReport: () => request<import('./types').StockReport>('/api/reports/stock')

  ,

  audit: (params: { from?: string; to?: string; search?: string; page?: number; pageSize?: number }) => {
    const query = new URLSearchParams();

    if (params.from) query.set('from', params.from);
    if (params.to) query.set('to', params.to);
    if (params.search) query.set('search', params.search);
    query.set('page', String(params.page ?? 1));
    query.set('pageSize', String(params.pageSize ?? 25));

    return request<import('./types').PagedResult<import('./types').AuditEntry>>(`/api/audit?${query}`);
  }

  ,

  backupStatus: () => request<import('./types').BackupStatus>('/api/backup/status'),

  backupDownload: async () => {
    const token = tokenStore.get();
    const response = await fetch(`${API_URL}/api/backup`, {
      headers: token ? { Authorization: `Bearer ${token}` } : undefined
    });

    if (!response.ok) {
      throw new ApiError('تعذر إنشاء النسخة الاحتياطية.', response.status);
    }

    const blob = await response.blob();
    const disposition = response.headers.get('content-disposition') ?? '';
    const match = /filename=([^;]+)/.exec(disposition);
    const fileName = match ? match[1].replace(/"/g, '') : 'pharmacy-backup.json';
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);

    return fileName;
  },

  restoreBackup: (backup: unknown, fresh: boolean) =>
    request<import('./types').RestoreSummary>(`/api/backup/${fresh ? 'restore-fresh' : 'restore'}`, {
      method: 'POST',
      body: JSON.stringify(backup)
    })
};
