import { createContext, useContext, useEffect, useState } from "react";
import * as authApi from "../api/auth.js";

const AuthContext = createContext(null);

// eslint-disable-next-line react-refresh/only-export-components
export const useAuth = () => useContext(AuthContext);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [authStatus, setAuthStatus] = useState("loading");

  // Bij het laden: vraag de API wie er is ingelogd.
  useEffect(() => {
    let cancelled = false;

    authApi
      .getMe()
      .then((current) => {
        if (!cancelled) setUser(current);
      })
      .catch((error) => {
        // 401 = niet ingelogd: normaal, user blijft null
        if (!cancelled && error.status !== 401) {
          console.error("Aanmeldstatus ophalen mislukt", error);
        }
      })
      .finally(() => {
        if (!cancelled) setAuthStatus("ready");
      });

    return () => {
      cancelled = true;
    };
  }, []);

  // Wordt niet in een effect aangeroepen, dus hier geeft de lint niets.
  async function refreshUser() {
    try {
      setUser(await authApi.getMe());
    } catch (error) {
      if (error.status !== 401) {
        console.error("Aanmeldstatus ophalen mislukt", error);
      }
      setUser(null);
    }
  }

  async function login(credentials) {
    await authApi.login(credentials); // fout (bijv. 401) gaat naar de loginpagina
    await refreshUser();
  }

  async function logout() {
    try {
      await authApi.logout();
    } finally {
      setUser(null);
    }
  }

  const canEdit =
    user?.roles?.some((role) => ["Editor", "Admin"].includes(role)) ?? false;

  return (
    <AuthContext.Provider
      value={{ user, authStatus, canEdit, login, logout, refreshUser }}
    >
      {children}
    </AuthContext.Provider>
  );
}