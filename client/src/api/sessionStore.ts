import type { Session } from './types';

const STORAGE_KEY = 'payroll.session';

export function loadSession(): Session | null {
    try {
        const raw = localStorage.getItem(STORAGE_KEY);
        if (!raw) return null;

        const session = JSON.parse(raw) as Session;
        return new Date(session.expiresAt).getTime() > Date.now() ? session : null;
    } catch {
        return null;
    }
}

export function saveSession(session: Session): void {
    try {
        localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    } catch {
        //user has to log in again, if the session cannot be saved to local storage
    }
}

export function clearSession(): void {
    try {
        localStorage.removeItem(STORAGE_KEY);
    } catch {
        // Nothing to clear.
    }
}