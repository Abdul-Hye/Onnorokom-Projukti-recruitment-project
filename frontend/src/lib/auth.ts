export function setToken(token: string) {
  if (typeof window !== 'undefined') {
    localStorage.setItem('assignment-token', token);
  }
}

export function getToken(): string | null {
  if (typeof window !== 'undefined') {
    return localStorage.getItem('assignment-token');
  }

  return null;
}

export function clearToken() {
  if (typeof window !== 'undefined') {
    localStorage.removeItem('assignment-token');
  }
}
