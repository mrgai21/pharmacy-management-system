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
    reconcileStock: (id, input) => request(`/api/inventory/stock/${id}/adjustments`, {
        method: 'POST', body: JSON.stringify(input)
    }),
    stockAdjustments: (id, page = 1) => request(`/api/inventory/stock/${id}/adjustments?page=${page}`),
    inventoryAlerts: (page, unreadOnly) => request(`/api/inventory/alerts?page=${page}&unreadOnly=${unreadOnly}`),
    markInventoryAlertRead: (id) => request(`/api/inventory/alerts/${id}/read`, { method: 'PUT' }),
    reorderSuggestions: () => request('/api/inventory/reorder-suggestions'),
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
    itemByBarcode: (barcode) => request(`/api/items/barcode/${encodeURIComponent(barcode)}`),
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
    customerAccount: (id, params = {}) => {
        const query = new URLSearchParams();
        if (params.from)
            query.set('from', params.from);
        if (params.to)
            query.set('to', params.to);
        const suffix = query.toString();
        return request(`/api/customers/${id}/account${suffix ? `?${suffix}` : ''}`);
    },
    recordCustomerPayment: (id, input) => request(`/api/customers/${id}/payments`, {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    adjustCustomerAccount: (id, input) => request(`/api/customers/${id}/adjustments`, {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    debtReport: () => request('/api/reports/debts'),
    settings: () => request('/api/settings'),
    updateSettings: (input) => request('/api/settings', {
        method: 'PUT',
        body: JSON.stringify(input)
    }),
    suppliers: () => request('/api/suppliers'),
    supplierBalances: () => request('/api/suppliers/balances'),
    supplierPayments: (id) => request(`/api/suppliers/${id}/payments`),
    recordSupplierPayment: (id, input) => request(`/api/suppliers/${id}/payments`, {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    supplierRecords: (search, page) => request(`/api/suppliers/records?${new URLSearchParams({search, page})}`),
    saveSupplier: (id, input) => request(id ? `/api/suppliers/${id}` : '/api/suppliers', {
        method: id ? 'PUT' : 'POST', body: JSON.stringify(input)
    }),
    purchases: (params) => {
        const query = new URLSearchParams();
        if (params.search)
            query.set('search', params.search);
        if (params.supplierId) query.set('supplierId', String(params.supplierId));
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 20));
        return request(`/api/purchases?${query}`);
    },
    purchase: (id) => request(`/api/purchases/${id}`),
    updatePurchasePrices: (id, lines) => request(`/api/purchases/${id}/prices`, {
        method: 'PUT',
        body: JSON.stringify({ lines })
    }),
    createPurchase: (input) => request('/api/purchases', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    postPurchase: (id) => request(`/api/purchases/${id}/post`, { method: 'POST' }),
    deletePurchaseDraft: (id) => request(`/api/purchases/${id}`, { method: 'DELETE' }),
    prescriptions: (params) => {
        const query = new URLSearchParams();
        if (params.search)
            query.set('search', params.search);
        query.set('page', String(params.page ?? 1));
        query.set('pageSize', String(params.pageSize ?? 20));
        return request(`/api/prescriptions?${query}`);
    },
    users: () => request('/api/users'),
    itemBarcode: async (id) => {
        const token = tokenStore.get();
        const response = await fetch(`${API_URL}/api/items/${id}/barcode.svg`, {
            headers: token ? { Authorization: `Bearer ${token}` } : {}
        });
        if (!response.ok) {
            throw new ApiError('تعذر تحميل باركود الصنف.', response.status);
        }
        return response.text();
    },
    userOptions: () => request('/api/users/options'),
    createUser: (input) => request('/api/users', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    updateUser: (id, input) => request(`/api/users/${id}`, {
        method: 'PUT',
        body: JSON.stringify(input)
    }),
    resetUserPassword: (id, newPassword) => request(`/api/users/${id}/password`, {
        method: 'POST',
        body: JSON.stringify({ newPassword })
    }),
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
    purchasesReport: (params) => {
        const query = new URLSearchParams();
        if (params.from)
            query.set('from', params.from);
        if (params.to)
            query.set('to', params.to);
        return request(`/api/reports/purchases?${query}`);
    },
    stockReport: () => request('/api/reports/stock'),
    setOwnerAccount: (userName, password) => request('/api/reports/owner-account', {
        method: 'POST',
        body: JSON.stringify({ userName, password })
    }),
    shareFinancialReport: (days) => request(`/api/reports/share${days ? `?days=${days}` : ''}`, { method: 'POST' }),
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
    // Developer tools only: a JSON copy of the database, and importing one back.
    medicationPlans: (customerId) => request(customerId ? `/api/medication-plans?customerId=${customerId}` : '/api/medication-plans'),
    createMedicationPlan: (input) => request('/api/medication-plans', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    sendPlanReminders: (id) => request(`/api/medication-plans/${id}/reminders`, { method: 'POST' }),
    createTradeIn: (input) => request('/api/trade-ins', {
        method: 'POST',
        body: JSON.stringify(input)
    }),
    tradeIn: (id) => request(`/api/trade-ins/${id}`),
    herbs: (term) => request(term ? `/api/herbs?q=${encodeURIComponent(term)}` : '/api/herbs'),
    herb: (id) => request(`/api/herbs/${id}`),
};
