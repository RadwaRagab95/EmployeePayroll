import { request } from './httpClient';
import type { Credentials, Session } from './types';

export const authApi = {
    login(credentials: Credentials) {
        return request<Session>('/api/auth/login', { method: 'POST', body: JSON.stringify(credentials) });
    },
};