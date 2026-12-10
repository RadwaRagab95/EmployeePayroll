import { useState, type FormEvent } from 'react';
import { Navigate } from 'react-router-dom';
import { getErrorMessage } from '../../api/httpClient';
import { ErrorBanner } from '../../components/ErrorBanner';
import { FormField } from '../../components/FormField';
import { useAuth } from './AuthContext';

export function LoginPage() {
    const { session, login } = useAuth();
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [submitting, setSubmitting] = useState(false);

    if (session) return <Navigate to="/" replace />;

    async function handleSubmit(event: FormEvent) {
        event.preventDefault();
        setError(null);

        if (!email.trim() || !password) {
            setError('Email and password are required.');
            return;
        }

        setSubmitting(true);
        try {
            await login({ email: email.trim(), password });
        } catch (caught) {
            setError(getErrorMessage(caught));
            setSubmitting(false);
        }
    }

    return (
        <section className="login-card card">
            <h1>Sign in</h1>
            <p className="page-header__subtitle">Use your company account to continue.</p>

            <ErrorBanner message={error} />

            <form className="login-form" onSubmit={handleSubmit} noValidate>
                <FormField id="email" label="Email">
                    <input id="email" type="email" autoComplete="username" value={email}
                        onChange={(event) => setEmail(event.target.value)} />
                </FormField>

                <FormField id="password" label="Password">
                    <input id="password" type="password" autoComplete="current-password" value={password}
                        onChange={(event) => setPassword(event.target.value)} />
                </FormField>

                <button type="submit" className="btn btn--primary" disabled={submitting}>
                    {submitting ? 'Signing in...' : 'Sign in'}
                </button>
            </form>
        </section>
    );
}