const baseUrl = import.meta.env.VITE_API_BASE_URL as string;

export interface ProblemDetails {
    title?: string;
    detail?: string;
    status?: number;
    errors?: Record<string, string[]>;
}

export class ApiError extends Error {
    readonly status: number;
    readonly problem: ProblemDetails;

    constructor(status: number, problem: ProblemDetails) {
        super(problem.detail ?? problem.title ?? 'Request failed.');
        this.status = status;
        this.problem = problem;
    }

    get fieldErrors(): Record<string, string[]> {
        return this.problem.errors ?? {};
    }
}

export async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
    let response: Response;

    try {
        response = await fetch(`${baseUrl}${path}`, {
            ...init,
            headers: init.body ? { 'Content-Type': 'application/json' } : undefined,
        });
    } catch {
        throw new ApiError(0, {
            title: 'Network error',
            detail: 'Cannot reach the server. Please check your connection and try again.',
        });
    }

    if (response.status === 204) {
        return undefined as T;
    }

    const body: unknown = await response.json().catch(() => null);

    if (!response.ok) {
        throw new ApiError(
            response.status,
            (body as ProblemDetails | null) ?? {
                title: 'Request failed',
                detail: `The server responded with status ${response.status}.`,
            },
        );
    }

    return body as T;
}

export function getErrorMessage(error: unknown): string {
    return error instanceof ApiError ? error.message : 'Something went wrong. Please try again.';
}