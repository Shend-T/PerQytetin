import { createContext, useContext, useEffect, useState } from "react";
import { api } from "../api";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(undefined);

  useEffect(() => {
    api("/auth/me")
      .then(setUser)
      .catch(() => setUser(null));
  }, []);

  async function login(email, password) {
    const loggedIn = await api("/auth/login", {
      method: "POST",
      body: { email, password },
    });
    setUser(loggedIn);
  }

  async function register(fullName, email, password) {
    await api("/auth/register", {
      method: "POST",
      body: { fullName, email, password },
    });

    await login(email, password);
  }

  async function logout() {
    await api("/auth/logout", { method: "POST" });
    setUser(null);
  }

  return (
    <AuthContext.Provider value={{ user, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export const useAuth = () => useContext(AuthContext);
