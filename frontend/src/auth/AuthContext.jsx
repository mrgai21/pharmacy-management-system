import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import { api, tokenStore } from '../api/client';
const AuthContext = createContext(null);
export function AuthProvider({ children }) {
    const [user, setUser] = useState(null);
    const [ready, setReady] = useState(false);
    useEffect(() => {
        const token = tokenStore.get();
        if (!token) {
            setReady(true);
            return;
        }
        api
            .me()
            .then((profile) => setUser({
            id: profile.id,
            userName: profile.userName ?? '',
            displayName: profile.displayName ?? profile.userName ?? '',
            role: profile.role ?? '',
            roleLabel: profile.roleLabel,
            maxDiscountPercent: 0,
            permissions: profile.permissions ?? []
        }))
            .catch(() => tokenStore.clear())
            .finally(() => setReady(true));
    }, []);
    const signIn = useCallback(async (userName, password) => {
        const response = await api.login(userName, password);
        tokenStore.set(response.accessToken);
        setUser(response.user);
    }, []);
    const signOut = useCallback(() => {
        tokenStore.clear();
        setUser(null);
        window.location.assign('/login');
    }, []);
    const value = useMemo(() => ({ user, ready, signIn, signOut }), [user, ready, signIn, signOut]);
    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
export function useAuth() {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error('useAuth must be used inside AuthProvider');
    }
    return context;
}
