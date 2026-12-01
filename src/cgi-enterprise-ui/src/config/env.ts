// Values come from .env.local (dev) or the build environment (test/prod).
// An empty string means "not set".
export const environmentLabel = import.meta.env.VITE_ENVIRONMENT_LABEL ?? ''
export const reportBugUrl = import.meta.env.VITE_REPORT_BUG_URL ?? ''
