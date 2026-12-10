export type EmployeeStatus = 'Active' | 'Inactive';

export interface Employee {
    id: string;
    fullName: string;
    email: string;
    jobTitle: string;
    department: string;
    hireDate: string;
    baseMonthlySalary: number;
    status: EmployeeStatus;
}

export type EmployeeInput = Omit<Employee, 'id'>;

export interface PagedResult<T> {
    items: T[];
    page: number;
    pageSize: number;
    totalCount: number;
    totalPages: number;
}

export interface EmployeeListParams {
    search: string;
    department: string;
    page: number;
    pageSize: number;
}

export interface PayrollLine {
    name: string;
    amount: number;
}

export interface Payslip {
    employeeId: string;
    employeeName: string;
    month: string;
    baseSalary: number;
    allowances: PayrollLine[];
    totalAllowances: number;
    grossSalary: number;
    deductions: PayrollLine[];
    totalDeductions: number;
    netSalary: number;
}

export type UserRole = 'HR' | 'Employee';

export interface Credentials {
    email: string;
    password: string;
}

export interface Session {
    token: string;
    expiresAt: string;
    email: string;
    role: UserRole;
    employeeId: string | null;
}