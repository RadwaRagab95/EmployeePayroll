import { Link, Route, Routes } from 'react-router-dom';
import { EmployeeFormPage } from './features/employees/EmployeeFormPage';
import { EmployeeListPage } from './features/employees/EmployeeListPage';
import { PayslipPage } from './features/payslips/PayslipPage';

export default function App() {
    return (
        <>
            <header className="app-header">
                <div className="app-header__inner">
                    <Link to="/" className="app-header__brand">
                        <span className="app-header__logo">P</span>
                        Employee Payroll
                    </Link>
                </div>
            </header>

            <main className="container">
                <Routes>
                    <Route path="/" element={<EmployeeListPage />} />
                    <Route path="/employees/new" element={<EmployeeFormPage />} />
                    <Route path="/employees/:id/edit" element={<EmployeeFormPage />} />
                    <Route path="/employees/:id/payslip" element={<PayslipPage />} />
                    <Route path="*" element={<p className="empty">Page not found.</p>} />
                </Routes>
            </main>
        </>
    );
}