import { useEffect, useState, type FormEvent } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { employeesApi } from '../../api/employeesApi';
import { ApiError, getErrorMessage } from '../../api/httpClient';
import type { EmployeeInput, EmployeeStatus } from '../../api/types';
import { ErrorBanner } from '../../components/ErrorBanner';
import { FormField } from '../../components/FormField';
import { todayIso } from '../../shared/dates';
import {
    emptyEmployeeForm,
    toFormValues,
    validateEmployee,
    type EmployeeFormValues,
    type FormErrors,
} from './employeeValidation';

export function EmployeeFormPage() {
    const { id } = useParams<{ id: string }>();
    const isEdit = id !== undefined;
    const navigate = useNavigate();

    const [values, setValues] = useState<EmployeeFormValues>(emptyEmployeeForm);
    const [fieldErrors, setFieldErrors] = useState<FormErrors>({});
    const [serverError, setServerError] = useState<string | null>(null);
    const [loading, setLoading] = useState(isEdit);
    const [saving, setSaving] = useState(false);

    useEffect(() => {
        if (!id) return;
        const controller = new AbortController();

        employeesApi
            .get(id, controller.signal)
            .then((employee) => setValues(toFormValues(employee)))
            .catch((caught: unknown) => {
                if (!controller.signal.aborted) setServerError(getErrorMessage(caught));
            })
            .finally(() => {
                if (!controller.signal.aborted) setLoading(false);
            });

        return () => controller.abort();
    }, [id]);

    function handleChange(name: keyof EmployeeFormValues, value: string) {
        setValues((current) => ({ ...current, [name]: value }));
        setFieldErrors((current) => ({ ...current, [name]: undefined }));
    }

    async function handleSubmit(event: FormEvent) {
        event.preventDefault();
        setServerError(null);

        const errors = validateEmployee(values);
        setFieldErrors(errors);
        if (Object.keys(errors).length > 0) return;

        const input: EmployeeInput = {
            fullName: values.fullName.trim(),
            email: values.email.trim(),
            jobTitle: values.jobTitle.trim(),
            department: values.department.trim(),
            hireDate: values.hireDate,
            baseMonthlySalary: Number(values.baseMonthlySalary),
            status: values.status,
        };

        setSaving(true);
        try {
            if (isEdit) await employeesApi.update(id, input);
            else await employeesApi.create(input);
            navigate('/');
        } catch (caught) {
            handleSaveError(caught);
            setSaving(false);
        }
    }

    function handleSaveError(caught: unknown) {
        if (caught instanceof ApiError && caught.status === 400) {
            const fromServer: FormErrors = {};
            for (const [field, messages] of Object.entries(caught.fieldErrors)) {
                fromServer[field as keyof EmployeeFormValues] = messages[0];
            }
            setFieldErrors(fromServer);
            setServerError('Please fix the highlighted fields.');
        } else if (caught instanceof ApiError && caught.status === 409) {
            setFieldErrors({ email: caught.message });
        } else {
            setServerError(getErrorMessage(caught));
        }
    }

    if (loading) return <p>Loading...</p>;

    return (
        <section>
            <h1>{isEdit ? 'Edit employee' : 'Add employee'}</h1>
            <ErrorBanner message={serverError} />

            <form className="form" onSubmit={handleSubmit} noValidate>
                <FormField id="fullName" label="Full name" error={fieldErrors.fullName}>
                    <input id="fullName" value={values.fullName} maxLength={100}
                        onChange={(event) => handleChange('fullName', event.target.value)} />
                </FormField>

                <FormField id="email" label="Email" error={fieldErrors.email}>
                    <input id="email" type="email" value={values.email}
                        onChange={(event) => handleChange('email', event.target.value)} />
                </FormField>

                <FormField id="jobTitle" label="Job title" error={fieldErrors.jobTitle}>
                    <input id="jobTitle" value={values.jobTitle}
                        onChange={(event) => handleChange('jobTitle', event.target.value)} />
                </FormField>

                <FormField id="department" label="Department" error={fieldErrors.department}>
                    <input id="department" value={values.department}
                        onChange={(event) => handleChange('department', event.target.value)} />
                </FormField>

                <FormField id="hireDate" label="Hire date" error={fieldErrors.hireDate}>
                    <input id="hireDate" type="date" max={todayIso()} value={values.hireDate}
                        onChange={(event) => handleChange('hireDate', event.target.value)} />
                </FormField>

                <FormField id="baseMonthlySalary" label="Base monthly salary" error={fieldErrors.baseMonthlySalary}>
                    <input id="baseMonthlySalary" type="number" min="0" step="0.01" value={values.baseMonthlySalary}
                        onChange={(event) => handleChange('baseMonthlySalary', event.target.value)} />
                </FormField>

                <FormField id="status" label="Status" error={fieldErrors.status}>
                    <select id="status" value={values.status}
                        onChange={(event) => handleChange('status', event.target.value as EmployeeStatus)}>
                        <option value="Active">Active</option>
                        <option value="Inactive">Inactive</option>
                    </select>
                </FormField>

                <div className="form__actions">
                    <button type="submit" className="button button--primary" disabled={saving}>
                        {saving ? 'Saving...' : 'Save'}
                    </button>
                    <Link className="button" to="/">
                        Cancel
                    </Link>
                </div>
            </form>
        </section>
    );
}