/**
 * RFC 7807 — standard API error shape returned by the backend on failure.
 * Use this type when catching API errors in try/catch blocks.
 */
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
}
