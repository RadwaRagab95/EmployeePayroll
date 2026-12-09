import { request } from './httpClient';
import type { Employee, EmployeeInput, EmployeeListParams, PagedResult, Payslip } from './types';

export const employeesApi = {
    list(params: EmployeeListParams, signal?: AbortSignal) {
        const query = new URLSearchParams({
            page: String(params.page),
            pageSize: String(params.pageSize),
        });
        if (params.search) query.set('search', params.search);
        if (params.department) query.set('department', params.department);

        return request<PagedResult<Employee>>(`/api/employees?${query}`, { signal });
    },

    get(id: string, signal?: AbortSignal) {
        return request<Employee>(`/api/employees/${id}`, { signal });
    },

    create(input: EmployeeInput) {
        return request<Employee>('/api/employees', { method: 'POST', body: JSON.stringify(input) });
    },

    update(id: string, input: EmployeeInput) {
        return request<Employee>(`/api/employees/${id}`, { method: 'PUT', body: JSON.stringify(input) });
    },

    remove(id: string) {
        return request<void>(`/api/employees/${id}`, { method: 'DELETE' });
    },

    payslip(id: string, month: string, signal?: AbortSignal) {
        return request<Payslip>(`/api/employees/${id}/payslip?month=${encodeURIComponent(month)}`, { signal });
    },
};