import React from "react";
import useAuth from "../auth/useAuth";

const adminMenu = ["User Management", "Reports", "Settings"];
const userMenu = ["Profile", "My Tasks", "Support"];

export default function Dashboard() {
  const { user, logout } = useAuth();
  if (!user) return null;

  const menu = user.role === "admin" ? adminMenu : userMenu;

  return (
    <div style={{ padding: 20 }}>
      <div style={{ display: "flex", justifyContent: "space-between" }}>
        <h1>Welcome {user.role === "admin" ? "Admin" : "User"}</h1>
        <div>
          <strong>{user.username}</strong>{" "}
          <button onClick={() => { logout(); window.location.href = "/login"; }}>
            Logout
          </button>
        </div>
      </div>

      <h3>Menu</h3>
      <ul>
        {menu.map((m) => (
          <li key={m}>{m}</li>
        ))}
      </ul>
    </div>
  );
}