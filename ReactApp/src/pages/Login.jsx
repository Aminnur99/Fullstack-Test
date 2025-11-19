import React, { useState } from "react";
import { useNavigate } from "react-router-dom";
import useAuth from "../auth/useAuth";

export default function Login() {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [err, setErr] = useState(null);
  const { login } = useAuth();
  const nav = useNavigate();

  function onSubmit(e) {
    e.preventDefault();
    const res = login(username.trim(), password);
    if (!res.ok) {
      setErr(res.message);
      return;
    }
    setErr(null);
    nav("/dashboard");
  }

  return (
    <div className="centered">
      <form className="card" onSubmit={onSubmit}>
        <h2>Login</h2>
        {err && <div className="error">{err}</div>}
        <label>Username</label>
        <input value={username} onChange={(e) => setUsername(e.target.value)} />
        <label>Password</label>
        <input
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
        <button type="submit">Login</button>
      </form>
    </div>
  );
}