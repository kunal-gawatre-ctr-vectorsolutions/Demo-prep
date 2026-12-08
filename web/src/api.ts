// Shapes returned by the API. Keep these in step with the C# records in Program.cs.

export type Role = "Learner" | "Manager" | "TrainingAdmin";

export interface User {
  id: number;
  name: string;
  email: string;
  role: Role;
  managerId: number | null;
  isActive: boolean;
}

export interface FeatureFlags {
  learnerExpiryView: boolean;
  adminReminderSettings: boolean;
  reminderRules: boolean;
}

/** Same header the API's CurrentUserAccessor reads. Sandbox sign-in only. */
export const USER_HEADER = "X-User-Id";

/** Fetch JSON from the API as the given seed user. Throws on a non-2xx response. */
export async function apiGet<T>(path: string, userId?: number): Promise<T> {
  const headers: Record<string, string> = { Accept: "application/json" };
  if (userId !== undefined) {
    headers[USER_HEADER] = String(userId);
  }
  const response = await fetch(path, { headers });
  if (!response.ok) {
    throw new Error(`${path} returned ${response.status}`);
  }
  return (await response.json()) as T;
}
