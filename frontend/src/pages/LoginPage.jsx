import { useState } from "react";
import { Link, useNavigate } from "react-router";
import { useAuth } from "../auth/AuthContext.jsx";

export default function LoginPage() {
  // Bewaar invoer, foutmelding en aanvraagstatus in state.
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();
  
  // Voorkom herladen, meld aan via de context en ga bij succes naar de projectlijst. Toon bij een fout de melding.
  async function submit(event) {
    event.preventDefault();
    setBusy(true);
    setError("");
    try {
      await login({ username, password });
      navigate("/projects");
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }
  // Toon het formulier, de oefenaccounts en de link om je te registreren.
  return <section className="max-w-lg space-y-3">
    <h2 className="text-3xl font-bold">Inloggen</h2>
    <form onSubmit={submit} className="form-card">
      <label htmlFor="login-userName">Gebruikersnaam</label>
      <input id="login-userName" type="text" value={username} required
        onChange={event => setUsername(event.target.value)} />
      <label htmlFor="login-password">Wachtwoord</label>
      <input id="login-password" type="password" value={password} required
        onChange={event => setPassword(event.target.value)} />
      {error && <p role="alert">{error}</p>}
      <button className="btn-primary" disabled={busy}>{busy ? "Bezig…" : "Inloggen"}</button>
    </form>
    <p>Nog geen account? <Link className="text-amber-300 underline" to="/register">Registreren als Gast</Link></p>
  </section>;
}
