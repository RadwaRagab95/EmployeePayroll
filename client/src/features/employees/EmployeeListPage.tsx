import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { employeesApi } from '../../api/employeesApi';
import { getErrorMessage } from '../../api/httpClient';
import type { Employee, PagedResult } from '../../api/types';
import { ErrorBanner } from '../../components/ErrorBanner';
import { EditIcon, PayslipIcon, PlusIcon, SearchIcon, TrashIcon } from '../../components/Icons';
import { Pagination } from '../../components/Pagination';
import { useDebounce } from '../../hooks/useDebounce';
import { formatMoney } from '../../shared/format';

const PAGE_SIZE = 10;

function initialsOf(fullName: string): string {
    return fullName
        .split(/\s+/)
        .filter(Boolean)
        .slice(0, 2)
        .map((part) => part[0].toUpperCase())
        .join('');
}

export function EmployeeListPage() {
    const [searchText, setSearchText] = useState('');
    const [departmentText, setDepartmentText] = useState('');
    const [page, setPage] = useState(1);
    const [reloadCount, setReloadCount] = useState(0);
    const [result, setResult] = useState<PagedResult<Employee> | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const search = useDebounce(searchText, 400);
    const department = useDebounce(departmentText, 400);

    useEffect(() => {
        const controller = new AbortController();
        setLoading(true);
        setError(null);

        employeesApi
            .list({ search, department, page, pageSize: PAGE_SIZE }, controller.signal)
            .then(setResult)
            .catch((caught: unknown) => {
                if (!controller.signal.aborted) setError(getErrorMessage(caught));
            })
            .finally(() => {
                if (!controller.signal.aborted) setLoading(false);
            });

        return () => controller.abort();
    }, [search, department, page, reloadCount]);

    async function handleDelete(employee: Employee) {
        if (!window.confirm(`Delete ${employee.fullName}? This cannot be undone.`)) return;

        try {
            await employeesApi.remove(employee.id);
            if (result && result.items.length === 1 && page > 1) setPage(page - 1);
            else setReloadCount((count) => count + 1);
        } catch (caught) {
            setError(getErrorMessage(caught));
        }
    }

    return (
        <section>
            <div className="page-header">
                <div>
                    <h1>Employees</h1>
                    <p className="page-header__subtitle">Manage your team and generate monthly payslips.</p>
                </div>
                <Link className="btn btn--primary" to="/employees/new">
                    <PlusIcon /> Add employee
                </Link>
            </div>

            <div className="card">
                <div className="filters">
                    <div className="search-input">
                        <SearchIcon />
                        <input
                            type="search"
                            placeholder="Search by name or email"
                            aria-label="Search by name or email"
                            value={searchText}
                            onChange={(event) => {
                                setSearchText(event.target.value);
                                setPage(1);
                            }}
                        />
                    </div>
                    <div className="search-input">
                        <SearchIcon />
                        <input
                            type="search"
                            placeholder="Department (exact name)"
                            aria-label="Filter by department"
                            value={departmentText}
                            onChange={(event) => {
                                setDepartmentText(event.target.value);
                                setPage(1);
                            }}
                        />
                    </div>
                </div>

                <ErrorBanner message={error} />

                {loading && !result && <p className="empty">Loading...</p>}

                {result &&
                    (result.items.length === 0 ? (
                        <p className="empty">No employees found.</p>
                    ) : (
                        <div className={loading ? 'table-wrap table-wrap--loading' : 'table-wrap'}>
                            <table>
                                <thead>
                                    <tr>
                                        <th>Employee</th>
                                        <th>Job title</th>
                                        <th>Department</th>
                                        <th>Hire date</th>
                                        <th className="num">Base salary</th>
                                        <th>Status</th>
                                        <th>Actions</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {result.items.map((employee) => (
                                        <tr key={employee.id}>
                                            <td>
                                                <div className="person">
                                                    <span className="avatar">{initialsOf(employee.fullName)}</span>
                                                    <div>
                                                        <div className="person__name">{employee.fullName}</div>
                                                        <div className="person__email">{employee.email}</div>
                                                    </div>
                                                </div>
                                            </td>
                                            <td>{employee.jobTitle}</td>
                                            <td>
                                                <span className="chip">{employee.department}</span>
                                            </td>
                                            <td className="nowrap">{employee.hireDate}</td>
                                            <td className="num nowrap">{formatMoney(employee.baseMonthlySalary)}</td>
                                            <td>
                                                <span className={`badge badge--${employee.status.toLowerCase()}`}>{employee.status}</span>
                                            </td>
                                            <td>
                                                <div className="actions">
                                                    {employee.status === 'Active' && (
                                                        <Link className="btn btn--soft btn--small" to={`/employees/${employee.id}/payslip`}>
                                                            <PayslipIcon /> Payslip
                                                        </Link>
                                                    )}
                                                    <Link className="btn btn--outline btn--small" to={`/employees/${employee.id}/edit`}>
                                                        <EditIcon /> Edit
                                                    </Link>
                                                    <button
                                                        type="button"
                                                        className="btn btn--danger btn--small"
                                                        onClick={() => handleDelete(employee)}
                                                    >
                                                        <TrashIcon /> Delete
                                                    </button>
                                                </div>
                                            </td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    ))}

                {result && (
                    <div className="list-footer">
                        <span className="summary">{result.totalCount} employee(s) in total</span>
                        <Pagination page={result.page} totalPages={result.totalPages} onChange={setPage} />
                    </div>
                )}
            </div>
        </section>
    );
}