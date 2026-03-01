/**
 * Auth API calls. Single place for backend URLs and fetch logic.
 */

// Dev: Vite proxies /api to backend. Docker: same origin or set VITE_API_URL
const API_BASE = import.meta.env.VITE_API_URL || '/api';

/** Register. Returns token and user. */
export async function register(data) {
  const res = await fetch(`${API_BASE}/auth/register`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });

  const json = await res.json();
  if (!res.ok) {
    throw new Error(json.message || 'Registration failed');
  }
  return json;
}

/** Login. Returns token and user. */
export async function login(data) {
  const res = await fetch(`${API_BASE}/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  });

  const json = await res.json();
  if (!res.ok) {
    throw new Error(json.message || 'Login failed');
  }
  return json;
}

/** Get current user. Needs token in header. */
export async function getUserDetails(token) {
  const res = await fetch(`${API_BASE}/users/me`, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  const json = await res.json();
  if (!res.ok) {
    throw new Error(json.message || 'Failed to fetch user details');
  }
  return json;
}
