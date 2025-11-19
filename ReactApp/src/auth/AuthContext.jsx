import React, { createContext, useEffect, useState } from "react";

export const AuthContext = createContext(null);

const users = [
  { username: "admin", password: "admin123", role: "admin" },
  { username: "user", password: "user123", role: "user" }
];

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    try {
      const raw = localStorage.getItem("authUser");
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  });

  useEffect(() => {
    if (user) localStorage.setItem("authUser", JSON.stringify(user));
    else localStorage.removeItem("authUser");
  }, [user]);

  function login(username, password) {
    const found = users.find(
      (u) => u.username === username && u.password === password
    );
    if (!found) return { ok: false, message: "Invalid credentials" };
    const authUser = { username: found.username, role: found.role };
    setUser(authUser);
    return { ok: true, user: authUser };
  }

  function logout() {
    setUser(null);
  }

  return (
    <AuthContext.Provider value={{ user, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}