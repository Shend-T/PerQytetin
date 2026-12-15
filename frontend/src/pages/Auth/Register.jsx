import { useState } from "react";

import { Link, useNavigate } from "react-router-dom";

import { useAuth } from "../../auth/AuthContext";

import "./Auth.css";

export default function Register() {
  const { register } = useAuth();
  const navigate = useNavigate();

  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    try {
      await register(fullName, email, password);
      navigate("/");
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>Regjistrohu</h2>
      <input
        placeholder="Emri i plote"
        value={fullName}
        onChange={(e) => setFullName(e.target.value)}
        className="card-input"
        required
      />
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
        minLength={8}
      />
      <p className="password-helper">
        Te pakten 8 karaktere, me shkronje te madhe, te vogel dhe numer.
      </p>
      {error && <p className="error">{error}</p>}
      <button type="submit">Regjistrohu</button>
      <p>
        Ke llogari? <Link to="/login">Kycu</Link>
      </p>
    </form>
  );
}
