const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5199';
const TOKEN_KEY = 'pharmacy.accessToken';
export class ApiError extends Error {
    status;
    fieldErrors;
    constructor(message, status, fieldErrors = {}) {
        super(message);
        this.status = status;
        this.fieldErrors = fieldErrors;
    }
}
export const tokenStore = {
    get: () => localStorage.getItem(TOKEN_KEY),
    set: (token) => localStorage.setItem(TOKEN_KEY, token),
    clear: () => localStorage.removeItem(TOKEN_KEY)
};
async function request(path, init = {}) {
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
        let problem = {};
        try {
            problem = (await response.json());
        }
        catch {
            // A non-JSON error body: fall back to the status text.
        }
        throw new ApiError(problem.title ?? problem.detail ?? `فشل الطلب (${response.status}).`, response.status, problem.errors ?? {});
    }
    if (response.status === 204) {
        return undefined;
    }
    return (await response.json());
}
export const api = {
    login: (userName, password) => request('/api/auth/login', {
        method: 'POST',
        body: JSON.stringify({ userName, password })
    }),
    me: () => request('/api/auth/me'),
    items: (params) => {
        const query = new URLSearchParams();
        if (params.search)
            query.set('search', params.search);
        if (params.category)
            query.set('category', params.category);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 20));
        return request(`/api/items?${query}`);
    },
    item: (id) => request(`/api/items/${id}`),
    createItem: (input) => request('/api/items', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    updateItem: (id, input) => request(`/api/items/${id}`, {
        method: 'PUT',
        body: JSON.stringify(input)
    }),
    itemStock: (id, includeExpired = false) => request(`/api/items/${id}/stock?includeExpired=${includeExpired}&pageSize=100`),
    addStock: (body) => request('/api/inventory/stock', {
        method: 'POST',
        body: JSON.stringify(body)
    }),
    inventoryStock: (includeExpired) => request(`/api/inventory/stock?includeExpired=${includeExpired}&pageSize=100`),
    referenceData: () => request('/api/reference-data/items'),
    currentShift: () => request('/api/shifts/current'),
    openShift: (openingCash) => request('/api/shifts/open', {
        method: 'POST',
        body: JSON.stringify({ openingCash })
    }),
    closeShift: (shiftId, countedCash) => request(`/api/shifts/${shiftId}/close`, {
        method: 'POST',
        body: JSON.stringify({ countedCash })
    }),
    salePrice: (itemId) => request(`/api/sales/price/${itemId}`),
    createSale: (body) => request('/api/sales', {
        method: 'POST',
        body: JSON.stringify(body)
    }),
    sales: (params) => {
        const query = new URLSearchParams();
        if (params.from)
            query.set('from', params.from);
        if (params.to)
            query.set('to', params.to);
        if (params.paymentType)
            query.set('paymentType', params.paymentType);
        if (params.search)
            query.set('search', params.search);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 20));
        return request(`/api/sales?${query}`);
    },
    sale: (id) => request(`/api/sales/${id}`),
    salesSummary: (params) => {
        const query = new URLSearchParams();
        if (params.from)
            query.set('from', params.from);
        if (params.to)
            query.set('to', params.to);
        if (params.paymentType)
            query.set('paymentType', params.paymentType);
        if (params.search)
            query.set('search', params.search);
        return request(`/api/sales/summary?${query}`);
    },
    dashboard: () => request('/api/dashboard'),
    customers: (params) => {
        const query = new URLSearchParams();
        if (params.search)
            query.set('search', params.search);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 20));
        return request(`/api/customers?${query}`);
    },
    customer: (id) => request(`/api/customers/${id}`),
    registerCustomer: (input) => request('/api/customers', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    updateCustomer: (id, input) => request(`/api/customers/${id}`, {
        method: 'PUT',
        body: JSON.stringify(input)
    }),
    suppliers: () => request('/api/suppliers'),
    purchases: (params) => {
        const query = new URLSearchParams();
        if (params.search)
            query.set('search', params.search);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 20));
        return request(`/api/purchases?${query}`);
    },
    purchase: (id) => request(`/api/purchases/${id}`),
    createPurchase: (input) => request('/api/purchases', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    prescriptions: (params) => {
        const query = new URLSearchParams();
        if (params.search)
            query.set('search', params.search);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 20));
        return request(`/api/prescriptions?${query}`);
    },
    users: () => request('/api/users'),
    salesReturns: (params) => {
        const query = new URLSearchParams();
        if (params.search)
            query.set('search', params.search);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 10));
        return request(`/api/returns/sales?${query}`);
    },
    salesReturn: (id) => request(`/api/returns/sales/${id}`),
    createSalesReturn: (input) => request('/api/returns/sales', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    generalReturns: (params) => {
        const query = new URLSearchParams();
        if (params.search)
            query.set('search', params.search);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 10));
        return request(`/api/returns/general?${query}`);
    },
    generalReturn: (id) => request(`/api/returns/general/${id}`),
    createGeneralReturn: (input) => request('/api/returns/general', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    shifts: (params) => {
        const query = new URLSearchParams();
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 10));
        return request(`/api/shifts?${query}`);
    },
    shiftReceivers: () => request('/api/shifts/receivers'),
    shiftTotals: (id) => request(`/api/shifts/${id}/totals`),
    handoverShift: (id, countedCash, toUserId) => request(`/api/shifts/${id}/handover`, {
        method: 'POST',
        body: JSON.stringify({ countedCash, toUserId })
    }),
    salesReport: (params) => {
        const query = new URLSearchParams();
        if (params.from)
            query.set('from', params.from);
        if (params.to)
            query.set('to', params.to);
        return request(`/api/reports/sales?${query}`);
    },
    stockReport: () => request('/api/reports/stock'),
    audit: (params) => {
        const query = new URLSearchParams();
        if (params.from)
            query.set('from', params.from);
        if (params.to)
            query.set('to', params.to);
        if (params.search)
            query.set('search', params.search);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 25));
        return request(`/api/audit?${query}`);
    },
    herbs: (term) => request(term ? `/api/herbs?q=${encodeURIComponent(term)}` : '/api/herbs'),
    herb: (id) => request(`/api/herbs/${id}`),
    backupStatus: () => request('/api/backup/status'),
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
    restoreBackup: (backup, fresh) => request(`/api/backup/${fresh ? 'restore-fresh' : 'restore'}`, {
        method: 'POST',
        body: JSON.stringify(backup)
    })
};
