import { useEffect, useState } from "react";
import { apiGet, type FeatureFlags, type User } from "./api";

const STORAGE_KEY = "cert-expiry-sandbox:userId";

function loadSavedUserId(): number | undefined {
  try {
    const raw = window.localStorage.getItem(STORAGE_KEY);
    return raw ? Number(raw) : undefined;
  } catch {
    return undefined;
  }
}

function saveUserId(userId: number) {
  try {
    window.localStorage.setItem(STORAGE_KEY, String(userId));
  } catch {
    // Storage can be unavailable; the switcher still works for this page load.
  }
}

export function App() {
  const [users, setUsers] = useState<User[]>([]);
  const [userId, setUserId] = useState<number | undefined>(loadSavedUserId);
  const [me, setMe] = useState<User | null>(null);
  const [flags, setFlags] = useState<FeatureFlags | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([apiGet<User[]>("/api/dev/users"), apiGet<FeatureFlags>("/api/flags")])
      .then(([userList, flagValues]) => {
        setUsers(userList);
        setFlags(flagValues);
      })
      .catch((e: Error) => setError(`Cannot reach the API: ${e.message}`));
  }, []);

  useEffect(() => {
    if (userId === undefined) {
      setMe(null);
      return;
    }
    apiGet<User>("/api/me", userId)
      .then(setMe)
      .catch(() => setMe(null));
  }, [userId]);

  function onSelectUser(value: string) {
    const id = Number(value);
    setUserId(id);
    saveUserId(id);
  }

  return (
    <main className="page">
      <header className="topbar">
        <h1>Certification Expiry Sandbox</h1>
        <label className="switcher">
          Signed in as
          <select
            aria-label="Signed in as"
            value={userId ?? ""}
            onChange={(e) => onSelectUser(e.target.value)}
          >
            <option value="" disabled>
              Choose a seed user
            </option>
            {users.map((u) => (
              <option key={u.id} value={u.id}>
                {u.name} ({u.role}
                {u.isActive ? "" : ", deactivated"})
              </option>
            ))}
          </select>
        </label>
      </header>

      {error && <p role="alert" className="error">{error}</p>}

      {me ? (
        <p className="who">
          You are <strong>{me.name}</strong>, {me.role}.
        </p>
      ) : (
        userId !== undefined && <p className="who">This user cannot sign in (deactivated or unknown).</p>
      )}

      <section className="slots">
        {/* E1 replaces this card with the learner expiry view, behind flags.learnerExpiryView. */}
        <article className="slot">
          <h2>E1: Learner expiry view</h2>
          <p>Flag <code>learnerExpiryView</code>: {flags?.learnerExpiryView ? "on" : "off"}</p>
        </article>

        {/* E2 replaces this card with the admin reminder settings, behind flags.adminReminderSettings. */}
        <article className="slot">
          <h2>E2: Admin reminder settings</h2>
          <p>Flag <code>adminReminderSettings</code>: {flags?.adminReminderSettings ? "on" : "off"}</p>
        </article>
      </section>
    </main>
  );
}
