import type { ReactNode } from 'react';

interface FormFieldProps {
    id: string;
    label: string;
    error?: string;
    children: ReactNode;
}

export function FormField({ id, label, error, children }: FormFieldProps) {
    return (
        <div className={error ? 'field field--invalid' : 'field'}>
            <label htmlFor={id}>{label}</label>
            {children}
            {error && (
                <span className="field__error" id={`${id}-error`}>
                    {error}
                </span>
            )}
        </div>
    );
}