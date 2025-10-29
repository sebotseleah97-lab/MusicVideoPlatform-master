import api from './api';
function parseJwt(token) {
  try {
    const base64Url = token.split('.')[1];
    const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
    const jsonPayload = decodeURIComponent(atob(base64).split('').map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2)).join(''));
    return JSON.parse(jsonPayload);
  } catch { return null; }
}
export async function register({ email, password, displayName }) {
  const resp = await api.post('/auth/register', { email, password, displayName });
  return resp.data;
}
export async function login({ email, password }) {
  const resp = await api.post('/auth/login', { email, password });
  if (resp.data?.success && resp.data?.token) localStorage.setItem('token', resp.data.token);
  return resp.data;
}
export function logout() { localStorage.removeItem('token'); }
export function getToken() { return localStorage.getItem('token'); }
export function getCurrentUser() { const t = getToken(); return t ? parseJwt(t) : null; }
export default { register, login, logout, getToken, getCurrentUser };
