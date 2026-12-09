import { describe, expect, it } from 'vitest';
import { emptyEmployeeForm, validateEmployee, type EmployeeFormValues } from './employeeValidation';

const today = '2026-03-15';

const validValues: EmployeeFormValues = {
    fullName: 'Radwa Ahmed',
    email: 'radwa@example.com',
    jobTitle: 'Developer',
    department: 'IT',
    hireDate: '2024-01-01',
    baseMonthlySalary: '10000',
    status: 'Active',
};

describe('validateEmployee', () => {
    it('accepts valid values', () => {
        expect(validateEmployee(validValues, today)).toEqual({});
    });

    it('reports every missing field on an empty form', () => {
        const errors = validateEmployee(emptyEmployeeForm, today);
        expect(Object.keys(errors).sort()).toEqual(
            ['baseMonthlySalary', 'department', 'email', 'fullName', 'hireDate', 'jobTitle'],
        );
    });

    it('accepts a hire date of today and rejects tomorrow', () => {
        expect(validateEmployee({ ...validValues, hireDate: today }, today).hireDate).toBeUndefined();
        expect(validateEmployee({ ...validValues, hireDate: '2026-03-16' }, today).hireDate).toBeDefined();
    });

    it('rejects zero, negative and non numeric salaries', () => {
        for (const salary of ['0', '-5', 'abc']) {
            expect(validateEmployee({ ...validValues, baseMonthlySalary: salary }, today).baseMonthlySalary).toBeDefined();
        }
    });

    it('enforces the 100 character limit on full name', () => {
        expect(validateEmployee({ ...validValues, fullName: 'a'.repeat(100) }, today).fullName).toBeUndefined();
        expect(validateEmployee({ ...validValues, fullName: 'a'.repeat(101) }, today).fullName).toBeDefined();
    });

    it('rejects malformed emails', () => {
        for (const email of ['bad', 'a@', '@b.com', 'a b@c.com', 'a@b']) {
            expect(validateEmployee({ ...validValues, email }, today).email).toBeDefined();
        }
    });
});