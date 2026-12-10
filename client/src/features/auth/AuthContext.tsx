import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { authApi } from '../../api/authApi';
import { SESSION_EXPIRED_EVENT } from '../../api/httpClient';
import { clearSession, loadSession, saveSession } from '../../api/sessionStore';
import type { Credentials, Session } from '../../api/types';

interface AuthContextValue {
    session: Session | null;
    login: (credentials: Credentials) => Promise<void>;
    logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
    const [session, setSession] = useState<Session | null>(loadSession);

    const login = useCallback(async (credentials: Credentials) => {
        const created = await authApi.login(credentials);
        saveSession(created);
        setSession(created);
    }, []);

    const logout = useCallback(() => {
        clearSession();
        setSession(null);
    }, []);

    useEffect(() => {
        window.addEventListener(SESSION_EXPIRED_EVENT, logout);
        return () => window.removeEventListener(SESSION_EXPIRED_EVENT, logout);
    }, [logout]);

    const value = useMemo(() => ({ session, login, logout }), [session, login, logout]);

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
    const context = useContext(AuthContext);
    if (!context) throw new Error('useAuth must be used inside AuthProvider.');
    return context;
}