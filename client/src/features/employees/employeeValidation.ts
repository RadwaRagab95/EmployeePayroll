import type { Employee, EmployeeStatus } from '../../api/types';
import { todayIso } from '../../shared/dates';

export interface EmployeeFormValues {
    fullName: string;
    email: string;
    jobTitle: string;
    department: string;
    hireDate: string;
    baseMonthlySalary: string;
    status: EmployeeStatus;
}

export type FormErrors = Partial<Record<keyof EmployeeFormValues, string>>;

export const emptyEmployeeForm: EmployeeFormValues = {
    fullName: '',
    email: '',
    jobTitle: '',
    department: '',
    hireDate: '',
    baseMonthlySalary: '',
    status: 'Active',
};

export function toFormValues(employee: Employee): EmployeeFormValues {
    return { ...employee, baseMonthlySalary: String(employee.baseMonthlySalary) };
}

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export function validateEmployee(values: EmployeeFormValues, today: string = todayIso()): FormErrors {
    const errors: FormErrors = {};

    const fullName = values.fullName.trim();
    if (!fullName) errors.fullName = 'Full name is required.';
    else if (fullName.length > 100) errors.fullName = 'Full name must not exceed 100 characters.';

    const email = values.email.trim();
    if (!email) errors.email = 'Email is required.';
    else if (!EMAIL_PATTERN.test(email)) errors.email = 'Email format is invalid.';

    if (!values.jobTitle.trim()) errors.jobTitle = 'Job title is required.';
    if (!values.department.trim()) errors.department = 'Department is required.';

    if (!values.hireDate) errors.hireDate = 'Hire date is required.';
    else if (values.hireDate > today) errors.hireDate = 'Hire date cannot be in the future.';

    const salary = Number(values.baseMonthlySalary);
    if (Number.isNaN(salary) || salary <= 0) {
        errors.baseMonthlySalary = 'Base monthly salary must be greater than 0.';
    }

    return errors;
}