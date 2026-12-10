import { Link, Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './features/auth/AuthContext';
import { LoginPage } from './features/auth/LoginPage';
import { RequireAuth } from './features/auth/RequireAuth';
import { EmployeeFormPage } from './features/employees/EmployeeFormPage';
import { EmployeeListPage } from './features/employees/EmployeeListPage';
import { PayslipPage } from './features/payslips/PayslipPage';

function HomePage() {
    const { session } = useAuth();

    if (session?.role === 'Employee' && session.employeeId) {
        return <Navigate to={`/employees/${session.employeeId}/payslip`} replace />;
    }

    return <EmployeeListPage />;
}

export default function App() {
    const { session, logout } = useAuth();

    return (
        <>
            <header className="app-header">
                <div className="app-header__inner">
                    <Link to="/" className="app-header__brand">
                        <span className="app-header__logo">P</span>
                        Employee Payroll
                    </Link>

                    {session && (
                        <div className="app-header__user">
                            <span>{session.email}</span>
                            <span className="app-header__role">{session.role}</span>
                            <button type="button" className="btn btn--small btn--outline" onClick={logout}>
                                Log out
                            </button>
                        </div>
                    )}
                </div>
            </header>

            <main className="container">
                <Routes>
                    <Route path="/login" element={<LoginPage />} />

                    <Route element={<RequireAuth />}>
                        <Route path="/" element={<HomePage />} />
                        <Route path="/employees/:id/payslip" element={<PayslipPage />} />
                    </Route>

                    <Route element={<RequireAuth role="HR" />}>
                        <Route path="/employees/new" element={<EmployeeFormPage />} />
                        <Route path="/employees/:id/edit" element={<EmployeeFormPage />} />
                    </Route>

                    <Route path="*" element={<p className="empty">Page not found.</p>} />
                </Routes>
            </main>
        </>
    );
}