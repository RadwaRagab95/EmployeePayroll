import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { employeesApi } from '../../api/employeesApi';
import { getErrorMessage } from '../../api/httpClient';
import type { PayrollLine, Payslip } from '../../api/types';
import { ErrorBanner } from '../../components/ErrorBanner';
import { PrintIcon } from '../../components/Icons';
import { todayIso } from '../../shared/dates';
import { formatMoney } from '../../shared/format';
import { useAuth } from '../auth/AuthContext';
interface LinesCardProps {
    title: string;
    lines: PayrollLine[];
    total: number;
    variant: 'earning' | 'deduction';
}

function LinesCard({ title, lines, total, variant }: LinesCardProps) {
    const sign = variant === 'earning' ? '+' : '−';

    return (
        <div className={`payslip__card payslip__card--${variant}`}>
            <h3>{title}</h3>
            <ul>
                {lines.length === 0 && <li className="payslip__none">None</li>}
                {lines.map((line) => (
                    <li key={line.name}>
                        <span>{line.name}</span>
                        <span className="num">
                            {sign} {formatMoney(line.amount)}
                        </span>
                    </li>
                ))}
            </ul>
            <div className="payslip__total">
                <span>Total</span>
                <span className="num">{formatMoney(total)}</span>
            </div>
        </div>
    );
}

export function PayslipPage() {
    const { session } = useAuth();
    const { id } = useParams<{ id: string }>();
    const [month, setMonth] = useState(() => todayIso().slice(0, 7));
    const [payslip, setPayslip] = useState<Payslip | null>(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (!id || !month) return;
        const controller = new AbortController();
        setLoading(true);
        setError(null);
        setPayslip(null);

        employeesApi
            .payslip(id, month, controller.signal)
            .then(setPayslip)
            .catch((caught: unknown) => {
                if (!controller.signal.aborted) setError(getErrorMessage(caught));
            })
            .finally(() => {
                if (!controller.signal.aborted) setLoading(false);
            });

        return () => controller.abort();
    }, [id, month]);

    return (
        <section>
            {session?.role === 'HR' && (
                <Link className="back-link" to="/">
                    &larr; Back to employees
                </Link>
            )}

            <div className="page-header">
                <h1>Payslip</h1>
                <div className="month-picker">
                    <label htmlFor="month">Month</label>
                    <input id="month" type="month" value={month} onChange={(event) => setMonth(event.target.value)} />
                    {payslip && (
                        <button type="button" className="btn btn--outline" onClick={() => window.print()}>
                            <PrintIcon /> Print
                        </button>
                    )}
                </div>
            </div>

            <ErrorBanner message={error} />
            {!month && <p className="empty">Choose a month to see the payslip.</p>}
            {loading && <p className="empty">Calculating...</p>}

            {payslip && (
                <article className="payslip">
                    <div className="payslip__hero">
                        <div>
                            <p className="payslip__label">Payslip for</p>
                            <h2>{payslip.employeeName}</h2>
                            <p className="payslip__month">{payslip.month}</p>
                        </div>
                        <div className="payslip__net">
                            <p className="payslip__label">Net salary</p>
                            <strong>{formatMoney(payslip.netSalary)}</strong>
                        </div>
                    </div>

                    <div className="payslip__body">
                        <div className="payslip__summary">
                            <div>
                                <span>Base salary</span>
                                <strong>{formatMoney(payslip.baseSalary)}</strong>
                            </div>
                            <div>
                                <span>Gross salary</span>
                                <strong>{formatMoney(payslip.grossSalary)}</strong>
                            </div>
                            <div>
                                <span>Total deductions</span>
                                <strong>{formatMoney(payslip.totalDeductions)}</strong>
                            </div>
                        </div>

                        <div className="payslip__grid">
                            <LinesCard title="Allowances" lines={payslip.allowances} total={payslip.totalAllowances} variant="earning" />
                            <LinesCard title="Deductions" lines={payslip.deductions} total={payslip.totalDeductions} variant="deduction" />
                        </div>
                    </div>
                </article>
            )}
        </section>
    );
}