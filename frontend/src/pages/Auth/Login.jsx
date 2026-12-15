import { useState } from "react";

import { Link, useNavigate } from "react-router-dom";

import { useAuth } from "../../auth/AuthContext";

import "./Auth.css";

export default function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    try {
      await login(email, password);
      navigate("/");
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>Kyçu</h2>
      <input
        type="email"
        placeholder="Email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        className="card-input"
        required
      />
      <input
        type="password"
        placeholder="Fjalekalimi"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        className="card-input"
        required
      />
      {error && <p className="error">{error}</p>}
      <button type="submit">Kycu</button>
      <p>
        Nuk ke llogari? <Link to="/register">Regjistrohu</Link>
      </p>
    </form>
  );
}
